using System.Data.Common;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using xKsef.Domain.ReferenceData;
using xKsef.Infrastructure.Persistence;
using xKsef.Infrastructure.ReferenceData;

namespace xKsef.Tests.Integration;

[Collection(LocalDbIntegrationCollection.Name)]
public sealed class ReferenceCatalogSqlTests
{
    [Fact]
    public async Task ActualTechnicalReleasePublishesOnIsolatedDatabaseWithoutSyntheticApproval()
    {
        var p = BundledReferenceCatalog.Read(); p.Validate();
        await using var database = await SqlServerTestDatabase.CreateEmptyAsync(); await using var db = database.CreateContext(); await db.Database.MigrateAsync();
        Assert.True(await new ReferenceCatalogPublisher(db).PublishAsync(p)); Assert.False(await new ReferenceCatalogPublisher(db).PublishAsync(p));
        var stored = (await new SqlReferenceCatalog(db).ReadAsync())!; stored.Validate();
        Assert.Equal(p.ContentHash(), stored.ContentHash()); Assert.Equal(14, stored.VatRates.Count);
    }
    [Fact]
    public async Task PublicationRetryConflictHistoryAndDowngradeAreSafe()
    {
        await using var database = await SqlServerTestDatabase.CreateEmptyAsync(); await using var db = database.CreateContext(); await db.Database.MigrateAsync();
        Assert.False(db.Database.HasPendingModelChanges()); Assert.Null(await new SqlReferenceCatalog(db).ReadAsync());
        var p = StorageTestPackage(); var writer = new ReferenceCatalogPublisher(db);
        Assert.True(await writer.PublishAsync(p)); Assert.False(await writer.PublishAsync(p));
        var read = (await new SqlReferenceCatalog(db).ReadAsync())!; Assert.Equal(p.ContentHash(), read.ContentHash());
        var changed = p with { VatRates = [p.VatRates[0] with { Description = "New description" }, ..p.VatRates.Skip(1)] };
        Assert.Equal("PublicationIdentityConflict", (await Assert.ThrowsAsync<ReferenceCatalogException>(() => writer.PublishAsync(changed))).Code);
        Assert.True(await writer.PublishAsync(changed with { Version = "next", Sequence = p.Sequence + 1 }));
        Assert.False(await writer.PublishAsync(p)); Assert.Equal("next", (await new SqlReferenceCatalog(db).ReadAsync())!.Version);
        Assert.Equal(2, await db.Set<ReferencePublication>().CountAsync()); Assert.Equal(p.VatRates.Count * 2, await db.Set<ReferenceVatRow>().CountAsync());
        Assert.Equal("PublicationSequenceConflict", (await Assert.ThrowsAsync<ReferenceCatalogException>(() => writer.PublishAsync(p with { Version = "older" }))).Code);
        await db.GetService<IMigrator>().MigrateAsync("20261213090000_SealPublishedReferenceCatalogs"); // Empty preference/snapshot columns may be removed; published catalog protection remains.
        var migrations = (await db.Database.GetAppliedMigrationsAsync()).ToArray();
        var error = await Assert.ThrowsAsync<SqlException>(() => db.GetService<IMigrator>().MigrateAsync("20261212100132_AddCentralReferenceCatalog")); Assert.Equal(51066, error.Number);
        Assert.Equal(migrations, await db.Database.GetAppliedMigrationsAsync());
        Assert.Equal("next", (await new SqlReferenceCatalog(db).ReadAsync())!.Version);
    }

    [Theory]
    [InlineData("ReferencePublications")][InlineData("ReferenceVatRates")][InlineData("ReferenceExemptionBases")][InlineData("ReferenceCurrencies")]
    public async Task PublishedRowsCannotBeModifiedOrRemoved(string table)
    {
        await using var database = await SqlServerTestDatabase.CreateEmptyAsync(); await using var db = database.CreateContext(); await db.Database.MigrateAsync();
        await new ReferenceCatalogPublisher(db).PublishAsync(StorageTestPackage());
        // Table is a theory literal, never an API/user input.
        var sql = table switch { "ReferencePublications" => "DELETE FROM ReferencePublications", "ReferenceVatRates" => "DELETE FROM ReferenceVatRates", "ReferenceExemptionBases" => "DELETE FROM ReferenceExemptionBases", "ReferenceCurrencies" => "DELETE FROM ReferenceCurrencies", _ => throw new ArgumentException("Unknown table") };
        var error = await Assert.ThrowsAsync<SqlException>(() => db.Database.ExecuteSqlRawAsync(sql));
        Assert.Contains(error.Number, new[] { 51065, 547 });
        Assert.NotNull(await new SqlReferenceCatalog(db).ReadAsync());
    }

