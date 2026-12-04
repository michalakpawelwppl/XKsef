using System.Diagnostics;
using System.Net;
using System.Text.Json;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.DependencyInjection;
using xKsef.Application.SalesInvoices;
using xKsef.Application.SalesInvoices.Operations;
using xKsef.Application.InvoiceNumbering;
using xKsef.Application.Tenants;
using xKsef.Contracts.SalesInvoices;
using xKsef.Contracts.Tenants;
using xKsef.Domain.SalesInvoices;
using xKsef.Domain.SalesInvoices.History;
using xKsef.Domain.SalesInvoices.Operations;
using xKsef.Infrastructure.Persistence;
using xKsef.Infrastructure.Persistence.Repositories;

namespace xKsef.Tests.Integration;

public sealed partial class BrowserAuthenticationTests
{
    private static async Task<SalesInvoiceOperationResult> OperationAsync(Fixture fixture, Func<ISalesInvoiceOperations, Task<SalesInvoiceOperationResult>> action)
    {
        using var scope = fixture.Scope(); return await action(scope.ServiceProvider.GetRequiredService<ISalesInvoiceOperations>());
    }
    private static Task<SalesInvoiceOperationResult> CreateOperationAsync(Fixture fixture, Guid tenant, Guid invoice, Guid operation, SalesInvoiceDraft draft)
        => OperationAsync(fixture, service => service.CreateAsync(tenant, fixture.UserId, invoice, operation, draft));

    [Fact]
    public async Task SalesInvoiceOperationCreateReplaysOriginalOutcomeAndReturnsCurrentDocumentAfterNewScope()
    {
        await using var f = await Fixture.CreateAsync(); var tenant = await f.CreateTenantAsync(); var invoice = Guid.NewGuid(); var operation = Guid.NewGuid(); var draft = new SalesInvoiceDraft { Notes = "Initial" };
        var first = await CreateOperationAsync(f, tenant, invoice, operation, draft);
        Assert.False(first.Replayed); Assert.Equal(SalesInvoiceOperationStatus.Succeeded, first.Original!.Status); Assert.Equal(invoice, first.Current!.Id);
        using (var scope = f.Scope())
            await scope.ServiceProvider.GetRequiredService<ISalesInvoiceService>().UpdateAsync(tenant, invoice, f.UserId, first.Current.RowVersion, first.Current.ToDraft() with { Notes = "Later change" });
        for (var attempt = 0; attempt < 3; attempt++)
        {
            var replay = await CreateOperationAsync(f, tenant, invoice, operation, draft);
            Assert.True(replay.Replayed); Assert.Equal(first.Original, replay.Original); Assert.Equal("Later change", replay.Current!.ToDraft().Notes);
            Assert.NotEqual(first.Original.Version, Convert.ToBase64String(replay.Current.RowVersion));
        }
        using var check = f.Scope(); var db = check.ServiceProvider.GetRequiredService<AppDbContext>();
        var history = Assert.Single(await db.Set<SalesInvoiceBusinessEvent>().Where(x => x.InvoiceId == invoice).ToArrayAsync()); Assert.Equal(operation, history.OperationId);
        Assert.Single(await db.Set<SalesInvoiceOperation>().Where(x => x.TenantId == tenant).ToArrayAsync());
    }

