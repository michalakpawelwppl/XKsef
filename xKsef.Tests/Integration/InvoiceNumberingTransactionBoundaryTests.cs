using System.Data.Common;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.DependencyInjection;
using xKsef.Application.InvoiceNumbering;
using xKsef.Application.SalesInvoices.Operations;
using xKsef.Application.SalesInvoices.Snapshots;
using xKsef.Application.Tenants;
using xKsef.Domain.Tenants;
using xKsef.Domain.InvoiceNumberSeries;
using xKsef.Domain.SalesInvoices;
using xKsef.Domain.SalesInvoices.History;
using xKsef.Domain.SalesInvoices.Operations;
using xKsef.Infrastructure.Persistence;
using xKsef.Infrastructure.Persistence.Repositories;

namespace xKsef.Tests.Integration;

public sealed partial class BrowserAuthenticationTests
{
    [Fact]
    public Task NumberingC1ReproductionRevokedIssueAfterCounterWait() => C1WaitForRevocation("mark", "issue", false);

    [Fact]
    public Task NumberingC1ReproductionParentCommitAfterPartialSql() => C1PartialSqlFailure("finalize", true, false, false);

    public static IEnumerable<object[]> C1Failures()
    {
        foreach (var operation in new[] { "mark", "release", "finalize" })
        foreach (var ambient in new[] { false, true })
        foreach (var mars in new[] { false, true })
        foreach (var cancel in new[] { false, true })
            if (!(operation == "finalize" && ambient && !mars && !cancel)) yield return [operation, ambient, mars, cancel];
    }

    [Theory]
    [MemberData(nameof(C1Failures))]
    public Task NumberingC1PartialSqlRollsBackTheWholeOperation(string operation, bool ambient, bool mars, bool cancel) => C1PartialSqlFailure(operation, ambient, mars, cancel);

    public static IEnumerable<object[]> C1Revocations()
    {
        foreach (var operation in new[] { "mark", "release", "finalize" })
        foreach (var change in new[] { "read", "issue", "member", "tenant" })
        foreach (var mars in new[] { false, true })
            if (!(operation == "mark" && change == "issue" && !mars)) yield return [operation, change, mars];
    }

    [Theory]
    [MemberData(nameof(C1Revocations))]
    public Task NumberingC1RevocationAfterObservedCounterWaitLeavesNoChanges(string operation, string change, bool mars) => C1WaitForRevocation(operation, change, mars);

    public static IEnumerable<object[]> C1SuccessCases()
    {
        foreach (var operation in new[] { "mark", "release", "finalize" })
        foreach (var ambient in new[] { false, true })
        foreach (var mars in new[] { false, true }) yield return [operation, ambient, mars];
    }

