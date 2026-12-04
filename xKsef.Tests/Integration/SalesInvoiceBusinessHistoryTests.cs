using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using xKsef.Application.SalesInvoices.History;
using xKsef.Domain.InvoiceNumberSeries;
using xKsef.Domain.SalesInvoices;
using xKsef.Domain.SalesInvoices.History;
using xKsef.Domain.Tenants;
using xKsef.Infrastructure.Persistence;
using xKsef.Infrastructure.Persistence.Repositories;

namespace xKsef.Tests.Integration;

[Collection(LocalDbIntegrationCollection.Name)]
public sealed class SalesInvoiceBusinessHistoryTests(SqlServerTestDatabase database)
{
    private static readonly DateTimeOffset Now = new(2026, 11, 29, 12, 0, 0, TimeSpan.Zero);
    private async Task<SalesInvoice> CreateAsync(AppDbContext db, string actor = "actor")
    {
        var tenant = new Tenant { Name = "History test", TaxEntity = new() { Name = "History test", Nip = Guid.NewGuid().ToString("N")[..10] } };
        db.Tenants.Add(tenant); await db.SaveChangesAsync();
        var invoice = SalesInvoice.Create(tenant.Id, new() { Lines = [new() { Id = Guid.NewGuid(), Description = "Item", Quantity = 1, UnitPrice = 10 }] }, actor, Now, new());
        db.SalesInvoices.Add(invoice); await db.SaveChangesAsync(); return invoice;
    }

    [Fact]
    public async Task ApprovalHistorySharesIdenticalSnapshotAndSurvivesDraftDeletion()
    {
        await using var db = database.CreateContext(); var invoice = await CreateAsync(db);
        invoice.Approve(invoice.Revision, "actor", Now.AddSeconds(1), "{}"); await db.SaveChangesAsync();
        invoice.Unapprove(invoice.Revision, "actor", Now.AddSeconds(2)); await db.SaveChangesAsync();
        var events = await db.Set<SalesInvoiceBusinessEvent>().Where(x => x.TenantId == invoice.TenantId && x.InvoiceId == invoice.Id).OrderBy(x => x.Revision).ToArrayAsync();
        Assert.Equal(new[] { SalesInvoiceEventKind.Created, SalesInvoiceEventKind.Approved, SalesInvoiceEventKind.ApprovalRevoked }, events.Select(x => x.Kind));
        Assert.Equal(events[1].AfterSnapshotId, events[2].BeforeSnapshotId);
        Assert.Single(await db.Set<SalesInvoiceHistorySnapshot>().Where(x => x.TenantId == invoice.TenantId && x.InvoiceId == invoice.Id).ToArrayAsync());
        db.SalesInvoices.Remove(invoice); await db.SaveChangesAsync(); db.ChangeTracker.Clear();
        Assert.False(await db.SalesInvoices.AnyAsync(x => x.Id == invoice.Id));
        Assert.Single(await db.Set<SalesInvoiceApproval>().Where(x => x.TenantId == invoice.TenantId && x.SalesInvoiceId == invoice.Id).ToArrayAsync());
        Assert.Equal(3, await db.Set<SalesInvoiceBusinessEvent>().CountAsync(x => x.TenantId == invoice.TenantId && x.InvoiceId == invoice.Id));
        var reader = new SalesInvoiceHistoryReader(db); var list = await reader.ListAsync(invoice.TenantId, invoice.Id);
        Assert.Equal(3, list.Count);
        Assert.NotNull(await reader.ReadSnapshotAsync(invoice.TenantId, invoice.Id, events[1].AfterSnapshotId!.Value));
        Assert.Empty(await reader.ListAsync(Guid.NewGuid(), invoice.Id));
        Assert.Null(await reader.ReadSnapshotAsync(Guid.NewGuid(), invoice.Id, events[1].AfterSnapshotId!.Value));
    }

    [Fact]
    public async Task ReapprovalPreservesPriorSnapshotAndHistoryIsImmutable()
    {
        await using var db = database.CreateContext(); var invoice = await CreateAsync(db);
        invoice.Approve(invoice.Revision, "actor", Now, "{\"first\":true}"); await db.SaveChangesAsync();
        invoice.Unapprove(invoice.Revision, "actor", Now); await db.SaveChangesAsync();
        invoice.UpdateDraft(invoice.ToDraft() with { Notes = "New data" }, "actor", Now, new()); await db.SaveChangesAsync();
        Assert.Equal(3, await db.Set<SalesInvoiceBusinessEvent>().CountAsync(x => x.InvoiceId == invoice.Id));
        invoice.Approve(invoice.Revision, "actor", Now, "{\"second\":true}"); await db.SaveChangesAsync();
        Assert.Equal(2, invoice.Approvals.Count);
        var snapshot = await db.Set<SalesInvoiceHistorySnapshot>().FirstAsync(x => x.InvoiceId == invoice.Id);
        db.Entry(snapshot).Property(x => x.Json).CurrentValue = "{}";
        await Assert.ThrowsAsync<InvalidOperationException>(() => db.SaveChangesAsync());
    }

