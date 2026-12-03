using System.Data;
using System.Data.Common;
using System.Diagnostics;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.EntityFrameworkCore.Storage;
using xKsef.Application.Tenants;
using xKsef.Domain.SalesInvoices;
using xKsef.Domain.Tenants;
using xKsef.Infrastructure.Identity;
using xKsef.Infrastructure.Persistence;
using xKsef.Infrastructure.Persistence.Repositories;
using xKsef.Infrastructure.Tenants;

namespace xKsef.Tests.Integration;

public sealed partial class TenantAuthorizationTransactionTests(Xunit.Abstractions.ITestOutputHelper output)
{
    public static IEnumerable<object[]> Configurations()
    {
        foreach (var mars in new[] { false, true })
        foreach (var rcsi in new[] { false, true }) yield return [mars, rcsi];
    }

    private sealed class Database : IAsyncDisposable
    {
        private readonly SqlServerTestDatabase owned;
        public string ConnectionString { get; }
        public Guid Tenant { get; private set; }
        public string User { get; } = Guid.NewGuid().ToString("N");
        private Database(SqlServerTestDatabase database, bool mars) { owned = database; ConnectionString = new SqlConnectionStringBuilder(database.InstanceConnectionString) { MultipleActiveResultSets = mars }.ConnectionString; }
        public AppDbContext Context(params IInterceptor[] interceptors) => new(new DbContextOptionsBuilder<AppDbContext>().UseSqlServer(ConnectionString).AddInterceptors(interceptors).Options);
        public static async Task<Database> Create(bool mars, bool rcsi)
        {
            var owned = await SqlServerTestDatabase.CreateEmptyAsync(); var result = new Database(owned, mars);
            try
            {
                await using (var migrate = owned.CreateContext()) await migrate.Database.MigrateAsync();
                using (var pooled = new SqlConnection(owned.InstanceConnectionString)) SqlConnection.ClearPool(pooled);
                // Only this fixture's generated, ownership-verified database is altered. No shared test or application database.
                await using (var master = new SqlConnection(new SqlConnectionStringBuilder(result.ConnectionString) { InitialCatalog = "master" }.ConnectionString))
                {
                    await master.OpenAsync();
                    await using var command = master.CreateCommand(); command.CommandText = $"ALTER DATABASE [{owned.Name}] SET READ_COMMITTED_SNAPSHOT {(rcsi ? "ON" : "OFF")} WITH ROLLBACK IMMEDIATE"; await command.ExecuteNonQueryAsync();
                }
                await using var seed = result.Context();
                await seed.Database.OpenConnectionAsync();
                Assert.Equal(mars, new SqlConnectionStringBuilder(seed.Database.GetDbConnection().ConnectionString).MultipleActiveResultSets);
                Assert.Equal(rcsi, await seed.Database.SqlQuery<bool>($"SELECT is_read_committed_snapshot_on AS Value FROM sys.databases WHERE database_id=DB_ID()").SingleAsync());
                var tenant = new Tenant { Name = "C1", TaxEntity = new() { Name = "C1", Nip = Guid.NewGuid().ToString("N")[..10] } }; result.Tenant = tenant.Id;
                seed.Users.Add(new ApplicationUser { Id = result.User, UserName = result.User, NormalizedUserName = result.User.ToUpperInvariant() });
                seed.Tenants.Add(tenant); seed.UserTenants.Add(new() { UserId = result.User, TenantId = tenant.Id, Role = "Admin" }); await seed.SaveChangesAsync();
                return result;
            }
            catch { await owned.DisposeAsync(); throw; }
        }
        public ValueTask DisposeAsync() => new(owned.DisposeAsync());
    }

    private static TenantPermissionService Permissions(AppDbContext db) => new(new TenantAccessService(db), new TenantPermissionOverrideReader(db), db);
    private static async Task Authorize(AppDbContext db, Database f, CancellationToken ct)
    {
        if (!await Permissions(db).HasPermissionAsync(f.User, f.Tenant, TenantPermissions.SalesInvoicesEditDraft, ct)) throw new TenantPermissionDeniedException(TenantPermissions.SalesInvoicesEditDraft);
    }
    private static SalesInvoice Invoice(Database f, Guid? id = null) => SalesInvoice.Create(f.Tenant, new(), f.User, DateTimeOffset.UtcNow, new(), invoiceId: id);
    private static TenantPermissionOverride Deny(Database f) => new() { TenantId = f.Tenant, UserId = f.User, Permission = TenantPermissions.SalesInvoicesEditDraft, Value = TenantPermissionOverrideValue.Deny, UpdatedBy = f.User, UpdatedAt = DateTimeOffset.UtcNow };