    [Fact]
    public async Task SalesInvoiceOperationCompletedCreateCanBeReplayedFromAnotherOperatingSystemProcess()
    {
        await using var f = await Fixture.CreateAsync(); var tenant = await f.CreateTenantAsync(); var invoice = Guid.NewGuid(); var operation = Guid.NewGuid(); var draft = new SalesInvoiceDraft { Notes = "Process restart" };
        var first = await CreateOperationAsync(f, tenant, invoice, operation, draft);
        await f.Host.StopAsync(); // The original API host is stopped before another OS process replays the result.
        var root = new DirectoryInfo(AppContext.BaseDirectory); while (root is not null && !File.Exists(Path.Combine(root.FullName, "xKsef.slnx"))) root = root.Parent;
        Assert.NotNull(root); var configuration = new DirectoryInfo(AppContext.BaseDirectory).Parent!.Name;
        var assembly = Path.Combine(root.FullName, "xKsef.Tests.OperationReplayProbe", "bin", configuration, "net10.0", "xKsef.Tests.OperationReplayProbe.dll"); Assert.True(File.Exists(assembly));
        var start = new ProcessStartInfo("dotnet") { RedirectStandardOutput = true, RedirectStandardError = true, UseShellExecute = false, CreateNoWindow = true };
        start.ArgumentList.Add(assembly); start.ArgumentList.Add(SqlServerTestDatabase.DatabaseName);
        start.Environment["XKSEF_TEST_REPLAY_INPUT"] = JsonSerializer.Serialize(new { Tenant = tenant, Invoice = invoice, Operation = operation, Actor = f.UserId, Draft = draft });
        using var process = Process.Start(start)!; var output = process.StandardOutput.ReadToEndAsync(); var error = process.StandardError.ReadToEndAsync();
        try { await process.WaitForExitAsync().WaitAsync(TimeSpan.FromSeconds(30)); }
        catch { process.Kill(entireProcessTree: true); throw; }
        Assert.Equal(0, process.ExitCode); Assert.Empty(await error);
        using var json = JsonDocument.Parse(await output); Assert.NotEqual(Environment.ProcessId, json.RootElement.GetProperty("ProcessId").GetInt32());
        Assert.True(json.RootElement.GetProperty("Replayed").GetBoolean()); Assert.Equal(invoice, json.RootElement.GetProperty("CurrentId").GetGuid());
        Assert.Equal(first.Original!.Version, json.RootElement.GetProperty("Original").GetProperty("Version").GetString());
    }

    [Fact]
    public async Task SalesInvoiceOperationKeyCannotBeReusedWithDifferentPayloadKindOrInvoice()
    {
        await using var f = await Fixture.CreateAsync(); var (tenant, _, _) = await NumberingScenarioAsync(f); var invoice = Guid.NewGuid(); var operation = Guid.NewGuid();
        var first = await CreateOperationAsync(f, tenant, invoice, operation, new());
        await Assert.ThrowsAsync<SalesInvoiceOperationConflictException>(() => CreateOperationAsync(f, tenant, invoice, operation, new() { Notes = "Changed" }));
        await Assert.ThrowsAsync<SalesInvoiceOperationConflictException>(() => CreateOperationAsync(f, tenant, Guid.NewGuid(), operation, new()));
        await Assert.ThrowsAsync<SalesInvoiceOperationConflictException>(() => OperationAsync(f, service => service.UnapproveAsync(tenant, f.UserId, invoice, operation, first.Current!.RowVersion, first.Current.Revision)));
    }

    [Fact]
    public async Task SalesInvoiceOperationReplayNeverRecreatesDeletedDraftAndNewKeyCannotReuseDeletedIdentity()
    {
        await using var f = await Fixture.CreateAsync(); var tenant = await f.CreateTenantAsync(); var invoice = Guid.NewGuid(); var operation = Guid.NewGuid();
        var first = await CreateOperationAsync(f, tenant, invoice, operation, new());
        using (var scope = f.Scope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>(); db.SalesInvoices.Remove(await db.SalesInvoices.SingleAsync(x => x.Id == invoice)); await db.SaveChangesAsync();
        }
        var replay = await CreateOperationAsync(f, tenant, invoice, operation, new()); Assert.True(replay.Replayed); Assert.Null(replay.Current); Assert.Equal(first.Original, replay.Original);
        var fresh = await CreateOperationAsync(f, tenant, invoice, Guid.NewGuid(), new()); Assert.Equal(SalesInvoiceOperationStatus.Failed, fresh.Original!.Status); Assert.Null(fresh.Current);
        using var check = f.Scope(); Assert.False(await check.ServiceProvider.GetRequiredService<AppDbContext>().SalesInvoices.AnyAsync(x => x.Id == invoice));
    }