    [Fact]
    public async Task RejectedConcurrentApprovalLeavesNoSuccessEventOrSnapshot()
    {
        await using var initial = database.CreateContext(); var invoice = await CreateAsync(initial);
        await using var stale = database.CreateContext(); var repository = new SalesInvoiceRepository(stale);
        var read = (await repository.GetAsync(invoice.TenantId, invoice.Id, true, default))!;
        var oldVersion = read.RowVersion.ToArray();
        invoice.UpdateDraft(invoice.ToDraft() with { Notes = "winner" }, "winner", Now, new()); await initial.SaveChangesAsync();
        read.Approve(read.Revision, "loser", Now, "{}");
        await Assert.ThrowsAsync<SalesInvoiceConflictException>(() => repository.SaveAsync(read, oldVersion, default));
        await using var verify = database.CreateContext();
        Assert.Single(await verify.Set<SalesInvoiceBusinessEvent>().Where(x => x.InvoiceId == invoice.Id).ToArrayAsync());
        Assert.False(await verify.Set<SalesInvoiceHistorySnapshot>().AnyAsync(x => x.InvoiceId == invoice.Id));
        Assert.False(await verify.Set<SalesInvoiceApproval>().AnyAsync(x => x.SalesInvoiceId == invoice.Id));
    }

    [Fact]
    public async Task ActorDisplayNameRemainsAfterAccountDeletionAndSystemActorHasNoFabricatedUserId()
    {
        await using var db = database.CreateContext(); var id = Guid.NewGuid().ToString();
        var user = new xKsef.Infrastructure.Identity.ApplicationUser { Id = id, UserName = "Historical name " + id }; db.Users.Add(user); await db.SaveChangesAsync();
        var invoice = await CreateAsync(db, id); await TestAuthorizationWrites.DeleteUsersAsync(db, db.Users.Where(x => x.Id == id)); db.Entry(user).State = EntityState.Detached;
        var created = await db.Set<SalesInvoiceBusinessEvent>().SingleAsync(x => x.InvoiceId == invoice.Id);
        Assert.Equal(user.UserName, created.ActorDisplayName); Assert.False(created.ActorNameIsIdentifier);
        db.SalesInvoiceActor = new(null, "Scheduler", IsSystem: true); db.SalesInvoiceInitiator = new(id, user.UserName!);
        invoice.Approve(invoice.Revision, "scheduler-context", Now, "{}"); await db.SaveChangesAsync();
        var automatic = await db.Set<SalesInvoiceBusinessEvent>().SingleAsync(x => x.InvoiceId == invoice.Id && x.Kind == SalesInvoiceEventKind.Approved);
        Assert.True(automatic.ActorIsSystem); Assert.Null(automatic.ActorUserId); Assert.Equal(id, automatic.InitiatorUserId);
    }

    [Fact]
    public async Task CrossTenantSnapshotReferenceIsRejectedBySqlForeignKey()
    {
        await using var db = database.CreateContext(); var a = await CreateAsync(db); var b = await CreateAsync(db);
        a.Approve(a.Revision, "actor", Now, "{}"); await db.SaveChangesAsync();
        var foreignSnapshot = await db.Set<SalesInvoiceHistorySnapshot>().Where(x => x.InvoiceId == a.Id).Select(x => x.Id).SingleAsync();
        var fact = new PendingSalesInvoiceEvent(Guid.NewGuid(), SalesInvoiceEventKind.Approved, 100, Now, "actor", null, null, null);
        db.Set<SalesInvoiceBusinessEvent>().Add(new(b.TenantId, b.Id, fact, new("actor", "actor"), null, null, foreignSnapshot));
        await Assert.ThrowsAsync<DbUpdateException>(() => db.SaveChangesAsync());
    }

