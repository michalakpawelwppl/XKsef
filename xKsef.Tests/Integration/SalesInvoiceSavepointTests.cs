using System.Data.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.DependencyInjection;
using xKsef.Application.SalesInvoices;
using xKsef.Application.Tenants;
using xKsef.Contracts.SalesInvoices;
using xKsef.Domain.SalesInvoices;
using xKsef.Domain.SalesInvoices.History;
using xKsef.Domain.Tenants;
using xKsef.Infrastructure.Persistence;
using xKsef.Infrastructure.Persistence.Repositories;

namespace xKsef.Tests.Integration;

public sealed partial class BrowserAuthenticationTests
{
    [Theory]
    [InlineData("Create")]
    [InlineData("Update")]
    [InlineData("Delete")]
    [InlineData("DeleteWithHistory")]
    [InlineData("Approve")]
    [InlineData("Unapprove")]
    public async Task SalesInvoice3ELocalSavepointPreservesParentWorkWhenPostSqlAuthorizationFails(string operation)
    {
        await using var f = await Fixture.CreateAsync(); var (tenant, browser, series) = await NumberingScenarioAsync(f);
        var original = operation is "Unapprove" or "DeleteWithHistory" ? await NumberingInvoiceAsync(browser, tenant, series.Id) : await CreateSalesAsync(browser, tenant, IssuanceDraft() with { NumberSeriesId = series.Id });
        if (operation == "DeleteWithHistory")
        {
            using var revoke = await browser.SendAsync(System.Net.Http.HttpMethod.Post, $"/api/sales-invoices/{original.Id}/unapprove", new ApproveSalesInvoiceRequest(original.Version, original.Revision), tenantId: tenant);
            Assert.True(revoke.IsSuccessStatusCode); original = (await ReadSalesDocumentAsync(revoke.Content))!; operation = "Delete";
        }
        var target = operation == "Create" ? Guid.NewGuid() : original.Id;
        var permission = operation switch { "Delete" => TenantPermissions.SalesInvoicesDeleteDraft, "Approve" => TenantPermissions.SalesInvoicesApprove, "Unapprove" => TenantPermissions.SalesInvoicesUnapprove, _ => TenantPermissions.SalesInvoicesEditDraft };
        using var scope = f.Scope(); var provider = scope.ServiceProvider;
        var afterSql = new AfterInvoiceSql(() => throw new TenantPermissionDeniedException(permission));
        await using var db = new AppDbContext(new DbContextOptionsBuilder<AppDbContext>().UseSqlServer(provider.GetRequiredService<AppDbContext>().Database.GetConnectionString()).AddInterceptors(afterSql).Options);
        var service = ActivatorUtilities.CreateInstance<SalesInvoiceService>(provider, new SalesInvoiceRepository(db), C1Permissions(db));
        var historyBefore = await db.Set<SalesInvoiceBusinessEvent>().CountAsync(x => x.TenantId == tenant);
        var snapshotsBefore = await db.Set<SalesInvoiceHistorySnapshot>().CountAsync(x => x.TenantId == tenant);
        await using (var parent = await TenantAuthorizationTransactions.BeginBusinessAsync(db, tenant, [target]))
        {
            var marker = ParentMarker(); db.Add(marker); await db.SaveChangesAsync(); afterSql.Armed = true;
            var data = SalesInvoiceContractMapper.ToDomain(original.Draft with { Notes = "must not survive", Lines = original.Draft.Lines.Reverse().Select(x => x with { Id = operation == "Create" ? Guid.Empty : x.Id, UnitPrice = new(200m) }).Append(new SalesInvoiceLineDto { Description = "new row", Unit = "szt", Quantity = new(1m), UnitPrice = new(10m) }).ToArray() });
            Task Call() => operation switch
            {
                "Create" => service.CreateAsync(tenant, f.UserId, data, default, target),
                "Update" => service.UpdateAsync(tenant, target, f.UserId, Convert.FromBase64String(original.Version), data),
                "Delete" => service.DeleteAsync(tenant, target, f.UserId, Convert.FromBase64String(original.Version)),
                "Approve" => service.ApproveAsync(tenant, target, f.UserId, Convert.FromBase64String(original.Version), original.Revision),
                _ => service.UnapproveAsync(tenant, target, f.UserId, Convert.FromBase64String(original.Version), original.Revision)
            };
            await Assert.ThrowsAsync<TenantPermissionDeniedException>(Call);
            Assert.Equal(1, afterSql.Calls); Assert.Same(marker, db.TaxEntities.Local.Single(x => x.Id == marker.Id));
            Assert.Equal(EntityState.Unchanged, db.Entry(marker).State);
            if (operation == "Create")
            {
                Assert.False(await db.SalesInvoices.AnyAsync(x => x.Id == target));
                Assert.False(await db.Set<SalesInvoiceIdentity>().AnyAsync(x => x.InvoiceId == target && x.TenantId == tenant));
            }
            else
            {
                var retained = await db.SalesInvoices.AsNoTracking().SingleAsync(x => x.Id == target);
                Assert.Equal(original.Version, Convert.ToBase64String(retained.RowVersion)); Assert.Equal(original.Revision, retained.Revision); Assert.Equal(original.Draft.Notes, retained.Notes);
                Assert.Equal((DocumentStatus)original.DocumentStatus, retained.DocumentStatus);
            }
            Assert.Equal(historyBefore, await db.Set<SalesInvoiceBusinessEvent>().CountAsync(x => x.TenantId == tenant));
            Assert.Equal(snapshotsBefore, await db.Set<SalesInvoiceHistorySnapshot>().CountAsync(x => x.TenantId == tenant));
            // A second successful SQL write proves that the parent is still usable after the local rollback.
            marker.Name = "parent continued"; await db.SaveChangesAsync(); await parent.CommitAsync();
            using var check = f.Scope(); var persisted = check.ServiceProvider.GetRequiredService<AppDbContext>();
            Assert.Equal("parent continued", (await persisted.TaxEntities.SingleAsync(x => x.Id == marker.Id)).Name);
            Assert.Equal(historyBefore, await persisted.Set<SalesInvoiceBusinessEvent>().CountAsync(x => x.TenantId == tenant));
            Assert.Equal(snapshotsBefore, await persisted.Set<SalesInvoiceHistorySnapshot>().CountAsync(x => x.TenantId == tenant));
            if (operation == "Create") Assert.False(await persisted.SalesInvoices.AnyAsync(x => x.Id == target));
            else Assert.Equal(original.Version, Convert.ToBase64String(await persisted.SalesInvoices.Where(x => x.Id == target).Select(x => x.RowVersion).SingleAsync()));
            if (operation != "Create")
            {
                var lines = await persisted.Set<SalesInvoiceLine>().Where(x => x.TenantId == tenant && x.SalesInvoiceId == target).OrderBy(x => x.Ordinal).ToArrayAsync();
                Assert.Equal(original.Draft.Lines.Select(x => x.Id), lines.Select(x => x.Id)); Assert.Equal(original.Draft.Lines.Select(x => x.UnitPrice?.Value), lines.Select(x => x.UnitPrice));
                Assert.Equal(Enumerable.Range(1, lines.Length), lines.Select(x => x.Ordinal));
                Assert.All(await persisted.Set<SalesInvoiceApproval>().Where(x => x.TenantId == tenant && x.SalesInvoiceId == target).ToArrayAsync(), x => Assert.Equal(target, x.LiveSalesInvoiceId));
            }
            persisted.Remove(await persisted.TaxEntities.SingleAsync(x => x.Id == marker.Id)); await persisted.SaveChangesAsync();
        }
    }

