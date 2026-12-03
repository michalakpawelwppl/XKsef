using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.DependencyInjection;
using xKsef.Domain.Tenants;
using xKsef.Infrastructure.Persistence;

namespace xKsef.Tests.Integration;

[Collection(LocalDbIntegrationCollection.Name)]
public sealed class SalesInvoicePersistenceMigrationTests
{
    private const string Previous = "20261128162009_AddSalesInvoiceSettlement";
    private static readonly DateTimeOffset Now = new(2026, 11, 29, 12, 0, 0, TimeSpan.Zero);

    private static async Task<(Guid Tenant, Guid Invoice, Guid Approval)> SeedLegacy(AppDbContext db, int status, string json = "{\"legacy\":true}", bool approval = true)
    {
        var tenant = Guid.NewGuid(); var tax = Guid.NewGuid(); var invoice = Guid.NewGuid(); var approved = Guid.NewGuid();
        await db.Database.ExecuteSqlInterpolatedAsync($"INSERT INTO TaxEntities(Id,Name,Nip) VALUES ({tax},{"Legacy"},{"8567346215"})");
        await SqlServerTestDatabase.ExecuteAuthorizationMaintenanceAsync(db, tenant, $"INSERT INTO Tenants(Id,Name,IsActive,TaxEntityId) VALUES ({tenant},{"Legacy"},{true},{tax})");
        await db.Database.ExecuteSqlInterpolatedAsync($"INSERT INTO SalesInvoices(Id,TenantId,Status,Kind,Currency,VatMethod,GlobalDiscountBasis,PdfLanguage,CreatedAt,UpdatedAt,CreatedBy,UpdatedBy,Revision,CalculationVersion,CalculationComplete,GlobalDiscountAmount) VALUES ({invoice},{tenant},{status},0,'PLN',0,0,0,{Now},{Now},'actor','actor',2,'sales-v3',0,0)");
        if (approval) await db.Database.ExecuteSqlInterpolatedAsync($"INSERT INTO SalesInvoiceApprovals(Id,TenantId,SalesInvoiceId,ApprovedBy,ApprovedAt,SourceRevision,ApprovedRevision,SnapshotJson) VALUES ({approved},{tenant},{invoice},'actor',{Now},1,2,{json})");
        return (tenant, invoice, approved);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    public async Task PreviousSchemaMigratesExplicitlyWithoutRewritingSnapshotsOrOtherData(int status)
    {
        await using var database = await SqlServerTestDatabase.CreateEmptyAsync(); await using var db = database.CreateContext();
        await db.GetService<IMigrator>().MigrateAsync(Previous);
        const string json = "{\"legacy\":true,\"unicode\":\"Żółć\"}";
        var ids = await SeedLegacy(db, status, json, status == 1);
        var userId = Guid.NewGuid().ToString(); db.Users.Add(new() { Id = userId, UserName = "Historical actor", NormalizedUserName = "HISTORICAL ACTOR" }); await db.SaveChangesAsync();
        await db.Database.MigrateAsync();
        var row = await db.SalesInvoices.SingleAsync(x => x.Id == ids.Invoice);
        Assert.Equal(status == 0 ? xKsef.Domain.SalesInvoices.DocumentStatus.Draft : xKsef.Domain.SalesInvoices.DocumentStatus.Approved, row.DocumentStatus);
        Assert.Equal(status == 0 ? (xKsef.Domain.SalesInvoices.KsefStatus?)null : xKsef.Domain.SalesInvoices.KsefStatus.Pending, row.KsefStatus);
        Assert.True(row.IsKsefRequired); Assert.Null(row.InvoiceIssueMode); Assert.Null(row.InvoiceNumber); Assert.Null(row.KsefNumber);
        Assert.Equal(status == 1 ? ids.Approval : (Guid?)null, row.CurrentApprovalId);
        if (status == 1) Assert.Equal(json, await db.Set<xKsef.Domain.SalesInvoices.SalesInvoiceApproval>().Where(x => x.Id == ids.Approval).Select(x => x.SnapshotJson).SingleAsync());
        Assert.True(await db.Tenants.Where(x => x.Id == ids.Tenant).Select(x => x.DefaultIsKsefRequired).SingleAsync());
        Assert.True(await db.Users.AnyAsync(x => x.Id == userId)); Assert.True(await db.TaxEntities.AnyAsync(x => x.Nip == "8567346215"));
        Assert.False(await db.Set<xKsef.Domain.SalesInvoices.History.SalesInvoiceBusinessEvent>().AnyAsync()); // No invented migration events.
        Assert.False(db.Database.HasPendingModelChanges());
    }

    [Theory]
    [InlineData(2)] [InlineData(3)] [InlineData(4)] [InlineData(5)]
    public async Task AmbiguousStatusFailsBeforeAnySchemaOrDataChange(int status)
    {
        await using var database = await SqlServerTestDatabase.CreateEmptyAsync(); await using var db = database.CreateContext();
        await db.GetService<IMigrator>().MigrateAsync(Previous);
        var ids = await SeedLegacy(db, status);
        var before = (await db.Database.GetAppliedMigrationsAsync()).ToArray();
        var error = await Assert.ThrowsAsync<SqlException>(() => db.Database.MigrateAsync());
        Assert.Equal(51031, error.Number); Assert.Contains(ids.Invoice.ToString(), error.Message, StringComparison.OrdinalIgnoreCase); Assert.Contains("UnsupportedLegacyStatus", error.Message);
        Assert.Equal(before, await db.Database.GetAppliedMigrationsAsync());
        Assert.Equal(0, await db.Database.SqlQueryRaw<int>("SELECT COUNT(*) AS Value FROM sys.columns WHERE object_id=OBJECT_ID('SalesInvoices') AND name='DocumentStatus'").SingleAsync());
        Assert.Equal(0, await db.Database.SqlQueryRaw<int>("SELECT COUNT(*) AS Value FROM sys.columns WHERE object_id=OBJECT_ID('Tenants') AND name='DefaultIsKsefRequired'").SingleAsync());
        Assert.Equal(status, await db.Database.SqlQuery<int>($"SELECT Status AS Value FROM SalesInvoices WHERE Id={ids.Invoice}").SingleAsync());
        Assert.Equal("{\"legacy\":true}", await db.Set<xKsef.Domain.SalesInvoices.SalesInvoiceApproval>().Where(x => x.Id == ids.Approval).Select(x => x.SnapshotJson).SingleAsync());
    }

    [Theory]
    [InlineData("ContraryKsefRequirementEvidence")]
    [InlineData("ApprovedRequiresOneApproval")]
    [InlineData("DraftHasApproval")]
    public async Task OtherAmbiguitiesAreDiagnosedAndRejectedWithoutPartialChanges(string reason)
    {
        await using var database = await SqlServerTestDatabase.CreateEmptyAsync(); await using var db = database.CreateContext();
        await db.GetService<IMigrator>().MigrateAsync(Previous);
        var ids = await SeedLegacy(db, reason == "DraftHasApproval" ? 0 : 1, reason == "ContraryKsefRequirementEvidence" ? "{\"Metadata\":{\"IsKsefRequired\":false}}" : "{}", reason != "ApprovedRequiresOneApproval");
        await using var connection = new SqlConnection(database.InstanceConnectionString); await connection.OpenAsync();
        var issues = await SalesInvoiceLegacyPreflightV1.InspectAsync(connection);
        Assert.Contains(issues, x => x.InvoiceId == ids.Invoice && x.TenantId == ids.Tenant && x.Reason == reason);
        var error = await Assert.ThrowsAsync<SqlException>(() => db.Database.MigrateAsync());
        Assert.Equal(51031, error.Number); Assert.Contains(reason, error.Message);
        Assert.Equal(0, await db.Database.SqlQueryRaw<int>("SELECT COUNT(*) AS Value FROM sys.tables WHERE name='SalesInvoiceBusinessEvents'").SingleAsync());
        Assert.Equal(1, await db.Database.SqlQuery<int>($"SELECT COUNT(*) AS Value FROM SalesInvoices WHERE Id={ids.Invoice}").SingleAsync());
    }

    [Fact]
    public async Task EmptyFullHistoryCanRollbackToPreviousSchemaWithoutResettingHistory()
    {
        await using var database = await SqlServerTestDatabase.CreateEmptyAsync(); await using var db = database.CreateContext();
        await db.Database.MigrateAsync(); Assert.False(db.Database.HasPendingModelChanges());
        await db.GetService<IMigrator>().MigrateAsync(Previous);
        Assert.Equal(Previous, (await db.Database.GetAppliedMigrationsAsync()).Last());
        Assert.Equal(1, await db.Database.SqlQueryRaw<int>("SELECT COUNT(*) AS Value FROM sys.columns WHERE object_id=OBJECT_ID('SalesInvoices') AND name='Status'").SingleAsync());
        await db.Database.MigrateAsync(); Assert.Empty(await db.Database.GetPendingMigrationsAsync());
    }

    [Theory]
    [InlineData(0)] [InlineData(1)] [InlineData(2)] [InlineData(3)]
    public async Task LegacyReservationsAreNotGuessedReleasedOrRenumbered(int state)
    {
        await using var database = await SqlServerTestDatabase.CreateEmptyAsync(); await using var db = database.CreateContext();
        await db.GetService<IMigrator>().MigrateAsync(Previous); var ids = await SeedLegacy(db, 1);
        var series = xKsef.Domain.InvoiceNumberSeries.InvoiceNumberSeries.Create(ids.Tenant, new("FV", "FV", "{prefix}/{number}/{year}", 6, xKsef.Domain.InvoiceNumberSeries.NumberSeriesResetMode.Yearly), "actor", Now);
        db.Add(series); await db.SaveChangesAsync();
        var counter = new xKsef.Domain.InvoiceNumberSeries.InvoiceNumberCounter(ids.Tenant, series.Id, 2026, 7, "actor", Now); counter.TakeNext("actor", Now);
        db.Add(counter); await db.SaveChangesAsync();
        var reservation = Guid.NewGuid(); var operation = Guid.NewGuid(); var resolved = state is 1 or 2;
        string? ksef = state == 1 ? "TEST-ONLY-KSEF" : null; string? evidence = resolved ? "TEST-ONLY-EVIDENCE" : null;
        DateTimeOffset? resolvedAt = resolved ? Now : null; string? resolvedBy = resolved ? "actor" : null;
        await db.Database.ExecuteSqlInterpolatedAsync($"INSERT INTO InvoiceNumberReservations(Id,TenantId,InvoiceId,ApprovalId,ApprovedRevision,InvoiceVersion,SeriesId,SeriesRevision,Period,NumericValue,FullNumber,NormalizedNumber,IssueDate,OperationId,State,HoldsNumber,CreatedBy,CreatedAt,Decision,EvidenceId,KsefNumber,ResolvedAt,ResolvedBy,ConfirmedAt) VALUES ({reservation},{ids.Tenant},{ids.Invoice},{ids.Approval},2,'AAAAAAAAAAA=',{series.Id},1,2026,7,'FV/7/2026','FV/7/2026',CONVERT(date,'2026-11-29'),{operation},{state},{state != 2},'actor',{Now},'test',{evidence},{ksef},{resolvedAt},{resolvedBy},{resolvedAt})");
        if (state == 1) await db.Database.ExecuteSqlInterpolatedAsync($"UPDATE SalesInvoices SET FinalNumberReservationId={reservation},InvoiceNumber='FV/7/2026',NormalizedInvoiceNumber='FV/7/2026',KsefNumber={ksef} WHERE Id={ids.Invoice}");
        var error = await Assert.ThrowsAsync<SqlException>(() => db.Database.MigrateAsync());
        Assert.Equal(51031, error.Number); Assert.Contains("IssuanceHistoryRequiresReconciliation", error.Message);
        Assert.Equal(8L, await db.Database.SqlQuery<long>($"SELECT NextValue AS Value FROM InvoiceNumberCounters WHERE TenantId={ids.Tenant} AND SeriesId={series.Id}").SingleAsync());
        Assert.Equal(state, await db.Database.SqlQuery<int>($"SELECT State AS Value FROM InvoiceNumberReservations WHERE Id={reservation}").SingleAsync());
        Assert.Equal(state != 2, await db.Database.SqlQuery<bool>($"SELECT HoldsNumber AS Value FROM InvoiceNumberReservations WHERE Id={reservation}").SingleAsync());
        if (state == 1) Assert.Equal(ksef, await db.Database.SqlQuery<string>($"SELECT KsefNumber AS Value FROM SalesInvoices WHERE Id={ids.Invoice}").SingleAsync());
    }

    [Fact]
    public async Task ApiDatabaseHistoryCheckAcceptsMatchingHistoryAndRejectsMissingAndUnknownMigrations()
    {
        await using var database = await SqlServerTestDatabase.CreateEmptyAsync(); await using var db = database.CreateContext();
        var services = new ServiceCollection(); services.AddLogging(); services.AddDbContext<AppDbContext>(x => x.UseSqlServer(database.InstanceConnectionString));
        await using var provider = services.BuildServiceProvider();
        await db.GetService<IMigrator>().MigrateAsync(Previous);
        var missing = await Assert.ThrowsAsync<InvalidOperationException>(() => provider.VerifyDatabaseMigrationsAsync());
        Assert.Contains("Brakujące", missing.Message); Assert.Equal(Previous, (await db.Database.GetAppliedMigrationsAsync()).Last());
        await db.Database.MigrateAsync(); await provider.VerifyDatabaseMigrationsAsync();
        await db.Database.ExecuteSqlRawAsync("INSERT INTO __EFMigrationsHistory(MigrationId,ProductVersion) VALUES ('99999999999999_Unknown','10.0.13')");
        var unknown = await Assert.ThrowsAsync<InvalidOperationException>(() => provider.VerifyDatabaseMigrationsAsync());
        Assert.Contains("99999999999999_Unknown", unknown.Message);
        Assert.Contains("99999999999999_Unknown", await db.Database.GetAppliedMigrationsAsync()); // No automatic rollback.
    }
}