    [Theory]
    [MemberData(nameof(C1SuccessCases))]
    public async Task NumberingC1SuccessfulOperationPersistsOneConsistentOutcome(string operation, bool ambient, bool mars)
    {
        await using var f = await Fixture.CreateAsync(); var (tenant, r, outcomes) = await C1Scenario(f, operation);
        using var scope = f.Scope(); var provider = scope.ServiceProvider;
        var connection = new SqlConnectionStringBuilder(provider.GetRequiredService<AppDbContext>().Database.GetConnectionString()) { MultipleActiveResultSets = mars }.ConnectionString;
        await using var db = new AppDbContext(new DbContextOptionsBuilder<AppDbContext>().UseSqlServer(connection).Options);
        var parent = ambient ? await C1Parent(db, tenant, r) : null;
        try { await C1Call(C1Service(f, provider, db, outcomes), f, tenant, r, operation); if (parent is not null) await parent.CommitAsync(); }
        finally { if (parent is not null) await parent.DisposeAsync(); }
        using var check = f.Scope(); var clean = check.ServiceProvider.GetRequiredService<AppDbContext>();
        var invoice = (await new SalesInvoiceRepository(clean).GetAsync(tenant, r.InvoiceId, false, default))!;
        var reservation = await clean.Set<InvoiceNumberReservation>().AsNoTracking().SingleAsync(x => x.TenantId == tenant && x.OperationId == r.OperationId);
        var registered = await clean.Set<SalesInvoiceOperation>().AsNoTracking().SingleAsync(x => x.TenantId == tenant && x.OperationId == r.OperationId);
        Assert.Equal(operation == "finalize" ? DocumentStatus.Issued : DocumentStatus.Approved, invoice.DocumentStatus);
        Assert.Equal(operation == "mark" ? KsefStatus.Processing : operation == "finalize" ? KsefStatus.Accepted : KsefStatus.Rejected, invoice.KsefStatus);
        Assert.Equal(operation == "mark" ? InvoiceNumberReservationState.Blocked : operation == "finalize" ? InvoiceNumberReservationState.Finalized : InvoiceNumberReservationState.Released, reservation.State);
        Assert.Equal(operation != "release", reservation.HoldsNumber);
        Assert.Equal(operation == "mark" ? SalesInvoiceOperationStatus.InProgress : SalesInvoiceOperationStatus.Succeeded, registered.Status);
        Assert.Equal(operation == "mark" ? "Reserved" : operation == "finalize" ? "Accepted" : "DefinitelyNotAccepted", registered.ResultCode);
        if (operation != "mark") Assert.Equal(invoice.RowVersion, registered.ResultVersion);
        Assert.Equal(2, (await clean.Set<InvoiceNumberCounter>().SingleAsync(x => x.TenantId == tenant)).NextValue);
        Assert.Equal(operation == "finalize" ? 1 : 0, await clean.Set<SalesInvoiceBusinessEvent>().CountAsync(x => x.TenantId == tenant && x.Kind == SalesInvoiceEventKind.Issued));
    }

    [Theory]
    [InlineData(System.Data.IsolationLevel.RepeatableRead)]
    [InlineData(System.Data.IsolationLevel.Serializable)]
    [InlineData(System.Data.IsolationLevel.ReadUncommitted)]
    public async Task NumberingC1UnsupportedParentIsolationIsRejectedWithoutMutation(System.Data.IsolationLevel isolation)
    {
        await using var f = await Fixture.CreateAsync(); var (tenant, r, outcomes) = await C1Scenario(f, "mark"); var before = await C1Image(f, tenant);
        using var scope = f.Scope(); var provider = scope.ServiceProvider; var db = provider.GetRequiredService<AppDbContext>();
        await using (var parent = await db.Database.BeginTransactionAsync(isolation))
        {
            await Assert.ThrowsAsync<NotSupportedException>(() => C1Call(C1Service(f, provider, db, outcomes), f, tenant, r, "mark"));
            await parent.CommitAsync();
        }
        Assert.Equal(before, await C1Image(f, tenant));
    }

    [Theory]
    [InlineData(false, false)]
    [InlineData(false, true)]
    [InlineData(true, false)]
    [InlineData(true, true)]
    public async Task NumberingC1FailureBeforeFirstWriteLeavesTheParentUsable(bool ambient, bool mars)
    {
        await using var f = await Fixture.CreateAsync(); var (tenant, r, _) = await C1Scenario(f, "finalize"); var before = await C1Image(f, tenant);
        using var scope = f.Scope(); var provider = scope.ServiceProvider;
        var connection = new SqlConnectionStringBuilder(provider.GetRequiredService<AppDbContext>().Database.GetConnectionString()) { MultipleActiveResultSets = mars }.ConnectionString;
        await using var db = new AppDbContext(new DbContextOptionsBuilder<AppDbContext>().UseSqlServer(connection).Options);
        var parent = ambient ? await C1Parent(db, tenant, r) : null;
        try
        {
            await Assert.ThrowsAsync<IOException>(() => C1Call(C1Service(f, provider, db, new C1UnavailableOutcome()), f, tenant, r, "finalize"));
            await db.SaveChangesAsync(); if (parent is not null) await parent.CommitAsync();
        }
        finally { if (parent is not null) await parent.DisposeAsync(); }
        Assert.Equal(before, await C1Image(f, tenant));
    }