    [Fact]
    public async Task SalesInvoiceOperationTenantIsolationAndRevokedMembershipAreCheckedBeforeReplay()
    {
        await using var f = await Fixture.CreateAsync(); var tenant = await f.CreateTenantAsync(); var other = await f.CreateTenantAsync(); var operation = Guid.NewGuid(); var invoice = Guid.NewGuid();
        await CreateOperationAsync(f, tenant, invoice, operation, new());
        var independent = await CreateOperationAsync(f, other, Guid.NewGuid(), operation, new()); Assert.False(independent.Replayed); Assert.Equal(other, independent.Current!.TenantId);
        using (var scope = f.Scope()) await TestAuthorizationWrites.DeleteAsync(scope.ServiceProvider.GetRequiredService<AppDbContext>(), scope.ServiceProvider.GetRequiredService<AppDbContext>().UserTenants.Where(x => x.TenantId == tenant && x.UserId == f.UserId));
        await Assert.ThrowsAsync<TenantPermissionDeniedException>(() => CreateOperationAsync(f, tenant, invoice, operation, new()));
        using (var scope = f.Scope())
            await Assert.ThrowsAsync<TenantPermissionDeniedException>(() => scope.ServiceProvider.GetRequiredService<ISalesInvoiceOperations>().CreateAsync(tenant, f.OtherId, invoice, operation, new()));
    }

    [Fact]
    public async Task SalesInvoiceOperationApprovalReplayPreservesOriginalStatusAfterUnapprovalAndChecksCurrentRole()
    {
        await using var f = await Fixture.CreateAsync(); var (tenant, browser, series) = await NumberingScenarioAsync(f);
        var draft = await CreateSalesAsync(browser, tenant, IssuanceDraft() with { NumberSeriesId = series.Id }); var operation = Guid.NewGuid(); var version = Convert.FromBase64String(draft.Version);
        var approved = await OperationAsync(f, s => s.ApproveAsync(tenant, f.UserId, draft.Id, operation, version, draft.Revision));
        Assert.Equal(SalesInvoiceOperationStatus.Succeeded, approved.Original!.Status);
        var unapproved = await OperationAsync(f, s => s.UnapproveAsync(tenant, f.UserId, draft.Id, Guid.NewGuid(), approved.Current!.RowVersion, approved.Current.Revision));
        var replay = await OperationAsync(f, s => s.ApproveAsync(tenant, f.UserId, draft.Id, operation, version, draft.Revision));
        Assert.True(replay.Replayed); Assert.Equal(DocumentStatus.Approved, replay.Original!.DocumentStatus); Assert.Equal(DocumentStatus.Draft, replay.Current!.DocumentStatus);
        var stale = await OperationAsync(f, s => s.ApproveAsync(tenant, f.UserId, draft.Id, Guid.NewGuid(), version, draft.Revision));
        Assert.Equal(SalesInvoiceOperationStatus.Failed, stale.Original!.Status); Assert.Equal("InvoiceConflict", stale.Original.Code);
        using (var scope = f.Scope()) await TestAuthorizationWrites.UpdateAsync(scope.ServiceProvider.GetRequiredService<AppDbContext>(), scope.ServiceProvider.GetRequiredService<AppDbContext>().UserTenants.Where(x => x.TenantId == tenant && x.UserId == f.UserId), y => y.Role = TenantRoles.User);
        await Assert.ThrowsAsync<TenantPermissionDeniedException>(() => OperationAsync(f, s => s.ApproveAsync(tenant, f.UserId, draft.Id, operation, version, draft.Revision)));
    }