    [Fact]
    public async Task RollbackWithBusinessEvidenceIsRejectedBeforeDroppingTables()
    {
        await using var own = await SqlServerTestDatabase.CreateEmptyAsync(); await using var db = own.CreateContext();
        // Seed with current EF, then exercise the 3C guard on its own schema.
        await db.Database.MigrateAsync(); var invoice = await CreateAsync(db);
        await db.GetService<IMigrator>().MigrateAsync("20261129194904_AddSalesInvoiceBusinessHistory");
        var applied = (await db.Database.GetAppliedMigrationsAsync()).ToArray();
        var error = await Assert.ThrowsAsync<SqlException>(() => db.GetService<IMigrator>().MigrateAsync("20261128162009_AddSalesInvoiceSettlement"));
        Assert.Equal(51033, error.Number); Assert.Equal(applied, await db.Database.GetAppliedMigrationsAsync());
        Assert.True(await db.SalesInvoices.AnyAsync(x => x.Id == invoice.Id)); Assert.True(await db.Set<SalesInvoiceBusinessEvent>().AnyAsync(x => x.InvoiceId == invoice.Id));
    }

    [Theory]
    [InlineData(InvoiceIssueMode.Offline24)]
    [InlineData(InvoiceIssueMode.OfflineMaintenance)]
    [InlineData(InvoiceIssueMode.OfflineFailure)]
    [InlineData(InvoiceIssueMode.TotalFailure)]
    [InlineData(InvoiceIssueMode.OutsideKsef)]
    public async Task LocalFinalNumberCounterReservationAndHistoryPersistAtomicallyWithoutKsefNumber(InvoiceIssueMode mode)
    {
        await using var db = database.CreateContext(); var invoice = await CreateAsync(db);
        var series = xKsef.Domain.InvoiceNumberSeries.InvoiceNumberSeries.Create(invoice.TenantId, new("FV", "FV", "{prefix}/{number}/{year}", 6, NumberSeriesResetMode.Yearly), "actor", Now);
        db.Add(series); await db.SaveChangesAsync(); invoice.UpdateDraft(invoice.ToDraft() with { NumberSeriesId = series.Id, PlannedIssueDate = new(2026, 11, 29) }, "actor", Now, new());
        invoice.SetKsefRequired(mode != InvoiceIssueMode.OutsideKsef, "actor", Now); await db.SaveChangesAsync();
        invoice.Approve(invoice.Revision, "actor", Now, "{}"); await db.SaveChangesAsync();
        var counter = new InvoiceNumberCounter(invoice.TenantId, series.Id, 2026, 7, "actor", Now); var value = counter.TakeNext("actor", Now);
        var reservation = new InvoiceNumberReservation(invoice.TenantId, invoice.Id, invoice.CurrentApprovalId!.Value, invoice.Revision, Convert.ToBase64String(invoice.RowVersion), series.Id, 1, 2026, value,
            InvoiceNumberFormat.Render(series.Configuration, value, invoice.PlannedIssueDate!.Value), invoice.PlannedIssueDate.Value, Guid.NewGuid(), "actor", Now, "test");
        db.Add(counter); db.Add(reservation); invoice.IssueLocally(reservation, mode, "actor", Now); await db.SaveChangesAsync(); db.ChangeTracker.Clear();
        var read = (await new SalesInvoiceRepository(db).GetAsync(invoice.TenantId, invoice.Id, false, default))!;
        Assert.Equal(DocumentStatus.Issued, read.DocumentStatus); Assert.Equal(mode, read.InvoiceIssueMode); Assert.NotNull(read.InvoiceNumber); Assert.Null(read.KsefNumber);
        var held = await db.Set<InvoiceNumberReservation>().SingleAsync(x => x.Id == reservation.Id);
        Assert.True(held.HoldsNumber); Assert.Equal(InvoiceNumberReservationState.Finalized, held.State); Assert.Equal(mode, held.LocalIssueMode);
        Assert.Equal(8, (await db.Set<InvoiceNumberCounter>().SingleAsync(x => x.TenantId == invoice.TenantId && x.SeriesId == series.Id)).NextValue);
        Assert.Single(await db.Set<SalesInvoiceBusinessEvent>().Where(x => x.InvoiceId == invoice.Id && x.Kind == SalesInvoiceEventKind.Issued).ToArrayAsync());
        await Assert.ThrowsAsync<SqlException>(() => db.Database.ExecuteSqlInterpolatedAsync($"UPDATE SalesInvoices SET KsefStatus=3 WHERE Id={invoice.Id}"));
        await Assert.ThrowsAsync<SqlException>(() => db.Database.ExecuteSqlInterpolatedAsync($"UPDATE InvoiceNumberReservations SET State=2,HoldsNumber=0 WHERE Id={reservation.Id}"));
    }
}