    private sealed class C1UnavailableOutcome : IInvoiceIssuanceOutcomeSource
    {
        public Task<VerifiedInvoiceIssuanceOutcome?> GetVerifiedOutcomeAsync(Guid tenantId, Guid operationId, CancellationToken cancellationToken)
            => throw new IOException("controlled failure before numbering mutation");
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task NumberingC1DoomedParentCannotCommitAfterPartialSql(bool mars)
    {
        await using var f = await Fixture.CreateAsync(); var (tenant, r, outcomes) = await C1Scenario(f, "finalize"); var before = await C1Image(f, tenant);
        using var scope = f.Scope(); var provider = scope.ServiceProvider; AppDbContext? current = null; var observed = 0;
        var afterSql = new AfterInvoiceSql(async () =>
        {
            await using var command = current!.Database.GetDbConnection().CreateCommand(); command.Transaction = current.Database.CurrentTransaction!.GetDbTransaction();
            command.CommandText = "SET XACT_ABORT ON; BEGIN TRY INSERT INTO TaxEntities (Id,Nip,Name) VALUES (NEWID(),NULL,N'C1 controlled doomed test'); END TRY BEGIN CATCH SELECT XACT_STATE(); END CATCH;";
            await using (var reader = await command.ExecuteReaderAsync()) if (await reader.ReadAsync()) observed = Convert.ToInt32(reader.GetValue(0));
            throw new IOException("controlled doomed numbering transaction");
        });
        var connection = new SqlConnectionStringBuilder(provider.GetRequiredService<AppDbContext>().Database.GetConnectionString()) { MultipleActiveResultSets = mars }.ConnectionString;
        await using var db = new AppDbContext(new DbContextOptionsBuilder<AppDbContext>().UseSqlServer(connection).AddInterceptors(afterSql).Options); current = db;
        await using var parent = await C1Parent(db, tenant, r); var native = parent.GetDbTransaction(); afterSql.Armed = true;
        await Assert.ThrowsAsync<InvalidOperationException>(() => C1Call(C1Service(f, provider, db, outcomes), f, tenant, r, "finalize"));
        Assert.Equal(-1, observed); await Assert.ThrowsAnyAsync<Exception>(() => parent.CommitAsync()); await Assert.ThrowsAnyAsync<Exception>(() => native.CommitAsync());
        Assert.Equal(before, await C1Image(f, tenant));
    }

    public static IEnumerable<object[]> C1LateRevocations()
    {
        foreach (var values in C1SuccessCases())
        foreach (var change in new[] { "read", "issue" }) yield return [values[0], values[1], values[2], change];
    }

    [Theory]
    [MemberData(nameof(C1LateRevocations))]
    public async Task NumberingC1RevocationAfterSqlWaitsForTheActualCommit(string operation, bool ambient, bool mars, string change)
    {
        await using var f = await Fixture.CreateAsync(); var (tenant, r, outcomes) = await C1Scenario(f, operation); var before = await C1Image(f, tenant);
        using var scope = f.Scope(); var provider = scope.ServiceProvider;
        Task revocation = Task.CompletedTask;
        var afterSql = new AfterInvoiceSql(async () =>
        {
            var entered = new TaskCompletionSource<int>(TaskCreationOptions.RunContinuationsAsynchronously);
            revocation = C1Revoke(f, tenant, change, entered);
            Assert.True(await C1AuthorizationWait(provider.GetRequiredService<AppDbContext>().Database.GetConnectionString()!, await entered.Task, tenant));
            Assert.False(revocation.IsCompleted);
        });
        var connection = new SqlConnectionStringBuilder(provider.GetRequiredService<AppDbContext>().Database.GetConnectionString()) { MultipleActiveResultSets = mars }.ConnectionString;
        await using var db = new AppDbContext(new DbContextOptionsBuilder<AppDbContext>().UseSqlServer(connection).AddInterceptors(afterSql).Options);
        var parent = ambient ? await C1Parent(db, tenant, r) : null; var marker = ParentMarker();
        try
        {
            if (parent is not null) { db.Add(marker); await db.SaveChangesAsync(); }
            afterSql.Armed = true;
            await C1Call(C1Service(f, provider, db, outcomes), f, tenant, r, operation);
            if (parent is not null) Assert.False(revocation.IsCompleted);
            Assert.Equal(1, afterSql.Calls); await db.SaveChangesAsync(); if (parent is not null) await parent.CommitAsync();
        }
        finally { if (parent is not null) await parent.DisposeAsync(); }
        await revocation;
        Assert.NotEqual(before, await C1Image(f, tenant));
        await Assert.ThrowsAsync<TenantPermissionDeniedException>(() => C1Call(C1Service(f, provider, db, outcomes), f, tenant, r, operation));
        if (ambient)
        {
            using var check = f.Scope(); var clean = check.ServiceProvider.GetRequiredService<AppDbContext>();
            Assert.True(await clean.TaxEntities.AnyAsync(x => x.Id == marker.Id)); clean.Remove(await clean.TaxEntities.SingleAsync(x => x.Id == marker.Id)); await clean.SaveChangesAsync();
        }
    }