    [Fact]
    public async Task SalesInvoiceOperationConcurrentRequestsWithOneKeyExecuteOnceOnIndependentContexts()
    {
        await using var f = await Fixture.CreateAsync(); var tenant = await f.CreateTenantAsync(); var invoice = Guid.NewGuid(); var operation = Guid.NewGuid();
        var start = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        async Task<SalesInvoiceOperationResult> Run() { await start.Task; return await CreateOperationAsync(f, tenant, invoice, operation, new()); }
        var tasks = Enumerable.Range(0, 4).Select(_ => Run()).ToArray(); start.SetResult(); var results = await Task.WhenAll(tasks);
        Assert.Single(results, x => !x.Replayed && x.Original is not null);
        Assert.All(results, x => Assert.True(x.Replayed || x.InProgress || x.Original?.Code == "Created"));
        using var scope = f.Scope(); var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        Assert.Single(await db.Set<SalesInvoiceOperation>().Where(x => x.TenantId == tenant).ToArrayAsync()); Assert.Single(await db.Set<SalesInvoiceBusinessEvent>().Where(x => x.InvoiceId == invoice).ToArrayAsync());
    }

    [Fact]
    public async Task SalesInvoiceOperationInFlightRequestReturnsProgressWithoutReexecuting()
    {
        await using var f = await Fixture.CreateAsync(); var tenant = await f.CreateTenantAsync(); var invoice = Guid.NewGuid(); var operation = Guid.NewGuid();
        using var one = f.Scope(); using var two = f.Scope(); var entered = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously); var release = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var command = new SalesInvoiceOperationCommand(tenant, operation, invoice, f.UserId, SalesInvoiceOperationKind.Create, null, new SalesInvoiceDraft());
        var first = one.ServiceProvider.GetRequiredService<ISalesInvoiceOperationExecutor>().ExecuteAsync(command, _ => Task.CompletedTask, async ct =>
        {
            entered.SetResult(); await release.Task.WaitAsync(TimeSpan.FromSeconds(15)); await one.ServiceProvider.GetRequiredService<ISalesInvoiceService>().CreateAsync(tenant, f.UserId, new(), ct, invoice); return new("Created");
        });
        try
        {
            await entered.Task.WaitAsync(TimeSpan.FromSeconds(10));
            var concurrent = await two.ServiceProvider.GetRequiredService<ISalesInvoiceOperationExecutor>().ExecuteAsync(command, _ => Task.CompletedTask, _ => throw new InvalidOperationException("Duplicate execution"));
            Assert.True(concurrent.InProgress); Assert.Null(concurrent.Original); Assert.Null(concurrent.Current);
        }
        finally { release.TrySetResult(); }
        Assert.Equal("Created", (await first).Original!.Code);
    }

    [Fact]
    public async Task SalesInvoiceOperationConcurrentApprovalWithDifferentKeysCannotLoseAnUpdateOrDuplicateHistory()
    {
        await using var f = await Fixture.CreateAsync(); var (tenant, browser, series) = await NumberingScenarioAsync(f);
        var draft = await CreateSalesAsync(browser, tenant, IssuanceDraft() with { NumberSeriesId = series.Id }); var start = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        async Task<SalesInvoiceOperationResult> Run() { await start.Task; return await OperationAsync(f, s => s.ApproveAsync(tenant, f.UserId, draft.Id, Guid.NewGuid(), Convert.FromBase64String(draft.Version), draft.Revision)); }
        var one = Run(); var two = Run(); start.SetResult(); var results = await Task.WhenAll(one, two);
        Assert.Single(results, x => x.Original!.Status == SalesInvoiceOperationStatus.Succeeded); Assert.Single(results, x => x.Original!.Status == SalesInvoiceOperationStatus.Failed);
        using var scope = f.Scope(); var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        Assert.Single(await db.Set<SalesInvoiceApproval>().Where(x => x.SalesInvoiceId == draft.Id).ToArrayAsync());
        Assert.Single(await db.Set<SalesInvoiceBusinessEvent>().Where(x => x.InvoiceId == draft.Id && x.Kind == SalesInvoiceEventKind.Approved).ToArrayAsync());
    }

    [Fact]
    public async Task SalesInvoiceOperationUnexpectedFailureAfterSqlWriteRollsBackInvoiceHistoryAndRegistry()
    {
        await using var f = await Fixture.CreateAsync(); var tenant = await f.CreateTenantAsync(); var invoice = Guid.NewGuid(); var operation = Guid.NewGuid();
        using var scope = f.Scope(); var connection = scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.GetConnectionString();
        await using var db = new AppDbContext(new DbContextOptionsBuilder<AppDbContext>().UseSqlServer(connection).AddInterceptors(new OperationSaveFailure()).Options);
        var repository = new SalesInvoiceRepository(db); var executor = new SalesInvoiceOperationExecutor(db, repository, f.Clock);
        await Assert.ThrowsAsync<IOException>(() => executor.ExecuteAsync(new(tenant, operation, invoice, f.UserId, SalesInvoiceOperationKind.Create, null, new SalesInvoiceDraft()), _ => Task.CompletedTask, async ct =>
        {
            await repository.AddAsync(SalesInvoice.Create(tenant, new(), f.UserId, f.Clock.GetUtcNow(), new(), invoiceId: invoice), ct); return new("Created");
        }));
        var check = scope.ServiceProvider.GetRequiredService<AppDbContext>(); Assert.False(await check.SalesInvoices.AnyAsync(x => x.Id == invoice));
        Assert.False(await check.Set<SalesInvoiceBusinessEvent>().AnyAsync(x => x.InvoiceId == invoice)); Assert.False(await check.Set<SalesInvoiceOperation>().AnyAsync(x => x.TenantId == tenant));
        Assert.Equal("Created", (await CreateOperationAsync(f, tenant, invoice, operation, new())).Original!.Code);
    }

    private sealed class OperationSaveFailure : SaveChangesInterceptor
    {
        public override ValueTask<int> SavedChangesAsync(SaveChangesCompletedEventData eventData, int result, CancellationToken cancellationToken = default) => throw new IOException("Test-only post-write failure.");
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task SalesInvoiceOperationBusinessFailureAfterWriteUsesSavepointAndPersistsOnlyFailedOutcome(bool mars)
    {
        await using var f = await Fixture.CreateAsync(); var tenant = await f.CreateTenantAsync(); var invoice = Guid.NewGuid(); var operation = Guid.NewGuid(); using var scope = f.Scope();
        var connection = new SqlConnectionStringBuilder(scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.GetConnectionString()) { MultipleActiveResultSets = mars };
        await using var db = new AppDbContext(new DbContextOptionsBuilder<AppDbContext>().UseSqlServer(connection.ConnectionString).Options); var repository = new SalesInvoiceRepository(db); var executor = new SalesInvoiceOperationExecutor(db, repository, f.Clock);
        var command = new SalesInvoiceOperationCommand(tenant, operation, invoice, f.UserId, SalesInvoiceOperationKind.Create, null, new SalesInvoiceDraft());
        var result = await executor.ExecuteAsync(command, _ => Task.CompletedTask, async ct =>
        {
            await repository.AddAsync(SalesInvoice.Create(tenant, new(), f.UserId, f.Clock.GetUtcNow(), new(), invoiceId: invoice), ct); throw new SalesInvoiceConflictException();
        });
        Assert.Equal(SalesInvoiceOperationStatus.Failed, result.Original!.Status); Assert.Equal("InvoiceConflict", result.Original.Code); Assert.Null(result.Current);
        Assert.False(await db.SalesInvoices.AnyAsync(x => x.Id == invoice)); Assert.False(await db.Set<SalesInvoiceBusinessEvent>().AnyAsync(x => x.InvoiceId == invoice));
        var replay = await executor.ExecuteAsync(command, _ => Task.CompletedTask, _ => throw new IOException("A terminal failure must not be executed again.")); Assert.True(replay.Replayed); Assert.Equal(result.Original, replay.Original);
        await Assert.ThrowsAsync<SalesInvoiceOperationConflictException>(() => executor.ExecuteAsync(command with { Parameters = new SalesInvoiceDraft { Notes = "Changed request" } }, _ => Task.CompletedTask, _ => throw new IOException("Must not execute a changed request with the same key.")));
    }
}