    [Fact]
    public async Task SalesInvoice3ELocalSavepointRejectsMixedPendingWorkWithoutDiscardingIt()
    {
        await using var f = await Fixture.CreateAsync(); var tenant = await f.CreateTenantAsync(); var browser = f.Browser(); using var login = await browser.LoginAsync(); await browser.CsrfAsync(); var original = await CreateSalesAsync(browser, tenant);
        using var scope = f.Scope(); var db = scope.ServiceProvider.GetRequiredService<AppDbContext>(); var service = scope.ServiceProvider.GetRequiredService<ISalesInvoiceService>();
        await using var parent = await TenantAuthorizationTransactions.BeginBusinessAsync(db, tenant, [original.Id]); var marker = ParentMarker(); db.Add(marker);
        await Assert.ThrowsAsync<InvalidOperationException>(() => service.UpdateAsync(tenant, original.Id, f.UserId, Convert.FromBase64String(original.Version), SalesInvoiceContractMapper.ToDomain(original.Draft with { Notes = "rejected mixed unit" })));
        Assert.Equal(EntityState.Added, db.Entry(marker).State); Assert.Same(marker, db.TaxEntities.Local.Single(x => x.Id == marker.Id));
        await db.SaveChangesAsync(); await parent.CommitAsync();
        using var check = f.Scope(); var clean = check.ServiceProvider.GetRequiredService<AppDbContext>(); Assert.Equal(original.Version, Convert.ToBase64String(await clean.SalesInvoices.Where(x => x.Id == original.Id).Select(x => x.RowVersion).SingleAsync()));
        Assert.True(await clean.TaxEntities.AnyAsync(x => x.Id == marker.Id)); clean.Remove(await clean.TaxEntities.SingleAsync(x => x.Id == marker.Id)); await clean.SaveChangesAsync();
    }