    [Fact]
    public async Task FailedPublicationRollsBackEveryTableAndHead()
    {
        await using var database = await SqlServerTestDatabase.CreateEmptyAsync(); await using var db = database.CreateContext(); await db.Database.MigrateAsync();
        var p = StorageTestPackage(); await new ReferenceCatalogPublisher(db).PublishAsync(p);
        var failure = new PublicationProbe { Fail = true };
        await using (var broken = Context(database, failure))
            await Assert.ThrowsAsync<InvalidOperationException>(() => new ReferenceCatalogPublisher(broken).PublishAsync(p with { Sequence = p.Sequence + 1, Version = "failed" }));
        Assert.Equal(p.ContentHash(), (await new SqlReferenceCatalog(db).ReadAsync())!.ContentHash());
        Assert.Equal(1, await db.Set<ReferencePublication>().CountAsync());
        Assert.Equal(p.VatRates.Count, await db.Set<ReferenceVatRow>().CountAsync());
        Assert.Equal(p.Exemptions.Count, await db.Set<ReferenceExemptionRow>().CountAsync());
        Assert.Equal(p.Currencies.Count, await db.Set<ReferenceCurrencyRow>().CountAsync());
    }

    [Fact]
    public async Task ConcurrentPublishersSerializeAndReaderGetsOneWholeEdition()
    {
        await using var database = await SqlServerTestDatabase.CreateEmptyAsync(); await using var setup = database.CreateContext(); await setup.Database.MigrateAsync();
        var p = StorageTestPackage(); await new ReferenceCatalogPublisher(setup).PublishAsync(p);
        var probe = new PublicationProbe { Hold = true };
        await using var first = Context(database, probe); await using var second = database.CreateContext(); await using var reader = database.CreateContext();
        var next = p with { Sequence = p.Sequence + 1, Version = "concurrent" };
        var a = new ReferenceCatalogPublisher(first).PublishAsync(next);
        await probe.Entered.Task.WaitAsync(TimeSpan.FromSeconds(15));
        try
        {
            // Prove the actual SQL exclusion while the writer is inside its transaction.
            await using var connection = new SqlConnection(database.InstanceConnectionString); await connection.OpenAsync();
            await using var tx = (SqlTransaction)await connection.BeginTransactionAsync();
            await using var check = new SqlCommand("DECLARE @r int; EXEC @r=sys.sp_getapplock @Resource=@resource,@LockMode='Shared',@LockOwner='Transaction',@LockTimeout=0; SELECT @r;", connection, tx);
            check.Parameters.AddWithValue("@resource", ReferenceCatalogTransactions.Resource); Assert.Equal(-1, Convert.ToInt32(await check.ExecuteScalarAsync()));
            var b = new ReferenceCatalogPublisher(second).PublishAsync(next);
            await reader.Database.OpenConnectionAsync();
            await using var session = reader.Database.GetDbConnection().CreateCommand(); session.CommandText = "SELECT @@SPID";
            var readerSession = Convert.ToInt32(await session.ExecuteScalarAsync());
            var r = new SqlReferenceCatalog(reader).ReadAsync();
            using (var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(10)))
            {
                await using var observe = new SqlCommand("SELECT COUNT(*) FROM sys.dm_exec_requests WHERE session_id=@session AND wait_type LIKE 'LCK[_]M[_]%'", connection, tx);
                observe.Parameters.AddWithValue("@session", readerSession);
                while (Convert.ToInt32(await observe.ExecuteScalarAsync(timeout.Token)) == 0) await Task.Delay(20, timeout.Token);
            }
            probe.Release.TrySetResult();
            Assert.True(await a.WaitAsync(TimeSpan.FromSeconds(20))); Assert.False(await b.WaitAsync(TimeSpan.FromSeconds(20)));
            Assert.Equal(next.ContentHash(), (await r.WaitAsync(TimeSpan.FromSeconds(20)))!.ContentHash());
        }
        finally { probe.Release.TrySetResult(); await a; }
    }

    [Fact]
    public async Task CancellationAfterPartialInsertLeavesNoPublicationAndAllowsRetry()
    {
        await using var database = await SqlServerTestDatabase.CreateEmptyAsync(); await using var db = database.CreateContext(); await db.Database.MigrateAsync();
        var probe = new PublicationProbe { Hold = true }; var p = StorageTestPackage();
        using var cancellation = new CancellationTokenSource();
        await using (var writer = Context(database, probe))
        {
            var pending = new ReferenceCatalogPublisher(writer).PublishAsync(p, cancellation.Token);
            await probe.Entered.Task.WaitAsync(TimeSpan.FromSeconds(15)); cancellation.Cancel();
            await Assert.ThrowsAnyAsync<OperationCanceledException>(() => pending);
        }
        Assert.Null(await new SqlReferenceCatalog(db).ReadAsync()); Assert.Empty(await db.Set<ReferencePublication>().ToArrayAsync());
        Assert.Empty(await db.Set<ReferenceVatRow>().ToArrayAsync()); Assert.True(await new ReferenceCatalogPublisher(db).PublishAsync(p));
    }

    [Fact]
    public async Task EditionsRetainTheirOwnMetadata()
    {
        await using var database = await SqlServerTestDatabase.CreateEmptyAsync(); await using var db = database.CreateContext(); await db.Database.MigrateAsync();
        var p = StorageTestPackage(); await new ReferenceCatalogPublisher(db).PublishAsync(p);
        var next = p with { Sequence = p.Sequence + 1, Version = "next-metadata", VatRates = p.VatRates.Select(v => v.Code == "23" ? v with { Description = "New presentation" } : v).ToArray() };
        await new ReferenceCatalogPublisher(db).PublishAsync(next);
        Assert.Equal("New presentation", (await new SqlReferenceCatalog(db).ReadAsync())!.VatRates.Single(v => v.Code == "23").Description);
        Assert.Equal(p.VatRates.Count, await db.Set<ReferenceVatRow>().CountAsync(x => x.Publication == p.Sequence));
    }

    [Fact]
    public async Task AdditiveMigrationPreservesExistingInvoiceBytesAndDoesNotPublish()
    {
        await using var database = await SqlServerTestDatabase.CreateEmptyAsync(); await using var db = database.CreateContext();
        await db.Database.MigrateAsync(); // Current EF inserts need the current nullable snapshot columns.
        var tenant = new xKsef.Domain.Tenants.Tenant { Name = "5A", TaxEntity = new() { Name = "5A", Nip = "8567346215" } }; db.Add(tenant); await db.SaveChangesAsync();
        var invoice = xKsef.Domain.SalesInvoices.SalesInvoice.Create(tenant.Id, new(), "test", DateTimeOffset.UtcNow, new()); db.Add(invoice); await db.SaveChangesAsync();
        var version = invoice.RowVersion.ToArray(); var currency = invoice.Currency;
        db.ChangeTracker.Clear(); await db.GetService<IMigrator>().MigrateAsync("20261203202341_AddSalesInvoiceDraftCalculationState");
        await db.Database.MigrateAsync(); db.ChangeTracker.Clear();
        var current = await db.SalesInvoices.SingleAsync(x => x.Id == invoice.Id); Assert.Equal(version, current.RowVersion); Assert.Equal(currency, current.Currency);
        Assert.Null(await new SqlReferenceCatalog(db).ReadAsync()); Assert.False(db.Database.HasPendingModelChanges());
    }

    [Fact]
    public async Task PublicationRefusesCallerTransactionAndUnrelatedPendingChanges()
    {
        await using var database = await SqlServerTestDatabase.CreateEmptyAsync(); await using var db = database.CreateContext(); await db.Database.MigrateAsync();
        var p = StorageTestPackage();
        await using (var tx = await db.Database.BeginTransactionAsync()) await Assert.ThrowsAsync<InvalidOperationException>(() => new ReferenceCatalogPublisher(db).PublishAsync(p));
        db.Add(new xKsef.Domain.Tenants.Tenant { Name = "pending", TaxEntity = new() { Name = "pending", Nip = "8567346215" } });
        await Assert.ThrowsAsync<InvalidOperationException>(() => new ReferenceCatalogPublisher(db).PublishAsync(p));
    }


    [Theory]
    [InlineData("ReferencePublications", "INSERT")][InlineData("ReferencePublications", "UPDATE")][InlineData("ReferencePublications", "DELETE")]
    [InlineData("ReferenceVatRates", "INSERT")][InlineData("ReferenceVatRates", "UPDATE")][InlineData("ReferenceVatRates", "DELETE")]
    [InlineData("ReferenceExemptionBases", "INSERT")][InlineData("ReferenceExemptionBases", "UPDATE")][InlineData("ReferenceExemptionBases", "DELETE")]
    [InlineData("ReferenceCurrencies", "INSERT")][InlineData("ReferenceCurrencies", "UPDATE")][InlineData("ReferenceCurrencies", "DELETE")]
    public async Task CompletedEditionRejectsEveryWriteEvenUnderThePublicationLock(string table, string operation)
    {
        await using var database = await SqlServerTestDatabase.CreateEmptyAsync(); await using var db = database.CreateContext(); await db.Database.MigrateAsync();
        var p = StorageTestPackage(); await new ReferenceCatalogPublisher(db).PublishAsync(p);
        await using (var tx = await db.Database.BeginTransactionAsync())
        {
            await ReferenceCatalogTransactions.LockAsync(db, "Exclusive", default);
            var key = table == "ReferencePublications" ? "Sequence" : "Publication";
            var column = table == "ReferencePublications" ? "Hash" : "DefinitionJson";
            var sql = operation == "INSERT" ? table == "ReferencePublications"
                ? "INSERT INTO ReferencePublications ([Sequence],[Version],[Hash],[ManifestJson]) SELECT 1,'audit-old',Hash,ManifestJson FROM ReferencePublications WHERE Sequence=2"
                : $"INSERT INTO [{table}] ([Publication],[Id],[DefinitionJson]) SELECT TOP(1) 2,'audit-extra',DefinitionJson FROM [{table}] WHERE Publication=2"
                : operation == "UPDATE" ? $"UPDATE [{table}] SET [{column}]=[{column}] WHERE [{key}]=2" : $"DELETE FROM [{table}] WHERE [{key}]=2";
            var error = await Assert.ThrowsAsync<SqlException>(() => db.Database.ExecuteSqlRawAsync(sql));
            Assert.Contains(error.Number, new[] { 51065, 51067, 547 });
        }
        Assert.Equal(p.ContentHash(), (await new SqlReferenceCatalog(db).ReadAsync())!.ContentHash());
        Assert.True(await new ReferenceCatalogPublisher(db).PublishAsync(p with { Sequence = 3, Version = "next-after-rejection" }));
    }

    [Fact]
    public async Task InvalidTechnicalPackageIsRejectedBeforeOpeningSql()
    {
        await using var db = new AppDbContext(new DbContextOptionsBuilder<AppDbContext>().UseSqlServer("Server=offline.invalid;Database=NoConnection;Integrated Security=true;Connect Timeout=1").Options);
        await Assert.ThrowsAsync<ReferenceCatalogException>(() => new ReferenceCatalogPublisher(db).PublishAsync(BundledReferenceCatalog.Read() with { VatRates = [] }));
    }

    // Isolated storage fixture; no tax-law attestation exists.
    private static ReferenceCatalogPackage StorageTestPackage() => BundledReferenceCatalog.Read() with { Version = "storage-test-catalog" };
    private static AppDbContext Context(SqlServerTestDatabase database, PublicationProbe probe) => new(new DbContextOptionsBuilder<AppDbContext>().UseSqlServer(database.InstanceConnectionString).AddInterceptors(probe).Options);
    private sealed class PublicationProbe : DbCommandInterceptor
    {
        public bool Fail { get; init; } public bool Hold { get; init; }
        public TaskCompletionSource Entered { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);
        public TaskCompletionSource Release { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);
        public override async ValueTask<int> NonQueryExecutedAsync(DbCommand command, CommandExecutedEventData data, int result, CancellationToken ct = default)
        {
            if (command.CommandText.StartsWith("INSERT INTO ReferenceExemptionBases", StringComparison.Ordinal))
            {
                if (Fail) throw new InvalidOperationException("Injected publication failure after SQL write.");
                if (Hold && Entered.TrySetResult()) await Release.Task.WaitAsync(ct);
            }
            return result;
        }
    }
}