    private sealed class CommitBarrier : DbTransactionInterceptor
    {
        public TaskCompletionSource Entered { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);
        public TaskCompletionSource Release { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);
        public override async ValueTask<InterceptionResult> TransactionCommittingAsync(DbTransaction transaction, TransactionEventData eventData, InterceptionResult result, CancellationToken cancellationToken = default)
        { Entered.TrySetResult(); await Release.Task.WaitAsync(cancellationToken); return result; }
    }

    private static async Task WaitForGate(Database f, int session)
    {
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(8));
        await using var connection = new SqlConnection(f.ConnectionString); await connection.OpenAsync(timeout.Token);
        await using var command = connection.CreateCommand();
        command.CommandText = "SELECT COUNT(*) FROM sys.dm_tran_locks WHERE resource_database_id=DB_ID() AND request_session_id=@session AND resource_type='APPLICATION' AND request_status IN ('WAIT','CONVERT') AND CHARINDEX(@prefix,resource_description)>0";
        command.Parameters.AddWithValue("@session", session); command.Parameters.AddWithValue("@prefix", TenantAuthorizationTransactions.Resource(f.Tenant)[..32]);
        while (Convert.ToInt32(await command.ExecuteScalarAsync(timeout.Token)) == 0) await Task.Delay(20, timeout.Token);
    }

    [Theory]
    [MemberData(nameof(Configurations))]
    public async Task RevocationCannotCommitAfterLastAuthorizationUntilBusinessCommit(bool mars, bool rcsi)
    {
        await using var f = await Database.Create(mars, rcsi); var barrier = new CommitBarrier();
        await using var business = f.Context(barrier); await using var admin = f.Context();
        var invoice = Invoice(f);
        var write = new SalesInvoiceRepository(business).AddAsync(invoice, default, ct => Authorize(business, f, ct));
        Task revoke = Task.CompletedTask;
        try
        {
            await barrier.Entered.Task.WaitAsync(TimeSpan.FromSeconds(8));
            await admin.Database.OpenConnectionAsync();
            async Task Revoke()
            {
                await using var tx = await TenantAuthorizationTransactions.BeginAuthorizationChangeAsync(admin, f.Tenant);
                admin.Add(Deny(f)); await admin.SaveChangesAsync(); await tx.CommitAsync();
            }
            revoke = Revoke(); await WaitForGate(f, ((SqlConnection)admin.Database.GetDbConnection()).ServerProcessId);
            Assert.False(revoke.IsCompleted); Assert.False(write.IsCompleted);
        }
        finally { barrier.Release.TrySetResult(); }
        await write; await revoke;
        await using var check = f.Context(); Assert.True(await check.SalesInvoices.AnyAsync(x => x.Id == invoice.Id));
        await Assert.ThrowsAsync<TenantPermissionDeniedException>(() => new SalesInvoiceRepository(check).AddAsync(Invoice(f), default, ct => Authorize(check, f, ct)));
    }

    public static IEnumerable<object[]> AdministrativeConfigurations()
    {
        foreach (var config in Configurations()) foreach (var commit in new[] { false, true }) yield return [config[0], config[1], commit];
    }

    [Theory]
    [MemberData(nameof(AdministrativeConfigurations))]
    public async Task AdministrativeWinnerPublishesOnlyCommittedRights(bool mars, bool rcsi, bool commit)
    {
        await using var f = await Database.Create(mars, rcsi); await using var admin = f.Context(); await using var business = f.Context();
        await using var tx = await TenantAuthorizationTransactions.BeginAuthorizationChangeAsync(admin, f.Tenant);
        admin.Add(Deny(f)); await admin.SaveChangesAsync();
        await business.Database.OpenConnectionAsync(); var invoice = Invoice(f);
        var write = new SalesInvoiceRepository(business).AddAsync(invoice, default, ct => Authorize(business, f, ct));
        await WaitForGate(f, ((SqlConnection)business.Database.GetDbConnection()).ServerProcessId); Assert.False(write.IsCompleted);
        if (commit) await tx.CommitAsync(); else await tx.RollbackAsync();
        if (commit) await Assert.ThrowsAsync<TenantPermissionDeniedException>(() => write); else await write;
        await using var check = f.Context(); Assert.Equal(!commit, await check.SalesInvoices.AnyAsync(x => x.Id == invoice.Id));
    }

    [Theory]
    [MemberData(nameof(Configurations))]
    public async Task DeclaredParentKeepsProtectionAndSupportsRepeatedOperationsAndSavepoints(bool mars, bool rcsi)
    {
        await using var f = await Database.Create(mars, rcsi); await using var db = f.Context(); await using var admin = f.Context();
        var one = Invoice(f); var two = Invoice(f);
        await using var parent = await TenantAuthorizationTransactions.BeginBusinessAsync(db, f.Tenant, [two.Id, one.Id]);
        var repository = new SalesInvoiceRepository(db);
        await repository.AddAsync(one, default, ct => Authorize(db, f, ct));
        await parent.CreateSavepointAsync("afterFirst");
        await repository.AddAsync(two, default, ct => Authorize(db, f, ct));
        await parent.RollbackToSavepointAsync("afterFirst"); db.ChangeTracker.Clear();
        two = Invoice(f, two.Id);
        await repository.AddAsync(two, default, ct => Authorize(db, f, ct));
        await admin.Database.OpenConnectionAsync();
        var revocation = TenantAuthorizationTransactions.BeginAuthorizationChangeAsync(admin, f.Tenant);
        await WaitForGate(f, ((SqlConnection)admin.Database.GetDbConnection()).ServerProcessId); Assert.False(revocation.IsCompleted);
        await parent.CommitAsync(); await using var adminTx = await revocation;
        await using var check = f.Context(); Assert.Equal(2, await check.SalesInvoices.CountAsync(x => x.TenantId == f.Tenant));
    }

    [Fact]
    public async Task TransactionContractRejectsUndeclaredResourcesMixingAndUncontrolledParents()
    {
        await using var f = await Database.Create(false, false); await using var db = f.Context();
        await using (var uncontrolled = await db.Database.BeginTransactionAsync())
            await Assert.ThrowsAsync<InvalidOperationException>(() => new SalesInvoiceRepository(db).AddAsync(Invoice(f), default));
        await using (var business = await TenantAuthorizationTransactions.BeginBusinessAsync(db, f.Tenant, []))
        {
            await Assert.ThrowsAsync<InvalidOperationException>(() => new SalesInvoiceRepository(db).AddAsync(Invoice(f), default));
            db.Add(Deny(f)); await Assert.ThrowsAsync<InvalidOperationException>(() => db.SaveChangesAsync()); db.ChangeTracker.Clear();
            await Assert.ThrowsAsync<InvalidOperationException>(() => SqlTransactionLocks.AcquireAsync(db, TenantAuthorizationTransactions.Resource(f.Tenant), 100, default));
        }
        await using (var admin = await TenantAuthorizationTransactions.BeginAuthorizationChangeAsync(db, f.Tenant))
            await Assert.ThrowsAsync<InvalidOperationException>(() => new SalesInvoiceRepository(db).AddAsync(Invoice(f), default));
        Assert.False(await db.SalesInvoices.AnyAsync());
    }

    [Fact]
    public async Task ApplicationDmlCannotBypassAuthorizationWriteProtection()
    {
        await using var f = await Database.Create(false, false); await using var db = f.Context();
        await Assert.ThrowsAsync<InvalidOperationException>(() => db.UserTenants.Where(x => x.TenantId == f.Tenant).ExecuteUpdateAsync(x => x.SetProperty(y => y.Role, "User")));
        await Assert.ThrowsAsync<InvalidOperationException>(() => db.Tenants.Where(x => x.Id == f.Tenant).ExecuteDeleteAsync());
        await Assert.ThrowsAsync<InvalidOperationException>(() => db.Database.ExecuteSqlInterpolatedAsync($"UPDATE [Tenants] SET [IsActive]=0 WHERE [Id]={f.Tenant}"));
        await Assert.ThrowsAsync<NotSupportedException>(() => db.Users.Where(x => x.Id == f.User).ExecuteDeleteAsync());
        Assert.True(await Permissions(db).HasPermissionAsync(f.User, f.Tenant, TenantPermissions.SalesInvoicesIssue));
    }

    [Fact]
    public async Task SharedAuthorizationGatesAreCompatibleAndTenantResourcesAreIndependent()
    {
        await using var f = await Database.Create(false, false); await using var one = f.Context(); await using var two = f.Context(); await using var other = f.Context();
        await using var first = await TenantAuthorizationTransactions.BeginBusinessAsync(one, f.Tenant, []);
        await using var second = await TenantAuthorizationTransactions.BeginBusinessAsync(two, f.Tenant, []);
        await using var independent = await TenantAuthorizationTransactions.BeginBusinessAsync(other, Guid.NewGuid(), []);
        await TenantAuthorizationTransactions.EnsureAsync(one, f.Tenant, false, default);
        await TenantAuthorizationTransactions.EnsureAsync(two, f.Tenant, false, default);
    }

    private sealed class PausedRoles(TenantAccessService access) : ITenantAccessService
    {
        public TaskCompletionSource Read { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);
        public TaskCompletionSource Release { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);
        public Task<bool> HasAccessAsync(string userId, Guid tenantId, CancellationToken cancellationToken = default) => access.HasAccessAsync(userId, tenantId, cancellationToken);
        public async Task<IReadOnlyList<string>> GetRolesAsync(string userId, Guid tenantId, CancellationToken cancellationToken = default)
        {
            var roles = await access.GetRolesAsync(userId, tenantId, cancellationToken); Read.TrySetResult();
            await Release.Task.WaitAsync(cancellationToken); return roles;
        }
    }

    [Theory]
    [MemberData(nameof(Configurations))]
    public async Task OrdinaryAuthorizationCannotCombineOldAdminWithNewReadOverride(bool mars, bool rcsi)
    {
        await using var f = await Database.Create(mars, rcsi); await using var reader = f.Context(); await using var writer = f.Context();
        var deny = Deny(f); deny.Permission = TenantPermissions.SalesInvoicesRead; reader.Add(deny); await reader.SaveChangesAsync(); reader.ChangeTracker.Clear();
        var roles = new PausedRoles(new TenantAccessService(reader)); var permissions = new TenantPermissionService(roles, new TenantPermissionOverrideReader(reader), reader);
        var read = permissions.HasPermissionAsync(f.User, f.Tenant, TenantPermissions.SalesInvoicesIssue);
        Task change = Task.CompletedTask;
        try
        {
            await roles.Read.Task.WaitAsync(TimeSpan.FromSeconds(8)); await writer.Database.OpenConnectionAsync();
            async Task Change()
            {
                await using var tx = await TenantAuthorizationTransactions.BeginAuthorizationChangeAsync(writer, f.Tenant);
                (await writer.UserTenants.SingleAsync()).Role = "User";
                (await writer.Set<TenantPermissionOverride>().SingleAsync()).Value = TenantPermissionOverrideValue.Allow;
                await writer.SaveChangesAsync(); await tx.CommitAsync();
            }
            change = Change(); await WaitForGate(f, ((SqlConnection)writer.Database.GetDbConnection()).ServerProcessId);
            Assert.False(change.IsCompleted);
        }
        finally { roles.Release.TrySetResult(); }
        Assert.False(await read); await change;
        Assert.False(await Permissions(reader).HasPermissionAsync(f.User, f.Tenant, TenantPermissions.SalesInvoicesIssue));
        // The mixed state (old Admin + new Allow(Read)) would incorrectly allow Issue.
    }

    [Theory]
    [InlineData(false, false)]
    [InlineData(false, true)]
    [InlineData(true, false)]
    [InlineData(true, true)]
    public async Task GateTimeoutAndCancellationLeaveNoTransactionOrWrites(bool exclusiveWaiter, bool cancel)
    {
        await using var f = await Database.Create(false, false); await using var holder = f.Context(); await using var waiter = f.Context();
        await using var held = exclusiveWaiter
            ? await TenantAuthorizationTransactions.BeginBusinessAsync(holder, f.Tenant, [])
            : await TenantAuthorizationTransactions.BeginAuthorizationChangeAsync(holder, f.Tenant);
        await waiter.Database.OpenConnectionAsync(); using var cancellation = new CancellationTokenSource();
        var waiting = exclusiveWaiter
            ? TenantAuthorizationTransactions.BeginAuthorizationChangeAsync(waiter, f.Tenant, cancellation.Token)
            : TenantAuthorizationTransactions.BeginBusinessAsync(waiter, f.Tenant, [], cancellationToken: cancellation.Token);
        await WaitForGate(f, ((SqlConnection)waiter.Database.GetDbConnection()).ServerProcessId);
        if (cancel) { cancellation.Cancel(); await Assert.ThrowsAnyAsync<OperationCanceledException>(() => waiting); }
        else Assert.Equal("ConcurrencyConflict", (await Assert.ThrowsAsync<xKsef.Application.SalesInvoices.Operations.SalesInvoiceOperationConflictException>(() => waiting)).Code);
        Assert.Null(waiter.Database.CurrentTransaction); Assert.False(await waiter.SalesInvoices.AnyAsync());
        await held.RollbackAsync(); await held.DisposeAsync();
        await using var reused = await TenantAuthorizationTransactions.BeginBusinessAsync(waiter, f.Tenant, []); await reused.CommitAsync();
    }

    private sealed class SqlCommands(DbConnection connection) : IObserver<DiagnosticListener>, IObserver<KeyValuePair<string, object?>>, IDisposable
    {
        private readonly List<IDisposable> subscriptions = [];
        private IDisposable? listeners;
        public int Count;
        public void Start() => listeners = DiagnosticListener.AllListeners.Subscribe(this);
        public void OnNext(DiagnosticListener listener)
        {
            if (listener.Name == "SqlClientDiagnosticListener") subscriptions.Add(listener.Subscribe(this));
        }
        public void OnNext(KeyValuePair<string, object?> entry)
        {
            if (entry.Key.EndsWith("WriteCommandBefore", StringComparison.Ordinal) && entry.Value?.GetType().GetProperty("Command")?.GetValue(entry.Value) is SqlCommand command && ReferenceEquals(command.Connection, connection))
                Interlocked.Increment(ref Count);
        }
        public void OnCompleted() { }
        public void OnError(Exception error) { }
        public void Dispose() { listeners?.Dispose(); foreach (var subscription in subscriptions) subscription.Dispose(); }
    }

    [Fact]
    public async Task OrdinaryPolicyReadMeasuresNativeAndEfCommandsWithoutHoldingTheGateAfterReturn()
    {
        await using var f = await Database.Create(false, false); await using var db = f.Context();
        using var commands = new SqlCommands(db.Database.GetDbConnection()); commands.Start(); var elapsed = Stopwatch.StartNew();
        Assert.True(await Permissions(db).HasPermissionAsync(f.User, f.Tenant, TenantPermissions.SalesInvoicesIssue)); elapsed.Stop();
        Assert.Equal(4, commands.Count); Assert.Null(db.Database.CurrentTransaction);
        output.WriteLine($"Ordinary policy: {commands.Count} SQL commands including native applock/APPLOCK_MODE, {elapsed.Elapsed.TotalMilliseconds:F2} ms; BEGIN/COMMIT excluded. Historical implementation read roles and overrides in 2 commands without the guarantee.");
        await using var admin = f.Context(); await using var tx = await TenantAuthorizationTransactions.BeginAuthorizationChangeAsync(admin, f.Tenant);
    }

    [Theory]
    [InlineData("role")]
    [InlineData("deleteAllow")]
    [InlineData("denyAllow")]
    [InlineData("membership")]
    [InlineData("tenantInactive")]
    [InlineData("tenantDelete")]
    public async Task AllAuthorizationDependenciesPublishUnderTheSameExclusiveProtocol(string change)
    {
        await using var f = await Database.Create(false, false); await using var setup = f.Context();
        if (change is "deleteAllow" or "denyAllow" or "membership" or "tenantDelete")
        {
            if (change is "deleteAllow" or "denyAllow") (await setup.UserTenants.SingleAsync()).Role = "User";
            var allow = Deny(f); allow.Permission = TenantPermissions.SalesInvoicesIssue; allow.Value = TenantPermissionOverrideValue.Allow; setup.Add(allow); await setup.SaveChangesAsync();
        }
        await using var writer = f.Context(); await using var reader = f.Context();
        Assert.True(await Permissions(reader).HasPermissionAsync(f.User, f.Tenant, TenantPermissions.SalesInvoicesIssue));
        await using var tx = await TenantAuthorizationTransactions.BeginAuthorizationChangeAsync(writer, f.Tenant);
        if (change == "role") (await writer.UserTenants.SingleAsync()).Role = "User";
        else if (change == "deleteAllow") writer.Remove(await writer.Set<TenantPermissionOverride>().SingleAsync());
        else if (change == "denyAllow") (await writer.Set<TenantPermissionOverride>().SingleAsync()).Value = TenantPermissionOverrideValue.Deny;
        else if (change == "membership") writer.Remove(await writer.UserTenants.SingleAsync());
        else if (change == "tenantInactive") (await writer.Tenants.SingleAsync()).IsActive = false;
        else writer.Remove(await writer.Tenants.SingleAsync());
        await writer.SaveChangesAsync(); await reader.Database.OpenConnectionAsync();
        var read = Permissions(reader).HasPermissionAsync(f.User, f.Tenant, TenantPermissions.SalesInvoicesIssue);
        await WaitForGate(f, ((SqlConnection)reader.Database.GetDbConnection()).ServerProcessId);
        Assert.False(read.IsCompleted); await tx.CommitAsync(); Assert.False(await read);
        if (change is "membership" or "tenantDelete") Assert.False(await reader.Set<TenantPermissionOverride>().AnyAsync());
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task LostRealGateDiscardsTheTransactionAndInvalidatesItsNativeHandle(bool mars)
    {
        await using var f = await Database.Create(mars, false); await using var db = f.Context(); var invoice = Invoice(f);
        await using var tx = await TenantAuthorizationTransactions.BeginBusinessAsync(db, f.Tenant, [invoice.Id]); var native = tx.GetDbTransaction();
        await new SalesInvoiceRepository(db).AddAsync(invoice, default, ct => Authorize(db, f, ct));
        // Fault injection: unlike a normal savepoint created after declaration, explicit release destroys the real gate.
        await using (var command = db.Database.GetDbConnection().CreateCommand())
        {
            command.Transaction = native; command.CommandText = "EXEC sys.sp_releaseapplock @Resource=@resource,@LockOwner='Transaction'";
            var parameter = command.CreateParameter(); parameter.ParameterName = "@resource"; parameter.Value = TenantAuthorizationTransactions.Resource(f.Tenant); command.Parameters.Add(parameter); await command.ExecuteNonQueryAsync();
        }
        await Assert.ThrowsAsync<InvalidOperationException>(() => TenantAuthorizationTransactions.EnsureAsync(db, f.Tenant, false, default));
        await Assert.ThrowsAnyAsync<Exception>(() => tx.CommitAsync()); await Assert.ThrowsAnyAsync<Exception>(() => native.CommitAsync());
        await using var check = f.Context(); Assert.False(await check.SalesInvoices.AnyAsync(x => x.Id == invoice.Id));
    }

    [Fact]
    public async Task NewEarlierLevelIsRejectedAcrossCallsInTheSameTransaction()
    {
        await using var f = await Database.Create(false, false); await using var db = f.Context();
        await using var tx = await TenantAuthorizationTransactions.BeginOwnedBusinessAsync(db, f.Tenant, default);
        await SalesInvoiceWriteLocks.AcquireAsync(db, f.Tenant, Guid.NewGuid(), default);
        await Assert.ThrowsAsync<InvalidOperationException>(() => SqlTransactionLocks.AcquireAsync(db, $"xKsef:operation:{f.Tenant:N}:{Guid.NewGuid():N}", 100, default));
        await Assert.ThrowsAsync<InvalidOperationException>(() => SalesInvoiceWriteLocks.AcquireAsync(db, f.Tenant, Guid.NewGuid(), default));
        Assert.False(await db.SalesInvoices.AnyAsync());
    }

    [Fact]
    public async Task CancelledGateEntryDetachesTheDraftSoLaterSaveCannotCommitItAfterRevocation()
    {
        await using var f = await Database.Create(false, false); await using var db = f.Context(); await using var admin = f.Context();
        var invoice = Invoice(f); var repository = new SalesInvoiceRepository(db); await repository.AddAsync(invoice, default, ct => Authorize(db, f, ct));
        var version = invoice.RowVersion.ToArray(); invoice.UpdateDraft(invoice.ToDraft() with { Notes = "cancelled before entering scope" }, f.User, DateTimeOffset.UtcNow, new());
        await using var held = await TenantAuthorizationTransactions.BeginAuthorizationChangeAsync(admin, f.Tenant); admin.Add(Deny(f)); await admin.SaveChangesAsync();
        await db.Database.OpenConnectionAsync(); using var cancellation = new CancellationTokenSource();
        var save = repository.SaveAsync(invoice, version, cancellation.Token, ct => Authorize(db, f, ct));
        await WaitForGate(f, ((SqlConnection)db.Database.GetDbConnection()).ServerProcessId); cancellation.Cancel();
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => save); Assert.Equal(EntityState.Detached, db.Entry(invoice).State);
        await held.CommitAsync(); Assert.Equal(0, await db.SaveChangesAsync());
        await using var check = f.Context(); Assert.Null(await check.SalesInvoices.Where(x => x.Id == invoice.Id).Select(x => x.Notes).SingleAsync());
        Assert.False(await Permissions(check).HasPermissionAsync(f.User, f.Tenant, TenantPermissions.SalesInvoicesEditDraft));
    }
}