    [Theory]
    [InlineData(false, false)]
    [InlineData(false, true)]
    [InlineData(true, false)]
    [InlineData(true, true)]
    public async Task NumberingC1FailedRollbackPreventsBothParentAndNativeCommit(bool mars, bool failFullRollback)
    {
        await using var f = await Fixture.CreateAsync(); var (tenant, r, outcomes) = await C1Scenario(f, "finalize"); var before = await C1Image(f, tenant);
        using var scope = f.Scope(); var provider = scope.ServiceProvider;
        var afterSql = new AfterInvoiceSql(() => throw new IOException("controlled numbering failure")); var rollback = new RejectCheckpointRollback(failFullRollback);
        var connection = new SqlConnectionStringBuilder(provider.GetRequiredService<AppDbContext>().Database.GetConnectionString()) { MultipleActiveResultSets = mars }.ConnectionString;
        await using var db = new AppDbContext(new DbContextOptionsBuilder<AppDbContext>().UseSqlServer(connection).AddInterceptors(afterSql, rollback).Options);
        await using var parent = await C1Parent(db, tenant, r); var native = parent.GetDbTransaction(); var marker = ParentMarker(); db.Add(marker); await db.SaveChangesAsync(); afterSql.Armed = true;
        await Assert.ThrowsAsync<InvalidOperationException>(() => C1Call(C1Service(f, provider, db, outcomes), f, tenant, r, "finalize"));
        Assert.True(rollback.CheckpointAttempts > 0);
        await Assert.ThrowsAnyAsync<Exception>(() => parent.CommitAsync()); await Assert.ThrowsAnyAsync<Exception>(() => native.CommitAsync());
        Assert.Equal(before, await C1Image(f, tenant));
        using var check = f.Scope(); Assert.False(await check.ServiceProvider.GetRequiredService<AppDbContext>().TaxEntities.AnyAsync(x => x.Id == marker.Id));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task NumberingC1CheckpointCreationFailureAbortsTheParentBeforeMutation(bool mars)
    {
        await using var f = await Fixture.CreateAsync(); var (tenant, r, outcomes) = await C1Scenario(f, "mark"); var before = await C1Image(f, tenant);
        using var scope = f.Scope(); var provider = scope.ServiceProvider;
        var connection = new SqlConnectionStringBuilder(provider.GetRequiredService<AppDbContext>().Database.GetConnectionString()) { MultipleActiveResultSets = mars }.ConnectionString;
        var checkpoint = new C1RejectCheckpoint();
        await using var db = new AppDbContext(new DbContextOptionsBuilder<AppDbContext>().UseSqlServer(connection).AddInterceptors(checkpoint).Options);
        await using var parent = await C1Parent(db, tenant, r); var native = parent.GetDbTransaction();
        var marker = ParentMarker(); db.Add(marker); await db.SaveChangesAsync(); checkpoint.Armed = true;
        await Assert.ThrowsAsync<InvalidOperationException>(() => C1Call(C1Service(f, provider, db, outcomes), f, tenant, r, "mark"));
        Assert.Equal(1, checkpoint.Calls); await Assert.ThrowsAnyAsync<Exception>(() => parent.CommitAsync()); await Assert.ThrowsAnyAsync<Exception>(() => native.CommitAsync());
        Assert.Equal(before, await C1Image(f, tenant));
        using var check = f.Scope(); Assert.False(await check.ServiceProvider.GetRequiredService<AppDbContext>().TaxEntities.AnyAsync(x => x.Id == marker.Id));
    }

    private sealed class C1RejectCheckpoint : DbTransactionInterceptor
    {
        public bool Armed { get; set; }
        public int Calls { get; private set; }
        public override ValueTask<InterceptionResult> CreatingSavepointAsync(DbTransaction transaction, TransactionEventData eventData, InterceptionResult result, CancellationToken cancellationToken = default)
        {
            if (Armed) { Calls++; throw new IOException("controlled checkpoint creation failure"); }
            return ValueTask.FromResult(result);
        }
    }

    private static async Task<(Guid Tenant, InvoiceNumberReservationResult Reservation, TestNumberOutcomes Outcomes)> C1Scenario(Fixture f, string operation)
    {
        var (tenant, browser, series) = await NumberingScenarioAsync(f);
        var invoice = await NumberingInvoiceAsync(browser, tenant, series.Id);
        var reservation = await ReserveNumberAsync(f, tenant, NumberCommand(invoice));
        var outcomes = new TestNumberOutcomes(); outcomes.Set(tenant, reservation, operation == "finalize", f.Clock.GetUtcNow());
        return (tenant, reservation, outcomes);
    }

    private static ITenantPermissionService C1Permissions(AppDbContext db)
        => new xKsef.Infrastructure.Tenants.TenantPermissionService(new xKsef.Infrastructure.Tenants.TenantAccessService(db), new xKsef.Infrastructure.Tenants.TenantPermissionOverrideReader(db), db);

    private static Task<IDbContextTransaction> C1Parent(AppDbContext db, Guid tenant, InvoiceNumberReservationResult r)
        => TenantAuthorizationTransactions.BeginBusinessAsync(db, tenant, [r.InvoiceId], counters: [new(r.SeriesId, r.Period)]);

    private static InvoiceNumberingService C1Service(Fixture f, IServiceProvider provider, AppDbContext db, IInvoiceIssuanceOutcomeSource outcomes, TaskCompletionSource? counterEntered = null)
        => new(counterEntered is null ? new InvoiceNumberingRepository(db, new SalesInvoiceRepository(db), f.Clock) : new ObservedCounterRepository(new InvoiceNumberingRepository(db, new SalesInvoiceRepository(db), f.Clock), counterEntered), C1Permissions(db), outcomes, f.Clock,
            provider.GetRequiredService<ISalesInvoiceApprovalSnapshotReader>(), new SalesInvoiceOperationExecutor(db, new SalesInvoiceRepository(db), f.Clock));

    private static Task<InvoiceNumberReservationResult> C1Call(InvoiceNumberingService service, Fixture f, Guid tenant, InvoiceNumberReservationResult r, string operation, CancellationToken ct = default)
        => operation switch
        {
            "mark" => service.MarkUncertainAsync(tenant, r.InvoiceId, r.OperationId, f.UserId, "synthetic uncertainty", ct),
            "release" => service.ReleaseAsync(tenant, r.InvoiceId, r.OperationId, f.UserId, ct),
            _ => service.FinalizeAsync(tenant, r.InvoiceId, r.OperationId, f.UserId, ct)
        };

    private static async Task<string[]> C1Image(Fixture f, Guid tenant)
    {
        using var scope = f.Scope(); var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        await SqlServerTestDatabase.VerifyAsync(db.Database.GetConnectionString()!);
        await db.Database.OpenConnectionAsync(); var result = new List<string>();
        foreach (var table in new[] { "SalesInvoices", "InvoiceNumberCounters", "InvoiceNumberReservations", "SalesInvoiceBusinessEvents", "SalesInvoiceHistorySnapshots", "SalesInvoiceOperations" })
        {
            await using var command = db.Database.GetDbConnection().CreateCommand();
            var order = table == "InvoiceNumberCounters" ? "SeriesId,Period" : table == "SalesInvoiceOperations" ? "OperationId" : "Id";
            command.CommandText = $"SELECT (SELECT * FROM [{table}] WHERE TenantId=@tenant ORDER BY {order} FOR JSON PATH, INCLUDE_NULL_VALUES)";
            command.Parameters.Add(new SqlParameter("@tenant", tenant));
            result.Add((string)(await command.ExecuteScalarAsync())!);
        }
        return result.ToArray();
    }

    private static async Task C1Revoke(Fixture f, Guid tenant, string change, TaskCompletionSource<int>? session = null)
    {
        using var scope = f.Scope(); var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        await db.Database.OpenConnectionAsync(); session?.TrySetResult(((SqlConnection)db.Database.GetDbConnection()).ServerProcessId);
        await using var transaction = await TenantAuthorizationTransactions.BeginAuthorizationChangeAsync(db, tenant);
        if (change == "member") await TestAuthorizationWrites.DeleteAsync(db, db.UserTenants.Where(x => x.TenantId == tenant && x.UserId == f.UserId));
        else if (change == "tenant") await TestAuthorizationWrites.UpdateAsync(db, db.Tenants.Where(x => x.Id == tenant), x => x.IsActive = false);
        else
        {
            db.Add(new TenantPermissionOverride { TenantId = tenant, UserId = f.UserId, Permission = change == "read" ? TenantPermissions.SalesInvoicesRead : TenantPermissions.SalesInvoicesIssue,
                Value = TenantPermissionOverrideValue.Deny, UpdatedBy = f.UserId, UpdatedAt = f.Clock.GetUtcNow() });
            await db.SaveChangesAsync();
        }
        await transaction.CommitAsync();
    }

    private static async Task C1WaitForRevocation(string operation, string change, bool mars)
    {
        await using var f = await Fixture.CreateAsync(); var (tenant, r, outcomes) = await C1Scenario(f, operation);
        var before = await C1Image(f, tenant); using var scope = f.Scope(); var provider = scope.ServiceProvider;
        var connection = new SqlConnectionStringBuilder(provider.GetRequiredService<AppDbContext>().Database.GetConnectionString()) { MultipleActiveResultSets = mars }.ConnectionString;
        await using var holder = new AppDbContext(new DbContextOptionsBuilder<AppDbContext>().UseSqlServer(connection).Options);
        await using var hold = await holder.Database.BeginTransactionAsync();
        await holder.Database.ExecuteSqlInterpolatedAsync($"DECLARE @r int; EXEC @r=sys.sp_getapplock @Resource={ $"xKsef:counter:{tenant:N}:{r.SeriesId:N}:{r.Period}" }, @LockMode='Exclusive', @LockOwner='Transaction', @LockTimeout=1000; IF @r<0 THROW 51000,'Test lock failed',1;");
        await using var worker = new AppDbContext(new DbContextOptionsBuilder<AppDbContext>().UseSqlServer(connection).Options);
        var counterEntered = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var pending = C1Call(C1Service(f, provider, worker, outcomes, counterEntered), f, tenant, r, operation);
        var observed = false; Task revocation = Task.CompletedTask;
        try
        {
            await counterEntered.Task.WaitAsync(TimeSpan.FromSeconds(15));
            var session = ((SqlConnection)worker.Database.GetDbConnection()).ServerProcessId;
            observed = await C1CounterWait(connection, session, tenant);
            if (observed)
            {
                var entered = new TaskCompletionSource<int>(TaskCreationOptions.RunContinuationsAsynchronously);
                revocation = C1Revoke(f, tenant, change, entered);
                Assert.True(await C1AuthorizationWait(connection, await entered.Task, tenant));
                Assert.False(revocation.IsCompleted);
            }
        }
        finally { await hold.RollbackAsync(); }
        if (!observed) await pending; // Surface an early worker exception instead of abandoning an unobserved task.
        Assert.True(observed, "Numbering never reached the actual counter APPLICATION lock wait.");
        await pending; await revocation;
        Assert.NotEqual(before, await C1Image(f, tenant));
        await Assert.ThrowsAsync<TenantPermissionDeniedException>(() => C1Call(C1Service(f, provider, worker, outcomes), f, tenant, r, operation));
    }

    private static async Task<bool> C1CounterWait(string connectionString, int session, Guid tenant)
        => await C1ApplicationWait(connectionString, session, $"xKsef:counter:{tenant:N}");

    private static async Task<bool> C1AuthorizationWait(string connectionString, int session, Guid tenant)
        => await C1ApplicationWait(connectionString, session, TenantAuthorizationTransactions.Resource(tenant));

    private static async Task<bool> C1ApplicationWait(string connectionString, int session, string resource)
    {
        await SqlServerTestDatabase.VerifyAsync(connectionString);
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(10));
        await using var connection = new SqlConnection(connectionString); await connection.OpenAsync(timeout.Token);
        await using var command = connection.CreateCommand();
        // Inspect the lock's database, not the current database of a system procedure's request.
        command.CommandText = "SELECT COUNT(*) FROM sys.dm_tran_locks WHERE resource_database_id=DB_ID() AND request_session_id=@session AND resource_type='APPLICATION' AND request_status IN ('WAIT','CONVERT') AND request_mode='X' AND CHARINDEX(@prefix,resource_description)>0";
        command.Parameters.AddWithValue("@session", session); command.Parameters.AddWithValue("@prefix", resource[..32]);
        try
        {
            while (true)
            {
                if (Convert.ToInt32(await command.ExecuteScalarAsync(timeout.Token)) > 0) return true;
                await Task.Delay(20, timeout.Token);
            }
        }
        catch (OperationCanceledException) when (timeout.IsCancellationRequested) { return false; }
        catch (SqlException) when (timeout.IsCancellationRequested) { return false; }
    }