[Collection(LocalDbIntegrationCollection.Name)]
public sealed class SalesInvoiceOperationMigrationTests
{
    [Fact]
    public async Task RegistrySqlRejectsDuplicateKeysForeignTenantResultsAndInvalidStatusAndEfRejectsOutcomeRewrite()
    {
        await using var database = await SqlServerTestDatabase.CreateEmptyAsync(); await using var db = database.CreateContext(); await db.Database.MigrateAsync(); var now = DateTimeOffset.UtcNow;
        var tenant = new xKsef.Domain.Tenants.Tenant { Name = "Registry A", TaxEntity = new() { Name = "A", Nip = Guid.NewGuid().ToString("N")[..10] } };
        var other = new xKsef.Domain.Tenants.Tenant { Name = "Registry B", TaxEntity = new() { Name = "B", Nip = Guid.NewGuid().ToString("N")[..10] } }; db.AddRange(tenant, other); await db.SaveChangesAsync();
        var invoice = SalesInvoice.Create(tenant.Id, new(), "actor", now, new()); db.Add(invoice); await db.SaveChangesAsync();
        var first = new SalesInvoiceOperation(tenant.Id, Guid.NewGuid(), invoice.Id, SalesInvoiceOperationKind.Create, "actor", "Name", "sales-invoice/v1", new byte[32], now);
        var second = new SalesInvoiceOperation(tenant.Id, Guid.NewGuid(), invoice.Id, SalesInvoiceOperationKind.Approve, "actor", "Name", "sales-invoice/v1", new byte[32], now);
        first.Record(invoice, null, true, "Created", now); second.Record(invoice, null, true, "ValidationFailed", now, failed: true); db.AddRange(first, second); await db.SaveChangesAsync();
        var duplicate = await Assert.ThrowsAsync<SqlException>(() => db.Database.ExecuteSqlInterpolatedAsync($"UPDATE SalesInvoiceOperations SET OperationId={first.OperationId} WHERE TenantId={tenant.Id} AND OperationId={second.OperationId}")); Assert.Contains(duplicate.Number, new[] { 2601, 2627 });
        var foreign = await Assert.ThrowsAsync<SqlException>(() => db.Database.ExecuteSqlInterpolatedAsync($"UPDATE SalesInvoiceOperations SET TenantId={other.Id} WHERE TenantId={tenant.Id} AND OperationId={first.OperationId}")); Assert.Equal(547, foreign.Number);
        var invalid = await Assert.ThrowsAsync<SqlException>(() => db.Database.ExecuteSqlInterpolatedAsync($"UPDATE SalesInvoiceOperations SET Status=99 WHERE TenantId={tenant.Id} AND OperationId={first.OperationId}")); Assert.Equal(547, invalid.Number);
        foreach (var assignment in new[] { "Kind=99", "ResultKsefStatus=-1", "ResultKsefStatus=6", "ResultIssueMode=-1", "ResultIssueMode=6", "ResultRevision=0", "ResultDocumentStatus=4", "CompletedAt=NULL", "ResultInvoiceId=NULL" })
        {
            // Assignments are fixed test literals, never user input.
#pragma warning disable EF1003 // Fixed literal assignments above; identifiers are parameters.
            var error = await Assert.ThrowsAsync<SqlException>(() => db.Database.ExecuteSqlRawAsync("UPDATE SalesInvoiceOperations SET " + assignment + " WHERE OperationId={0} AND TenantId={1}", first.OperationId, tenant.Id));
            Assert.Equal(547, error.Number);
#pragma warning restore EF1003
        }
        await db.Database.ExecuteSqlInterpolatedAsync($"UPDATE SalesInvoiceOperations SET ResultKsefStatus=NULL,ResultIssueMode=NULL WHERE OperationId={first.OperationId} AND TenantId={tenant.Id}");
        Assert.Equal(2, await db.Set<SalesInvoiceOperation>().CountAsync(x => x.TenantId == tenant.Id));
        db.Entry(first).Property(x => x.ResultCode).CurrentValue = "Rewritten"; await Assert.ThrowsAsync<InvalidOperationException>(() => db.SaveChangesAsync());
    }
    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    public async Task OperationsMigrationPreservesLegacyReservationAndRefusesToGuessItsMissingHash(int state)
    {
        // Seed with the current EF model, then prepare the historical schema for the migration under test.
        await using var database = await SqlServerTestDatabase.CreateEmptyAsync(); await using var db = database.CreateContext(); await db.Database.MigrateAsync();
        var now = DateTimeOffset.UtcNow; var tenant = new xKsef.Domain.Tenants.Tenant { Name = "Legacy reservation", TaxEntity = new() { Name = "Legacy", Nip = Guid.NewGuid().ToString("N")[..10] } }; db.Add(tenant); await db.SaveChangesAsync();
        var series = xKsef.Domain.InvoiceNumberSeries.InvoiceNumberSeries.Create(tenant.Id, new("Legacy", "L", "{prefix}/{number}/{year}", 1, xKsef.Domain.InvoiceNumberSeries.NumberSeriesResetMode.Yearly), "actor", now); db.Add(series); await db.SaveChangesAsync();
        var invoice = SalesInvoice.Create(tenant.Id, new() { NumberSeriesId = series.Id, PlannedIssueDate = new(2026, 11, 30), Lines = [new() { Id = Guid.NewGuid(), Description = "Legacy", Quantity = 1, UnitPrice = 10 }] }, "actor", now, new()); db.Add(invoice); await db.SaveChangesAsync();
        invoice.Approve(invoice.Revision, "actor", now, "{}"); await db.SaveChangesAsync(); var originalVersion = invoice.RowVersion.ToArray();
        var counter = new xKsef.Domain.InvoiceNumberSeries.InvoiceNumberCounter(tenant.Id, series.Id, 2026, 7, "actor", now); var number = counter.TakeNext("actor", now); db.Add(counter);
        var reservation = new xKsef.Domain.InvoiceNumberSeries.InvoiceNumberReservation(tenant.Id, invoice.Id, invoice.CurrentApprovalId!.Value, invoice.Revision, Convert.ToBase64String(originalVersion), series.Id, 1, 2026, number, "L/7/2026", invoice.PlannedIssueDate!.Value, Guid.NewGuid(), "actor", now, "Legacy test");
        db.Add(reservation); invoice.BeginOnline(reservation, "actor", now);
        if (state == 3) { reservation.Block("actor", now, "Uncertain"); invoice.MarkUncertain(reservation.OperationId, "actor", now); }
        if (state is 1 or 2)
        {
            var evidence = new xKsef.Domain.InvoiceNumberSeries.VerifiedInvoiceIssuanceOutcome(tenant.Id, invoice.Id, reservation.OperationId, reservation.Id, reservation.ApprovalId, reservation.FullNumber,
                state == 1 ? xKsef.Domain.InvoiceNumberSeries.InvoiceIssuanceOutcomeKind.Accepted : xKsef.Domain.InvoiceNumberSeries.InvoiceIssuanceOutcomeKind.DefinitelyNotAccepted,
                "LegacyEvidence", state == 1 ? "Legacy-KSeF" : null, now);
            invoice.ConfirmOutcome(evidence, "actor", now); reservation.Resolve(evidence, state == 1, "actor", now);
        }
        await db.SaveChangesAsync(); var reservationVersion = reservation.RowVersion.ToArray(); var invoiceVersion = invoice.RowVersion.ToArray();
        var historyCount = await db.Set<SalesInvoiceBusinessEvent>().CountAsync();
        await db.GetService<IMigrator>().MigrateAsync("20261129194904_AddSalesInvoiceBusinessHistory");
        await db.Database.MigrateAsync(); db.ChangeTracker.Clear();
        Assert.Empty(await db.Set<SalesInvoiceOperation>().ToArrayAsync()); Assert.Equal(8, await db.Set<xKsef.Domain.InvoiceNumberSeries.InvoiceNumberCounter>().Where(x => x.TenantId == tenant.Id).Select(x => x.NextValue).SingleAsync());
        var executor = new SalesInvoiceOperationExecutor(db, new SalesInvoiceRepository(db), TimeProvider.System);
        var error = await Assert.ThrowsAsync<SalesInvoiceOperationConflictException>(() => executor.ExecuteAsync(new(tenant.Id, reservation.OperationId, invoice.Id, "actor", SalesInvoiceOperationKind.OnlineIssuance, originalVersion, new { }), _ => Task.CompletedTask, _ => throw new IOException("Must not run")));
        Assert.Equal("LegacyReservationKeyRequiresReconciliation", error.Code);
        var saved = await db.Set<xKsef.Domain.InvoiceNumberSeries.InvoiceNumberReservation>().SingleAsync(x => x.Id == reservation.Id); Assert.Equal(state != 2, saved.HoldsNumber); Assert.Equal(state, (int)saved.State); Assert.Equal("L/7/2026", saved.FullNumber);
        Assert.Equal(reservationVersion, saved.RowVersion); Assert.Equal(invoiceVersion, await db.SalesInvoices.Where(x => x.Id == invoice.Id).Select(x => x.RowVersion).SingleAsync());
        Assert.Equal(historyCount, await db.Set<SalesInvoiceBusinessEvent>().CountAsync());
    }
    [Fact]
    public async Task OperationsMigrationPreservesPreviousDataAndCanRollbackOnlyAnEmptyRegistry()
    {
        await using var database = await SqlServerTestDatabase.CreateEmptyAsync(); await using var db = database.CreateContext();
        var migrator = db.GetService<IMigrator>(); await migrator.MigrateAsync();
        var tenant = new xKsef.Domain.Tenants.Tenant { Name = "Migration", TaxEntity = new() { Name = "Migration", Nip = Guid.NewGuid().ToString("N")[..10] } }; db.Tenants.Add(tenant); await db.SaveChangesAsync();
        var invoice = SalesInvoice.Create(tenant.Id, new(), "actor", DateTimeOffset.UtcNow, new()); db.Add(invoice); await db.SaveChangesAsync(); var version = invoice.RowVersion.ToArray();
        await migrator.MigrateAsync("20261129194904_AddSalesInvoiceBusinessHistory");
        await db.Database.MigrateAsync(); Assert.False(db.Database.HasPendingModelChanges()); Assert.Empty(await db.Set<SalesInvoiceOperation>().ToArrayAsync());
        Assert.Equal(version, await db.SalesInvoices.Where(x => x.Id == invoice.Id).Select(x => x.RowVersion).SingleAsync());
        await migrator.MigrateAsync("20261129194904_AddSalesInvoiceBusinessHistory");
        var down3c = await Assert.ThrowsAsync<SqlException>(() => migrator.MigrateAsync("20261128162009_AddSalesInvoiceSettlement")); Assert.Equal(51033, down3c.Number);
        Assert.True(await db.Set<SalesInvoiceBusinessEvent>().AnyAsync(x => x.InvoiceId == invoice.Id));
        Assert.Equal("20261129194904_AddSalesInvoiceBusinessHistory", (await db.Database.GetAppliedMigrationsAsync()).Last());
        await db.Database.MigrateAsync();
        var operation = new SalesInvoiceOperation(tenant.Id, Guid.NewGuid(), invoice.Id, SalesInvoiceOperationKind.Create, "actor", "Name", "sales-invoice/v1", new byte[32], DateTimeOffset.UtcNow);
        operation.Record(invoice, null, true, "Created", DateTimeOffset.UtcNow); db.Add(operation); await db.SaveChangesAsync();
        var error = await Assert.ThrowsAsync<SqlException>(() => migrator.MigrateAsync("20261129194904_AddSalesInvoiceBusinessHistory")); Assert.Equal(51034, error.Number);
        Assert.Single(await db.Set<SalesInvoiceOperation>().AsNoTracking().ToArrayAsync());
        db.Remove(operation); await Assert.ThrowsAsync<InvalidOperationException>(() => db.SaveChangesAsync());
    }
}