    [Fact]
    public async Task SalesInvoice3ELocalSavepointRollsBackUsingAnIndependentTokenAfterCancellation()
    {
        await using var f = await Fixture.CreateAsync(); var tenant = await f.CreateTenantAsync(); var browser = f.Browser(); using var login = await browser.LoginAsync(); await browser.CsrfAsync(); var original = await CreateSalesAsync(browser, tenant);
        using var scope = f.Scope(); var provider = scope.ServiceProvider; using var cancelled = new CancellationTokenSource();
        var afterSql = new AfterInvoiceSql(() => { cancelled.Cancel(); throw new OperationCanceledException(cancelled.Token); });
        await using var db = new AppDbContext(new DbContextOptionsBuilder<AppDbContext>().UseSqlServer(provider.GetRequiredService<AppDbContext>().Database.GetConnectionString()).AddInterceptors(afterSql).Options);
        var service = ActivatorUtilities.CreateInstance<SalesInvoiceService>(provider, new SalesInvoiceRepository(db), C1Permissions(db)); var marker = ParentMarker();
        await using (var parent = await TenantAuthorizationTransactions.BeginBusinessAsync(db, tenant, [original.Id]))
        {
            db.Add(marker); await db.SaveChangesAsync(); afterSql.Armed = true;
            await Assert.ThrowsAnyAsync<OperationCanceledException>(() => service.UpdateAsync(tenant, original.Id, f.UserId, Convert.FromBase64String(original.Version), SalesInvoiceContractMapper.ToDomain(original.Draft with { Notes = "cancelled" }), cancelled.Token));
            await parent.CommitAsync(CancellationToken.None);
        }
        using var check = f.Scope(); var clean = check.ServiceProvider.GetRequiredService<AppDbContext>(); Assert.Equal(original.Version, Convert.ToBase64String(await clean.SalesInvoices.Where(x => x.Id == original.Id).Select(x => x.RowVersion).SingleAsync()));
        Assert.True(await clean.TaxEntities.AnyAsync(x => x.Id == marker.Id)); clean.Remove(await clean.TaxEntities.SingleAsync(x => x.Id == marker.Id)); await clean.SaveChangesAsync();
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task SalesInvoice3EFailedCheckpointRollbackMakesBothEfAndNativeCommitImpossible(bool failFullRollback)
    {
        await using var f = await Fixture.CreateAsync(); var tenant = await f.CreateTenantAsync(); var browser = f.Browser(); using var login = await browser.LoginAsync(); await browser.CsrfAsync(); var original = await CreateSalesAsync(browser, tenant);
        using var scope = f.Scope(); var provider = scope.ServiceProvider;
        var afterSql = new AfterInvoiceSql(() => throw new IOException("controlled failure after SQL")); var rollback = new RejectCheckpointRollback(failFullRollback);
        await using var db = new AppDbContext(new DbContextOptionsBuilder<AppDbContext>().UseSqlServer(provider.GetRequiredService<AppDbContext>().Database.GetConnectionString()).AddInterceptors(afterSql, rollback).Options);
        var service = ActivatorUtilities.CreateInstance<SalesInvoiceService>(provider, new SalesInvoiceRepository(db), C1Permissions(db)); var marker = ParentMarker();
        await using var parent = await TenantAuthorizationTransactions.BeginBusinessAsync(db, tenant, [original.Id]); var native = parent.GetDbTransaction(); db.Add(marker); await db.SaveChangesAsync(); afterSql.Armed = true;
        await Assert.ThrowsAsync<InvalidOperationException>(() => service.UpdateAsync(tenant, original.Id, f.UserId, Convert.FromBase64String(original.Version), SalesInvoiceContractMapper.ToDomain(original.Draft with { Notes = "unsafe" })));
        Assert.True(rollback.CheckpointAttempts > 0);
        await Assert.ThrowsAnyAsync<Exception>(() => parent.CommitAsync()); await Assert.ThrowsAnyAsync<Exception>(() => native.CommitAsync());
        using var check = f.Scope(); var clean = check.ServiceProvider.GetRequiredService<AppDbContext>(); Assert.False(await clean.TaxEntities.AnyAsync(x => x.Id == marker.Id));
        Assert.Equal(original.Version, Convert.ToBase64String(await clean.SalesInvoices.Where(x => x.Id == original.Id).Select(x => x.RowVersion).SingleAsync()));
        Assert.Single(await clean.Set<SalesInvoiceBusinessEvent>().Where(x => x.TenantId == tenant).ToArrayAsync()); Assert.False(await clean.Set<SalesInvoiceHistorySnapshot>().AnyAsync(x => x.TenantId == tenant));
    }

    [Fact]
    public async Task SalesInvoice3EMarsUsesAnExplicitCheckpointAndLeavesEarlierWorkCommittable()
    {
        await using var f = await Fixture.CreateAsync(); var tenant = await f.CreateTenantAsync();
        using var scope = f.Scope(); var provider = scope.ServiceProvider; var connection = new Microsoft.Data.SqlClient.SqlConnectionStringBuilder(provider.GetRequiredService<AppDbContext>().Database.GetConnectionString()) { MultipleActiveResultSets = true };
        var afterSql = new AfterInvoiceSql(() => throw new IOException("controlled MARS post-SQL failure"));
        await using var db = new AppDbContext(new DbContextOptionsBuilder<AppDbContext>().UseSqlServer(connection.ConnectionString).AddInterceptors(afterSql).Options); var marker = ParentMarker(); var id = Guid.NewGuid();
        await using (var parent = await TenantAuthorizationTransactions.BeginBusinessAsync(db, tenant, [id]))
        {
            db.Add(marker); await db.SaveChangesAsync(); afterSql.Armed = true; var service = ActivatorUtilities.CreateInstance<SalesInvoiceService>(provider, new SalesInvoiceRepository(db), C1Permissions(db));
            await Assert.ThrowsAsync<IOException>(() => service.CreateAsync(tenant, f.UserId, new(), default, id)); Assert.Equal(1, afterSql.Calls); await parent.CommitAsync();
        }
        using var check = f.Scope(); var clean = check.ServiceProvider.GetRequiredService<AppDbContext>(); Assert.False(await clean.SalesInvoices.AnyAsync(x => x.Id == id));
        Assert.False(await clean.Set<SalesInvoiceIdentity>().AnyAsync(x => x.InvoiceId == id)); Assert.False(await clean.Set<SalesInvoiceBusinessEvent>().AnyAsync(x => x.InvoiceId == id)); Assert.True(await clean.TaxEntities.AnyAsync(x => x.Id == marker.Id));
        clean.Remove(await clean.TaxEntities.SingleAsync(x => x.Id == marker.Id)); await clean.SaveChangesAsync();
    }

    [Fact]
    public async Task SalesInvoice3EDoomedSqlTransactionIsAbortedInsteadOfAllowingAnUnsafeParentCommit()
    {
        await using var f = await Fixture.CreateAsync(); var tenant = await f.CreateTenantAsync(); var browser = f.Browser(); using var login = await browser.LoginAsync(); await browser.CsrfAsync(); var original = await CreateSalesAsync(browser, tenant);
        using var scope = f.Scope(); var provider = scope.ServiceProvider; AppDbContext? current = null; var observedState = 0;
        var afterSql = new AfterInvoiceSql(async () =>
        {
            await using var command = current!.Database.GetDbConnection().CreateCommand(); command.Transaction = current.Database.CurrentTransaction!.GetDbTransaction();
            command.CommandText = "SET XACT_ABORT ON; BEGIN TRY INSERT INTO TaxEntities (Id,Nip,Name) VALUES (NEWID(),NULL,N'Controlled doomed test'); END TRY BEGIN CATCH SELECT XACT_STATE(); END CATCH;";
            // Read the state before SQL Server reports batch-end 3998 and automatically aborts the transaction.
            // ExecuteScalarAsync drains the batch first and therefore never exposes this row on that error path.
            await using (var reader = await command.ExecuteReaderAsync())
                if (await reader.ReadAsync()) observedState = Convert.ToInt32(reader.GetValue(0));
            throw new IOException("controlled error in a genuinely doomed SQL transaction");
        });
        await using var db = new AppDbContext(new DbContextOptionsBuilder<AppDbContext>().UseSqlServer(provider.GetRequiredService<AppDbContext>().Database.GetConnectionString()).AddInterceptors(afterSql).Options); current = db;
        var service = ActivatorUtilities.CreateInstance<SalesInvoiceService>(provider, new SalesInvoiceRepository(db), C1Permissions(db)); var marker = ParentMarker();
        await using var parent = await TenantAuthorizationTransactions.BeginBusinessAsync(db, tenant, [original.Id]); db.Add(marker); await db.SaveChangesAsync(); afterSql.Armed = true;
        var error = await Assert.ThrowsAsync<InvalidOperationException>(() => service.UpdateAsync(tenant, original.Id, f.UserId, Convert.FromBase64String(original.Version), SalesInvoiceContractMapper.ToDomain(original.Draft with { Notes = "doomed" })));
        Assert.Equal(1, afterSql.Calls); Assert.True(observedState == -1, error.ToString()); await Assert.ThrowsAnyAsync<Exception>(() => parent.CommitAsync());
        using var check = f.Scope(); var clean = check.ServiceProvider.GetRequiredService<AppDbContext>(); Assert.False(await clean.TaxEntities.AnyAsync(x => x.Id == marker.Id));
        Assert.Equal(original.Version, Convert.ToBase64String(await clean.SalesInvoices.Where(x => x.Id == original.Id).Select(x => x.RowVersion).SingleAsync()));
        Assert.Single(await clean.Set<SalesInvoiceBusinessEvent>().Where(x => x.TenantId == tenant).ToArrayAsync()); Assert.False(await clean.Set<SalesInvoiceHistorySnapshot>().AnyAsync(x => x.TenantId == tenant));
    }

    [Fact]
    public async Task SalesInvoice3ELocalRollbackRetainsUnrelatedPendingChangesAddedAfterSql()
    {
        await using var f = await Fixture.CreateAsync(); var tenant = await f.CreateTenantAsync(); var browser = f.Browser(); using var login = await browser.LoginAsync(); await browser.CsrfAsync(); var original = await CreateSalesAsync(browser, tenant);
        using var scope = f.Scope(); var provider = scope.ServiceProvider; AppDbContext? current = null; var before = ParentMarker(); var pending = ParentMarker();
        var afterSql = new AfterInvoiceSql(() => { current!.Add(pending); throw new TenantPermissionDeniedException(TenantPermissions.SalesInvoicesEditDraft); });
        await using var db = new AppDbContext(new DbContextOptionsBuilder<AppDbContext>().UseSqlServer(provider.GetRequiredService<AppDbContext>().Database.GetConnectionString()).AddInterceptors(afterSql).Options); current = db;
        var service = ActivatorUtilities.CreateInstance<SalesInvoiceService>(provider, new SalesInvoiceRepository(db), C1Permissions(db));
        await using (var parent = await TenantAuthorizationTransactions.BeginBusinessAsync(db, tenant, [original.Id]))
        {
            db.Add(before); await db.SaveChangesAsync(); afterSql.Armed = true;
            await Assert.ThrowsAsync<TenantPermissionDeniedException>(() => service.UpdateAsync(tenant, original.Id, f.UserId, Convert.FromBase64String(original.Version), SalesInvoiceContractMapper.ToDomain(original.Draft with { Notes = "rejected" })));
            Assert.Equal(EntityState.Added, db.Entry(pending).State); Assert.Same(pending, db.TaxEntities.Local.Single(x => x.Id == pending.Id)); Assert.Equal(EntityState.Unchanged, db.Entry(before).State);
            await db.SaveChangesAsync(); await parent.CommitAsync();
        }
        using var check = f.Scope(); var clean = check.ServiceProvider.GetRequiredService<AppDbContext>(); Assert.True(await clean.TaxEntities.AnyAsync(x => x.Id == before.Id)); Assert.True(await clean.TaxEntities.AnyAsync(x => x.Id == pending.Id));
        Assert.Equal(original.Version, Convert.ToBase64String(await clean.SalesInvoices.Where(x => x.Id == original.Id).Select(x => x.RowVersion).SingleAsync()));
        clean.RemoveRange(await clean.TaxEntities.Where(x => x.Id == before.Id || x.Id == pending.Id).ToArrayAsync()); await clean.SaveChangesAsync();
    }

    [Fact]
    public async Task SalesInvoice3ECoordinatorRetainsTheOriginalFatalCheckpointFailureAndCannotPersistAResult()
    {
        await using var f = await Fixture.CreateAsync(); var tenant = await f.CreateTenantAsync(); var invoice = Guid.NewGuid(); var operation = Guid.NewGuid();
        using var scope = f.Scope(); var provider = scope.ServiceProvider; var afterSql = new AfterInvoiceSql(() => throw new IOException("controlled nested failure")) { Armed = true };
        await using var db = new AppDbContext(new DbContextOptionsBuilder<AppDbContext>().UseSqlServer(provider.GetRequiredService<AppDbContext>().Database.GetConnectionString()).AddInterceptors(afterSql, new RejectCheckpointRollback(true)).Options);
        var repository = new SalesInvoiceRepository(db); var core = ActivatorUtilities.CreateInstance<SalesInvoiceService>(provider, repository);
        var executor = new SalesInvoiceOperationExecutor(db, repository, f.Clock);
        var commands = new xKsef.Application.SalesInvoices.Operations.SalesInvoiceOperations(core, executor, provider.GetRequiredService<ITenantAccessService>(), provider.GetRequiredService<ITenantPermissionService>());
        var error = await Assert.ThrowsAsync<InvalidOperationException>(() => commands.CreateAsync(tenant, f.UserId, invoice, operation, new())); Assert.Contains("discarded", error.Message); Assert.IsType<AggregateException>(error.InnerException);
        using var check = f.Scope(); var clean = check.ServiceProvider.GetRequiredService<AppDbContext>(); Assert.False(await clean.SalesInvoices.AnyAsync(x => x.Id == invoice));
        Assert.False(await clean.Set<SalesInvoiceIdentity>().AnyAsync(x => x.InvoiceId == invoice)); Assert.False(await clean.Set<xKsef.Domain.SalesInvoices.Operations.SalesInvoiceOperation>().AnyAsync(x => x.OperationId == operation && x.TenantId == tenant));
        Assert.False(await clean.Set<SalesInvoiceBusinessEvent>().AnyAsync(x => x.InvoiceId == invoice && x.TenantId == tenant));
    }

    private static TaxEntity ParentMarker() => new() { Id = Guid.NewGuid(), Nip = Guid.NewGuid().ToString("N")[..10], Name = "parent before invoice" };
    private sealed class AfterInvoiceSql(Func<Task> action) : SaveChangesInterceptor
    {
        public bool Armed { get; set; }
        public int Calls { get; private set; }
        public override async ValueTask<int> SavedChangesAsync(SaveChangesCompletedEventData eventData, int result, CancellationToken cancellationToken = default)
        { if (Armed) { Armed = false; Calls++; await action(); } return result; }
    }
    private sealed class RejectCheckpointRollback(bool failFull) : DbTransactionInterceptor
    {
        public int CheckpointAttempts { get; private set; }
        public override ValueTask<InterceptionResult> RollingBackToSavepointAsync(DbTransaction transaction, TransactionEventData eventData, InterceptionResult result, CancellationToken cancellationToken = default)
        { CheckpointAttempts++; throw new IOException("controlled checkpoint rollback failure"); }
        public override ValueTask<InterceptionResult> TransactionRollingBackAsync(DbTransaction transaction, TransactionEventData eventData, InterceptionResult result, CancellationToken cancellationToken = default)
        { if (failFull) throw new IOException("controlled full rollback failure"); return ValueTask.FromResult(result); }
    }
}