    private static async Task C1PartialSqlFailure(string operation, bool ambient, bool mars, bool cancel)
    {
        await using var f = await Fixture.CreateAsync(); var (tenant, r, outcomes) = await C1Scenario(f, operation);
        var before = await C1Image(f, tenant); using var scope = f.Scope(); var provider = scope.ServiceProvider; using var cancellation = new CancellationTokenSource();
        var failure = new AfterInvoiceSql(() => { if (cancel) { cancellation.Cancel(); throw new OperationCanceledException(cancellation.Token); } throw new IOException("C1 controlled post-SQL failure before registry completion"); });
        var connection = new SqlConnectionStringBuilder(provider.GetRequiredService<AppDbContext>().Database.GetConnectionString()) { MultipleActiveResultSets = mars }.ConnectionString;
        await using var db = new AppDbContext(new DbContextOptionsBuilder<AppDbContext>().UseSqlServer(connection).AddInterceptors(failure).Options);
        var parent = ambient ? await C1Parent(db, tenant, r) : null; var marker = ParentMarker();
        try
        {
            if (parent is not null) { db.Add(marker); await db.SaveChangesAsync(); }
            failure.Armed = true;
            var service = C1Service(f, provider, db, outcomes);
            if (cancel) await Assert.ThrowsAnyAsync<OperationCanceledException>(() => C1Call(service, f, tenant, r, operation, cancellation.Token));
            else await Assert.ThrowsAsync<IOException>(() => C1Call(service, f, tenant, r, operation));
            Assert.Equal(1, failure.Calls);
            if (parent is not null) Assert.Same(marker, db.TaxEntities.Local.Single(x => x.Id == marker.Id));
            await db.SaveChangesAsync(); // A cleared/recovered tracker must not resubmit rolled back changes.
            if (parent is not null) await parent.CommitAsync();
        }
        finally { if (parent is not null) await parent.DisposeAsync(); }
        Assert.Equal(before, await C1Image(f, tenant));
        if (ambient)
        {
            using var check = f.Scope(); var clean = check.ServiceProvider.GetRequiredService<AppDbContext>();
            Assert.True(await clean.TaxEntities.AnyAsync(x => x.Id == marker.Id)); clean.Remove(await clean.TaxEntities.SingleAsync(x => x.Id == marker.Id)); await clean.SaveChangesAsync();
        }
    }
}
