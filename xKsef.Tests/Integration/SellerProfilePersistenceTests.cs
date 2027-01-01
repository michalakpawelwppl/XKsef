using System.Text.Json;
using System.Data.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Data.SqlClient;
using xKsef.Application.Tenants;
using xKsef.Contracts.Tenants;
using xKsef.Domain.Tenants;
using xKsef.Infrastructure.Identity;
using xKsef.Infrastructure.Persistence;
using xKsef.Infrastructure.Tenants;

namespace xKsef.Tests.Integration;

public sealed class SellerProfilePersistenceTests
{
    private const string Previous = "20261218080429_AddSalesInvoiceProductSources";
    private const string Current = "20261230115702_AddTenantSellerProfiles";
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);
    private static SellerProfileWriteRequest Input(string? version, string data) => JsonSerializer.Deserialize<SellerProfileWriteRequest>("{\"expectedVersion\":" + JsonSerializer.Serialize(version) + ",\"data\":" + data + "}", Json)!;
    private static TenantPermissionService Permissions(AppDbContext db) => new(new TenantAccessService(db), new TenantPermissionOverrideReader(db), db);
    private static SellerProfileRepository Repository(AppDbContext db) => new(db, Permissions(db), TimeProvider.System);
    private sealed class Fixture(SqlServerTestDatabase owned, bool mars) : IAsyncDisposable
    {
        public Guid A { get; private set; }
        public Guid B { get; private set; }
        public string Actor { get; } = Guid.NewGuid().ToString("N");
        public string ConnectionString => new SqlConnectionStringBuilder(owned.InstanceConnectionString) { MultipleActiveResultSets = mars }.ConnectionString;
        public AppDbContext Context(params IInterceptor[] interceptors) => new(new DbContextOptionsBuilder<AppDbContext>().UseSqlServer(ConnectionString).AddInterceptors(interceptors).Options);
        public async Task WaitForSession(int session)
        {
            // The shared observer accepts only its global fixture. This fixture owns a distinct generated database.
            Assert.Equal(owned.Name, new SqlConnectionStringBuilder(ConnectionString).InitialCatalog);
            using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(10));
            await using var connection = new SqlConnection(ConnectionString); await connection.OpenAsync(timeout.Token);
            await using var command = connection.CreateCommand();
            command.CommandText = "SELECT CASE WHEN DB_NAME()=@database AND CONVERT(int,SERVERPROPERTY('IsLocalDB'))=1 THEN 1 ELSE 0 END";
            command.Parameters.AddWithValue("@database", owned.Name); Assert.Equal(1, Convert.ToInt32(await command.ExecuteScalarAsync(timeout.Token)));
            command.CommandText = "SELECT COUNT(*) FROM sys.dm_exec_requests WHERE database_id=DB_ID() AND session_id=@session AND wait_type LIKE 'LCK[_]M[_]%'";
            command.Parameters.AddWithValue("@session", session);
            while (Convert.ToInt32(await command.ExecuteScalarAsync(timeout.Token)) == 0) await Task.Delay(20, timeout.Token);
        }
        public static async Task<Fixture> Create(bool mars = false, bool rcsi = false)
        {
            var owned = await SqlServerTestDatabase.CreateEmptyAsync(); var f = new Fixture(owned, mars);
            try
            {
                await using (var migrate = owned.CreateContext()) await migrate.Database.MigrateAsync();
                await using (var master = new SqlConnection(new SqlConnectionStringBuilder(owned.InstanceConnectionString) { InitialCatalog = "master" }.ConnectionString))
                {
                    await master.OpenAsync(); await using var command = master.CreateCommand();
                    command.CommandText = $"ALTER DATABASE [{owned.Name}] SET READ_COMMITTED_SNAPSHOT {(rcsi ? "ON" : "OFF")} WITH ROLLBACK IMMEDIATE"; await command.ExecuteNonQueryAsync();
                }
                await using var db = f.Context();
                var tax = new TaxEntity { Id = Guid.NewGuid(), Nip = "5261040828", Name = "Shared tax identity" };
                var a = new Tenant { Name = "A", TaxEntity = tax }; var b = new Tenant { Name = "B", TaxEntity = tax }; f.A = a.Id; f.B = b.Id;
                db.Users.Add(new ApplicationUser { Id = f.Actor, UserName = f.Actor, NormalizedUserName = f.Actor.ToUpperInvariant() });
                db.Tenants.AddRange(a, b); db.UserTenants.AddRange(new UserTenant { UserId = f.Actor, TenantId = a.Id, Role = "Admin" }, new UserTenant { UserId = f.Actor, TenantId = b.Id, Role = "Admin" });
                await db.SaveChangesAsync(); return f;
            }
            catch { await owned.DisposeAsync(); throw; }
        }
        public ValueTask DisposeAsync() => new(owned.DisposeAsync());
    }
    [Fact]
    public async Task MissingPartialFullAndUpdatesKeepTenantIdentityAndAllSourceData()
    {
        await using var f = await Fixture.Create(); await using var db = f.Context(); var repo = Repository(db);
        var missing = await repo.ReadAsync(f.A, f.Actor); Assert.Equal("Missing", missing.Status); Assert.Null(missing.Data); Assert.Null(missing.Version); Assert.Equal("Shared tax identity", missing.SuggestedName);
        var a = await repo.WriteAsync(f.A, f.Actor, Input(null, "{\"name\":\"A name\",\"address\":{\"countryCode\":\"PL\",\"line1\":\"Main\",\"gln\":\"ABC\"},\"correspondenceAddress\":{\"countryCode\":\"ZZ\",\"gln\":\"000\"},\"contacts\":[{\"email\":\" a@b \t\",\"phone\":\"+001\"}],\"eori\":\"E\"}".Replace("\t", "\\t")));
        Assert.Equal(8, Convert.FromBase64String(a.Version!).Length); Assert.Equal("ABC", a.Data!.Address!.Gln);
        var b = await repo.WriteAsync(f.B, f.Actor, Input(null, "{}")); Assert.Equal("Present", b.Status); Assert.Null(b.Data!.Name); Assert.Null(b.SuggestedName);
        var updated = await repo.WriteAsync(f.A, f.Actor, Input(a.Version, "{\"address\":{\"line2\":\"Second\"},\"name\":null}"));
        Assert.NotEqual(a.Version, updated.Version); Assert.Equal("ABC", updated.Data!.Address!.Gln); Assert.Null(updated.Data.Name); Assert.Equal(a.Data.Contacts, updated.Data.Contacts);
        Assert.Equal(b.Version, (await repo.ReadAsync(f.B, f.Actor)).Version); Assert.Equal("Shared tax identity", (await db.TaxEntities.SingleAsync()).Name);
        var before = updated.Version; var noop = await repo.WriteAsync(f.A, f.Actor, Input(before, "{}")); Assert.Equal(before, noop.Version);
        Assert.Equal("SellerProfileAlreadyExists", (await Assert.ThrowsAsync<SellerProfileConflictException>(() => repo.WriteAsync(f.A, f.Actor, Input(null, "{}")))).Code);
        Assert.Equal("SellerProfileVersionConflict", (await Assert.ThrowsAsync<SellerProfileConflictException>(() => repo.WriteAsync(f.A, f.Actor, Input(a.Version, "{}")))).Code);
    }
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task ConcurrentCreateAndUpdateHaveExactlyOneWinner(bool identical)
    {
        await using var f = await Fixture.Create();
        async Task<string> Write(string? version, string name)
        {
            await using var db = f.Context();
            try { return (await Repository(db).WriteAsync(f.A, f.Actor, Input(version, "{\"name\":\"" + name + "\"}"))).Version!; }
            catch (SellerProfileConflictException e) { return e.Code; }
        }
        var creates = await Task.WhenAll(Write(null, "One"), Write(null, identical ? "One" : "Two")); Assert.Single(creates, x => x == "SellerProfileAlreadyExists");
        await using var check = f.Context(); var before = await Repository(check).ReadAsync(f.A, f.Actor);
        var writes = await Task.WhenAll(Write(before.Version, "Three"), Write(before.Version, "Four")); Assert.Single(writes, x => x == "SellerProfileVersionConflict");
        Assert.Single(await check.TenantSellerProfiles.AsNoTracking().ToArrayAsync()); Assert.Empty(await check.TenantSellerProfiles.Where(x => x.TenantId == f.B).ToArrayAsync());
    }
    [Fact]
    public async Task TrackedWritesRequireTheActualDeclaredScopeAndRawDmlIsRejected()
    {
        await using var f = await Fixture.Create(); await using var db = f.Context();
        db.Add(TenantSellerProfile.Create(f.A, f.Actor, DateTimeOffset.UtcNow, new()));
        await Assert.ThrowsAsync<InvalidOperationException>(() => db.SaveChangesAsync()); db.ChangeTracker.Clear();
        await Assert.ThrowsAsync<InvalidOperationException>(() => db.Database.ExecuteSqlRawAsync("UPDATE p SET Data=Data FROM dbo.TenantSellerProfiles p WHERE 1=0"));
        await using var read = await SellerProfileTransactions.BeginAsync(db, Permissions(db), f.A, f.Actor, false);
        db.Add(TenantSellerProfile.Create(f.A, f.Actor, DateTimeOffset.UtcNow, new()));
        await Assert.ThrowsAsync<InvalidOperationException>(() => db.SaveChangesAsync());
        Assert.False(await db.TenantSellerProfiles.AsNoTracking().AnyAsync());
    }
    [Fact]
    public async Task MigrationPreservesDataAndRefusesDowngradeWithEvenAnEmptyProfile()
    {
        await using var f = await Fixture.Create(); await using var db = f.Context(); var migrator = db.GetService<IMigrator>();
        await migrator.MigrateAsync(Previous); await migrator.MigrateAsync(Current); Assert.False(db.Database.HasPendingModelChanges());
        Assert.Equal(2, await db.Tenants.CountAsync()); Assert.Empty(await db.TenantSellerProfiles.ToArrayAsync());
        await Repository(db).WriteAsync(f.A, f.Actor, Input(null, "{}"));
        var error = await Assert.ThrowsAsync<SqlException>(() => migrator.MigrateAsync(Previous)); Assert.Equal(51171, error.Number);
        Assert.Contains(Current, await db.Database.GetAppliedMigrationsAsync()); Assert.Equal(2, await db.Tenants.CountAsync());
    }
    public static IEnumerable<object[]> Configurations()
    {
        foreach (var mars in new[] { false, true }) foreach (var rcsi in new[] { false, true }) yield return [mars, rcsi];
    }
    [Fact]
    public async Task MigrationRefusesDowngradeWithOnlyAManageOverride()
    {
        await using var f = await Fixture.Create(); await using var db = f.Context();
        await using (var tx = await TenantAuthorizationTransactions.BeginAuthorizationChangeAsync(db, f.A))
        {
            db.Add(new TenantPermissionOverride { TenantId = f.A, UserId = f.Actor, Permission = TenantPermissions.SellerProfileManage, Value = TenantPermissionOverrideValue.Allow, UpdatedBy = f.Actor, UpdatedAt = DateTimeOffset.UtcNow }); await db.SaveChangesAsync(); await tx.CommitAsync();
        }
        Assert.False(await db.TenantSellerProfiles.AnyAsync());
        Assert.Equal(51171, (await Assert.ThrowsAsync<SqlException>(() => db.GetService<IMigrator>().MigrateAsync(Previous))).Number);
        Assert.Contains(Current, await db.Database.GetAppliedMigrationsAsync()); Assert.Single(await db.Set<TenantPermissionOverride>().ToArrayAsync());
    }
    [Fact]
    public async Task NativeBackupRestoreRetainsBothTenantProfilesPermissionsAndHistoricalInvoice()
    {
        await using var f = await Fixture.Create(); await using var db = f.Context();
        var a = await Repository(db).WriteAsync(f.A, f.Actor, Input(null, "{\"name\":\"A restored\",\"contacts\":[{\"email\":\"a@b\"}]}"));
        var b = await Repository(db).WriteAsync(f.B, f.Actor, Input(null, "{\"name\":\"B restored\"}"));
        db.ChangeTracker.Clear();
        var invoice = xKsef.Domain.SalesInvoices.SalesInvoice.Create(f.A, new() { Seller = new() { Name = "Historical seller" } }, f.Actor, DateTimeOffset.UtcNow, new());
        await new xKsef.Infrastructure.Persistence.Repositories.SalesInvoiceRepository(db).AddAsync(invoice, default);
        db.ChangeTracker.Clear();
        await using (var tx = await TenantAuthorizationTransactions.BeginAuthorizationChangeAsync(db, f.A))
        {
            db.Add(new TenantPermissionOverride { TenantId = f.A, UserId = f.Actor, Permission = TenantPermissions.SellerProfileManage, Value = TenantPermissionOverrideValue.Allow, UpdatedBy = f.Actor, UpdatedAt = DateTimeOffset.UtcNow }); await db.SaveChangesAsync(); await tx.CommitAsync();
        }
        await using var target = await SqlServerTestDatabase.CreateEmptyAsync();
        var sourceName = new SqlConnectionStringBuilder(f.ConnectionString).InitialCatalog;
        var backup = Path.Combine(Path.GetTempPath(), "xksef-stage7a-" + Guid.NewGuid().ToString("N") + ".bak");
        try
        {
            await using var master = new SqlConnection(new SqlConnectionStringBuilder(f.ConnectionString) { InitialCatalog = "master" }.ConnectionString); await master.OpenAsync();
            var files = new List<(string Source, string Target)>();
            await using (var command = master.CreateCommand())
            {
                command.CommandText = "SELECT s.name,t.physical_name FROM sys.master_files s JOIN sys.master_files t ON s.type=t.type WHERE s.database_id=DB_ID(@source) AND t.database_id=DB_ID(@target)";
                command.Parameters.AddWithValue("@source", sourceName); command.Parameters.AddWithValue("@target", target.Name);
                await using var reader = await command.ExecuteReaderAsync(); while (await reader.ReadAsync()) files.Add((reader.GetString(0), reader.GetString(1)));
            }
            Assert.Equal(2, files.Count);
            string Literal(string value) => "N'" + value.Replace("'", "''") + "'";
            await using (var command = master.CreateCommand())
            {
                command.CommandTimeout = 60;
                command.CommandText = $"BACKUP DATABASE [{sourceName}] TO DISK={Literal(backup)} WITH COPY_ONLY,INIT; ALTER DATABASE [{target.Name}] SET SINGLE_USER WITH ROLLBACK IMMEDIATE; RESTORE DATABASE [{target.Name}] FROM DISK={Literal(backup)} WITH REPLACE," + string.Join(",", files.Select(x => $"MOVE {Literal(x.Source)} TO {Literal(x.Target)}")) + $"; ALTER DATABASE [{target.Name}] SET MULTI_USER;";
                await command.ExecuteNonQueryAsync();
            }
            await using var restored = target.CreateContext(); var ar = await Repository(restored).ReadAsync(f.A, f.Actor); var br = await Repository(restored).ReadAsync(f.B, f.Actor);
            Assert.Equal(JsonSerializer.Serialize(a), JsonSerializer.Serialize(ar)); Assert.Equal(JsonSerializer.Serialize(b), JsonSerializer.Serialize(br));
            var historical = await new xKsef.Infrastructure.Persistence.Repositories.SalesInvoiceRepository(restored).GetAsync(f.A, invoice.Id, false, default);
            Assert.Equal("Historical seller", historical!.ToDraft().Seller!.Name); Assert.Equal(invoice.RowVersion, historical.RowVersion);
            Assert.Single(await restored.Set<TenantPermissionOverride>().ToArrayAsync()); Assert.Equal(26, (await restored.Database.GetAppliedMigrationsAsync()).Count());
        }
        finally { if (File.Exists(backup)) File.Delete(backup); }
    }
    private sealed class CommitGate : DbTransactionInterceptor
    {
        public bool Armed;
        public TaskCompletionSource Entered { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);
        public TaskCompletionSource Release { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);
        public override async ValueTask<InterceptionResult> TransactionCommittingAsync(DbTransaction tx, TransactionEventData data, InterceptionResult result, CancellationToken ct = default)
        {
            if (Armed) { Armed = false; Entered.TrySetResult(); await Release.Task.WaitAsync(TimeSpan.FromSeconds(15), ct); }
            return result;
        }
    }
    private sealed class CommitFailure(bool after) : DbTransactionInterceptor
    {
        public bool Armed;
        public override ValueTask<InterceptionResult> TransactionCommittingAsync(DbTransaction tx, TransactionEventData data, InterceptionResult result, CancellationToken ct = default)
        { if (Armed && !after) { Armed = false; throw new IOException("Synthetic failure before native commit."); } return ValueTask.FromResult(result); }
        public override Task TransactionCommittedAsync(DbTransaction tx, TransactionEndEventData data, CancellationToken ct = default)
        { if (Armed && after) { Armed = false; throw new IOException("Synthetic response failure after native commit."); } return Task.CompletedTask; }
    }
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task FailureBeforeOrAfterNativeCommitHasAnIndependentlyVerifiedAtomicOutcome(bool after)
    {
        await using var f = await Fixture.Create(); var failure = new CommitFailure(after); await using var db = f.Context(failure); var repo = Repository(db);
        var old = await repo.WriteAsync(f.A, f.Actor, Input(null, "{\"name\":\"Before\",\"contacts\":[{\"email\":\"old@x\"}]}")); failure.Armed = true;
        await Assert.ThrowsAsync<IOException>(() => repo.WriteAsync(f.A, f.Actor, Input(old.Version, "{\"name\":\"After\",\"contacts\":[{\"email\":\"new@x\"}]}")));
        await using var independent = f.Context(); var actual = await Repository(independent).ReadAsync(f.A, f.Actor);
        Assert.Equal(after ? "After" : "Before", actual.Data!.Name); Assert.Equal(after ? "new@x" : "old@x", actual.Data.Contacts.Single().Email);
        Assert.Equal(!after, actual.Version == old.Version); Assert.Equal("Missing", (await Repository(independent).ReadAsync(f.B, f.Actor)).Status);
    }
    [Fact]
    public async Task RealSqlChecksRejectInvalidJsonAuditNullAndForeignTenantWithoutChangingData()
    {
        await using var f = await Fixture.Create(); await using var db = f.Context(); var p = await Repository(db).WriteAsync(f.A, f.Actor, Input(null, "{\"name\":\"Intact\"}"));
        await using var connection = new SqlConnection(f.ConnectionString); await connection.OpenAsync();
        foreach (var invalid in new[] { "not json", "[]", "{}", "{\"Version\":2}", "{\"Version\":null}" })
        {
            await using var command = connection.CreateCommand(); command.CommandText = "UPDATE TenantSellerProfiles SET Data=@data WHERE TenantId=@tenant";
            command.Parameters.AddWithValue("@data", invalid); command.Parameters.AddWithValue("@tenant", f.A);
            Assert.Equal(547, (await Assert.ThrowsAsync<SqlException>(() => command.ExecuteNonQueryAsync())).Number);
        }
        foreach (var change in new[] { "Data=NULL", "CreatedBy=NULL", "UpdatedBy=N''", "UpdatedAt=DATEADD(day,-1,CreatedAt)" })
        {
            await using var command = connection.CreateCommand(); command.CommandText = $"UPDATE TenantSellerProfiles SET {change} WHERE TenantId=@tenant"; command.Parameters.AddWithValue("@tenant", f.A);
            await Assert.ThrowsAsync<SqlException>(() => command.ExecuteNonQueryAsync());
        }
        await using (var command = connection.CreateCommand())
        {
            command.CommandText = "INSERT TenantSellerProfiles(TenantId,Data,CreatedAt,CreatedBy,UpdatedAt,UpdatedBy) SELECT NEWID(),Data,CreatedAt,CreatedBy,UpdatedAt,UpdatedBy FROM TenantSellerProfiles WHERE TenantId=@tenant"; command.Parameters.AddWithValue("@tenant", f.A);
            Assert.Equal(547, (await Assert.ThrowsAsync<SqlException>(() => command.ExecuteNonQueryAsync())).Number);
        }
        var after = await Repository(db).ReadAsync(f.A, f.Actor); Assert.Equal(p.Version, after.Version); Assert.Equal(p.Data, after.Data);
    }
    [Fact]
    public async Task ReleasedProfileLockCannotAuthorizeTrackedSaveAndReadWaitsForCommittedVersion()
    {
        await using var f = await Fixture.Create(); await using var db = f.Context(); var old = await Repository(db).WriteAsync(f.A, f.Actor, Input(null, "{\"name\":\"Old\"}"));
        await using (var tx = await SellerProfileTransactions.BeginAsync(db, Permissions(db), f.A, f.Actor, true))
        {
            var row = await db.TenantSellerProfiles.SingleAsync(x => x.TenantId == f.A); row.Update(new() { Name = "Never" }, f.Actor, DateTimeOffset.UtcNow, false);
            var resource = SellerProfileTransactions.Resource(f.A); await db.Database.ExecuteSqlInterpolatedAsync($"EXEC sys.sp_releaseapplock @Resource={resource},@LockOwner=N'Transaction'");
            await Assert.ThrowsAsync<InvalidOperationException>(() => db.SaveChangesAsync()); Assert.True(db.InvoiceTransactionDiscarded);
        }
        await using var writeDb = f.Context(); await using var reader = f.Context();
        await using (var writer = await SellerProfileTransactions.BeginAsync(writeDb, Permissions(writeDb), f.A, f.Actor, true))
        {
            var row = await writeDb.TenantSellerProfiles.SingleAsync(x => x.TenantId == f.A); row.Update(new() { Name = "Committed" }, f.Actor, DateTimeOffset.UtcNow, false); await writeDb.SaveChangesAsync();
            await reader.Database.OpenConnectionAsync(); var pending = Repository(reader).ReadAsync(f.A, f.Actor);
            try { await f.WaitForSession(((SqlConnection)reader.Database.GetDbConnection()).ServerProcessId); Assert.False(pending.IsCompleted); }
            finally { await writer.CommitAsync(); }
            var read = await pending; Assert.Equal("Committed", read.Data!.Name); Assert.NotEqual(old.Version, read.Version);
        }
    }
    [Fact]
    public async Task ProfileDmlVariantsAreRejectedButUnrelatedSqlAndFreshContextRemainUsable()
    {
        await using var f = await Fixture.Create(); await using var db = f.Context();
        foreach (var sql in new[] { "DELETE FROM dbo.TenantSellerProfiles WHERE 1=0", "UPDATE [dbo].[TenantSellerProfiles] SET Data=Data WHERE 1=0", "UPDATE p SET Data=p.Data FROM [TenantSellerProfiles] AS p WHERE 1=0", "WITH p AS (SELECT * FROM TenantSellerProfiles) DELETE FROM p WHERE 1=0" })
            await Assert.ThrowsAsync<InvalidOperationException>(() => db.Database.ExecuteSqlRawAsync(sql));
        await Assert.ThrowsAsync<InvalidOperationException>(() => db.TenantSellerProfiles.ExecuteDeleteAsync());
        Assert.Equal(42, await db.Database.SqlQueryRaw<int>("SELECT 42 AS Value").SingleAsync());
        await using (var read = await SellerProfileTransactions.BeginAsync(db, Permissions(db), f.A, f.Actor, false)) { await read.RollbackAsync(); }
        await Assert.ThrowsAsync<InvalidOperationException>(() => SellerProfileTransactions.VerifyAsync(db, f.A, f.Actor, false));
        Assert.Equal("Present", (await Repository(db).WriteAsync(f.A, f.Actor, Input(null, "{}"))).Status);
    }
    [Fact]
    public async Task ProviderReusesOnlyItsDeclaredReadScopeAndCannotAdoptAmbientDirtyOrWriteParents()
    {
        await using var f = await Fixture.Create(); await using var db = f.Context();
        using (var ambient = new System.Transactions.TransactionScope(System.Transactions.TransactionScopeAsyncFlowOption.Enabled))
            await Assert.ThrowsAsync<InvalidOperationException>(() => SellerProfileTransactions.BeginAsync(db, Permissions(db), f.A, f.Actor, false));
        var tenant = await db.Tenants.SingleAsync(x => x.Id == f.A); tenant.Name = "Unsaved";
        await Assert.ThrowsAsync<InvalidOperationException>(() => Repository(db).ReadAsync(f.A, f.Actor)); db.ChangeTracker.Clear();
        await using (var read = await SellerProfileTransactions.BeginAsync(db, Permissions(db), f.A, f.Actor, false))
        {
            var actual = read.GetDbTransaction(); Assert.Equal("Missing", (await Repository(db).ReadAsync(f.A, f.Actor)).Status);
            Assert.Same(actual, db.Database.CurrentTransaction!.GetDbTransaction()); Assert.NotNull(actual.Connection);
            await Assert.ThrowsAsync<InvalidOperationException>(() => SellerProfileTransactions.VerifyAsync(db, f.A, "another actor", false));
            await Assert.ThrowsAsync<InvalidOperationException>(() => Repository(db).WriteAsync(f.A, f.Actor, Input(null, "{}"))); await read.RollbackAsync();
        }
        await Repository(db).WriteAsync(f.A, f.Actor, Input(null, "{}")); db.ChangeTracker.Clear();
        await using (var write = await SellerProfileTransactions.BeginAsync(db, Permissions(db), f.A, f.Actor, true))
        {
            var row = await db.TenantSellerProfiles.SingleAsync(x => x.TenantId == f.A); db.Remove(row);
            await Assert.ThrowsAsync<NotSupportedException>(() => db.SaveChangesAsync()); db.Entry(row).State = EntityState.Unchanged;
            db.Entry(row).Property(x => x.CreatedBy).CurrentValue = "another actor";
            await Assert.ThrowsAsync<InvalidOperationException>(() => db.SaveChangesAsync()); await write.RollbackAsync();
        }
        await using var check = f.Context(); Assert.Single(await check.TenantSellerProfiles.ToArrayAsync()); Assert.Equal(f.Actor, (await check.TenantSellerProfiles.SingleAsync()).CreatedBy);
    }
    [Fact]
    public async Task HistoricalContactTextIsPreservedByOmissionAndEveryMaterialGroupChangesTheRootVersion()
    {
        await using var f = await Fixture.Create(); await using var db = f.Context();
        await Repository(db).WriteAsync(f.A, f.Actor, Input(null, "{\"name\":\"A\",\"address\":{\"countryCode\":\"PL\",\"gln\":\"ABC\"},\"contacts\":[{\"email\":\"a@b\"}]}"));
        // Simulate a historical stored text without routing it through the current new-input writer.
        await using (var connection = new SqlConnection(f.ConnectionString))
        {
            await connection.OpenAsync(); await using var command = connection.CreateCommand(); command.CommandText = "UPDATE TenantSellerProfiles SET Data=JSON_MODIFY(Data,'$.Contacts[0].Email',N'legacy-invalid') WHERE TenantId=@tenant"; command.Parameters.AddWithValue("@tenant", f.A); await command.ExecuteNonQueryAsync();
        }
        var old = await Repository(db).ReadAsync(f.A, f.Actor); var renamed = await Repository(db).WriteAsync(f.A, f.Actor, Input(old.Version, "{\"name\":\"Renamed\"}"));
        Assert.Equal("legacy-invalid", renamed.Data!.Contacts[0].Email);
        var error = await Assert.ThrowsAsync<SellerProfileValidationException>(() => Repository(db).WriteAsync(f.A, f.Actor, Input(renamed.Version, "{\"contacts\":[{\"email\":\"legacy-invalid\"}]}")));
        Assert.Contains(error.Issues, x => x.Code == "InvalidEmailFormat" && x.Path == "data.contacts[0].email"); Assert.Equal(renamed.Version, (await Repository(db).ReadAsync(f.A, f.Actor)).Version);
        var current = renamed;
        foreach (var patch in new[] { "{\"address\":{\"gln\":\"XYZ\"}}", "{\"correspondenceAddress\":{\"countryCode\":\"ZZ\",\"line1\":\"Other\"}}", "{\"eori\":\"E\"}", "{\"contacts\":[{\"email\":\"a@b\"},{\"phone\":\"+001\"}]}", "{\"contacts\":[{\"phone\":\"+001\"},{\"email\":\"a@b\"}]}" })
        {
            var next = await Repository(db).WriteAsync(f.A, f.Actor, Input(current.Version, patch)); Assert.NotEqual(current.Version, next.Version); current = next;
        }
        Assert.Equal(current.Version, (await Repository(db).WriteAsync(f.A, f.Actor, Input(current.Version, "{}"))).Version);
        Assert.Equal("Missing", (await Repository(db).ReadAsync(f.B, f.Actor)).Status);
    }
    [Fact]
    public async Task ProfileLockTimeoutIsExplicitAndLeavesBothTenantProfilesUnchanged()
    {
        await using var f = await Fixture.Create(); await using var owner = f.Context(); await using var waiting = f.Context();
        var before = await Repository(owner).WriteAsync(f.A, f.Actor, Input(null, "{\"name\":\"Before timeout\"}"));
        await using (var held = await SellerProfileTransactions.BeginAsync(owner, Permissions(owner), f.A, f.Actor, true))
        {
            await waiting.Database.OpenConnectionAsync(); var task = Repository(waiting).ReadAsync(f.A, f.Actor);
            try { await f.WaitForSession(((SqlConnection)waiting.Database.GetDbConnection()).ServerProcessId); Assert.Equal("SellerProfileLockUnavailable", (await Assert.ThrowsAsync<SellerProfileConflictException>(() => task)).Code); }
            finally { await held.RollbackAsync(); }
        }
        await using var check = f.Context(); var after = await Repository(check).ReadAsync(f.A, f.Actor); Assert.Equal(before.Version, after.Version); Assert.Equal(before.Data!.Name, after.Data!.Name); Assert.Equal("Missing", (await Repository(check).ReadAsync(f.B, f.Actor)).Status);
    }
    [Fact]
    public async Task CancellationAtNativeCommitRollsBackAndDoesNotLeaveAReusableStaleScope()
    {
        await using var f = await Fixture.Create(); var gate = new CommitGate(); await using var db = f.Context(gate); var repo = Repository(db);
        var old = await repo.WriteAsync(f.A, f.Actor, Input(null, "{\"name\":\"Before cancellation\"}"));
        using var cancel = new CancellationTokenSource(); gate.Armed = true;
        var pending = repo.WriteAsync(f.A, f.Actor, Input(old.Version, "{\"name\":\"Cancelled\"}"), cancel.Token);
        try { await gate.Entered.Task.WaitAsync(TimeSpan.FromSeconds(10)); cancel.Cancel(); await Assert.ThrowsAnyAsync<OperationCanceledException>(() => pending); }
        finally { gate.Release.TrySetResult(); }
        await using var check = f.Context(); var actual = await Repository(check).ReadAsync(f.A, f.Actor); Assert.Equal(old.Version, actual.Version); Assert.Equal("Before cancellation", actual.Data!.Name);
        Assert.Null(db.Database.CurrentTransaction); Assert.Equal("Recovered", (await repo.WriteAsync(f.A, f.Actor, Input(old.Version, "{\"name\":\"Recovered\"}"))).Data!.Name); Assert.Equal("Missing", (await Repository(check).ReadAsync(f.B, f.Actor)).Status);
    }
    [Theory, MemberData(nameof(Configurations))]
    public async Task BusinessCommitPrecedesWaitingRevocationAndOtherTenantStillWrites(bool mars, bool rcsi)
    {
        await using var f = await Fixture.Create(mars, rcsi); var gate = new CommitGate();
        await using var business = f.Context(gate); await using var admin = f.Context();
        await using var tx = await SellerProfileTransactions.BeginAsync(business, Permissions(business), f.A, f.Actor, true);
        business.Add(TenantSellerProfile.Create(f.A, f.Actor, DateTimeOffset.UtcNow, new() { Name = "Committed before revoke" })); await business.SaveChangesAsync();
        gate.Armed = true; var committing = tx.CommitAsync(); Task? revoke = null;
        try
        {
            await gate.Entered.Task.WaitAsync(TimeSpan.FromSeconds(10)); await admin.Database.OpenConnectionAsync();
            async Task Revoke()
            {
                await using var change = await TenantAuthorizationTransactions.BeginAuthorizationChangeAsync(admin, f.A);
                admin.Add(new TenantPermissionOverride { TenantId = f.A, UserId = f.Actor, Permission = TenantPermissions.SellerProfileManage, Value = TenantPermissionOverrideValue.Deny, UpdatedBy = f.Actor, UpdatedAt = DateTimeOffset.UtcNow });
                await admin.SaveChangesAsync(); await change.CommitAsync();
            }
            revoke = Revoke(); await f.WaitForSession(((SqlConnection)admin.Database.GetDbConnection()).ServerProcessId); Assert.False(revoke.IsCompleted);
            await using var other = f.Context(); var b = await Repository(other).WriteAsync(f.B, f.Actor, Input(null, "{\"name\":\"Independent B\"}")); Assert.Equal("Independent B", b.Data!.Name);
        }
        finally { gate.Release.TrySetResult(); await committing; if (revoke is not null) await revoke; }
        await committing; await revoke!;
        await using var check = f.Context(); Assert.Equal("Committed before revoke", (await Repository(check).ReadAsync(f.A, f.Actor)).Data!.Name);
        await Assert.ThrowsAsync<TenantPermissionDeniedException>(() => Repository(check).WriteAsync(f.A, f.Actor, Input(null, "{}")));
    }
    [Theory, MemberData(nameof(Configurations))]
    public async Task CommittedDenyBlocksWaitingBusinessButRolledBackDenyDoesNot(bool mars, bool rcsi)
    {
        await using var f = await Fixture.Create(mars, rcsi);
        foreach (var commit in new[] { false, true })
        {
            await using var admin = f.Context(); await using var business = f.Context();
            await using var change = await TenantAuthorizationTransactions.BeginAuthorizationChangeAsync(admin, f.A);
            admin.Add(new TenantPermissionOverride { TenantId = f.A, UserId = f.Actor, Permission = TenantPermissions.SellerProfileManage, Value = TenantPermissionOverrideValue.Deny, UpdatedBy = f.Actor, UpdatedAt = DateTimeOffset.UtcNow }); await admin.SaveChangesAsync();
            await business.Database.OpenConnectionAsync();
            var pending = SellerProfileTransactions.BeginAsync(business, Permissions(business), f.A, f.Actor, true);
            try { await f.WaitForSession(((SqlConnection)business.Database.GetDbConnection()).ServerProcessId); }
            catch { await change.RollbackAsync(); await using var recovery = await pending; await recovery.RollbackAsync(); throw; }
            if (commit) { await change.CommitAsync(); await Assert.ThrowsAsync<TenantPermissionDeniedException>(() => pending); }
            else { await change.RollbackAsync(); await using var allowed = await pending; await allowed.RollbackAsync(); }
        }
        await using var check = f.Context(); Assert.Empty(await check.TenantSellerProfiles.ToArrayAsync());
    }
    [Theory, MemberData(nameof(Configurations))]
    public async Task ScopeCannotConvertReadAcquireInvoiceAfterProfileOrAdoptForeignTransaction(bool mars, bool rcsi)
    {
        await using var f = await Fixture.Create(mars, rcsi); await using var db = f.Context();
        await using (var foreign = await db.Database.BeginTransactionAsync())
            await Assert.ThrowsAsync<InvalidOperationException>(() => SellerProfileTransactions.BeginAsync(db, Permissions(db), f.A, f.Actor, true));
        await using (var read = await SellerProfileTransactions.BeginAsync(db, Permissions(db), f.A, f.Actor, false))
        {
            await Assert.ThrowsAsync<InvalidOperationException>(() => SellerProfileTransactions.VerifyAsync(db, f.A, f.Actor, true));
            await Assert.ThrowsAsync<InvalidOperationException>(() => SellerProfileTransactions.VerifyAsync(db, f.B, f.Actor, false));
            var invoice = xKsef.Domain.SalesInvoices.SalesInvoice.Create(f.A, new(), f.Actor, DateTimeOffset.UtcNow, new());
            await Assert.ThrowsAsync<InvalidOperationException>(() => new xKsef.Infrastructure.Persistence.Repositories.SalesInvoiceRepository(db).AddAsync(invoice, default));
        }
        await using var clean = f.Context(); Assert.Empty(await clean.TenantSellerProfiles.ToArrayAsync()); Assert.Empty(await clean.SalesInvoices.ToArrayAsync());
    }
    [Theory, MemberData(nameof(Configurations))]
    public async Task RoleMembershipAndDeactivationChangesUseCommittedAuthorizationUnderEverySqlConfiguration(bool mars, bool rcsi)
    {
        foreach (var kind in new[] { "role", "membership", "active" })
        {
            await using var f = await Fixture.Create(mars, rcsi);
            foreach (var commit in new[] { false, true })
            {
                await using var admin = f.Context(); await using var business = f.Context();
                await using var change = await TenantAuthorizationTransactions.BeginAuthorizationChangeAsync(admin, f.A);
                if (kind == "active") (await admin.Tenants.SingleAsync(x => x.Id == f.A)).IsActive = false;
                else { var member = await admin.UserTenants.SingleAsync(x => x.TenantId == f.A && x.UserId == f.Actor); if (kind == "role") member.Role = "User"; else admin.Remove(member); }
                await admin.SaveChangesAsync(); await business.Database.OpenConnectionAsync();
                var pending = SellerProfileTransactions.BeginAsync(business, Permissions(business), f.A, f.Actor, true);
                try { await f.WaitForSession(((SqlConnection)business.Database.GetDbConnection()).ServerProcessId); }
                catch { await change.RollbackAsync(); await using var recovery = await pending; await recovery.RollbackAsync(); throw; }
                if (commit) { await change.CommitAsync(); await Assert.ThrowsAsync<TenantPermissionDeniedException>(() => pending); }
                else { await change.RollbackAsync(); await using var allowed = await pending; await allowed.RollbackAsync(); }
            }
            await using var check = f.Context(); Assert.Empty(await check.TenantSellerProfiles.ToArrayAsync()); Assert.Equal("Missing", (await Repository(check).ReadAsync(f.B, f.Actor)).Status);
        }
    }
}
