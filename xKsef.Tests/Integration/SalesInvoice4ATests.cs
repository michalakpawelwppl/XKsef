using System.Net;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.DependencyInjection;
using xKsef.Contracts.SalesInvoices;
using xKsef.Domain.SalesInvoices;
using xKsef.Infrastructure.Persistence;
using xKsef.Infrastructure.Persistence.Repositories;
using xKsef.Domain.Tenants;

namespace xKsef.Tests.Integration;

public sealed partial class BrowserAuthenticationTests
{
    [Theory]
    [InlineData(-1, 100, 0, 0)]
    [InlineData(1, -100, 0, 0)]
    [InlineData(1, 100, 0, 101)]
    [InlineData(1, 100, 1, 101)]
    [InlineData(1, 100, 2, 101.12345678)]
    public async Task Stage4ADraftBusinessErrorsRoundTripAndCannotBeApproved(decimal quantity, decimal price, int kind, decimal discount)
    {
        await using var f = await Fixture.CreateAsync(); var (tenant, browser, series) = await NumberingScenarioAsync(f);
        var source = IssuanceDraft() with { NumberSeriesId = series.Id, Lines = [new() { Id = Guid.NewGuid(), Description = "4A", Unit = "szt", Quantity = new(quantity), UnitPrice = new(price), Discount = new(kind, new(discount)) }] };
        var created = await CreateSalesAsync(browser, tenant, source);
        using var get = await browser.SendAsync(HttpMethod.Get, $"/api/sales-invoices/{created.Id}", tenantId: tenant);
        var saved = (await ReadSalesDocumentAsync(get.Content))!;
        Assert.False(saved.CalculationComplete); Assert.Null(saved.Totals.Gross); Assert.NotEmpty(saved.CalculationIssues!);
        Assert.Equal(source.Lines[0].Quantity, saved.Draft.Lines[0].Quantity); Assert.Equal(source.Lines[0].Discount, saved.Draft.Lines[0].Discount);
        using var approve = await browser.SendAsync(HttpMethod.Post, $"/api/sales-invoices/{created.Id}/approve", new ApproveSalesInvoiceRequest(saved.Version, saved.Revision), tenantId: tenant);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, approve.StatusCode);
        using var scope = f.Scope(); var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        Assert.False(await db.Set<SalesInvoiceApproval>().AnyAsync(x => x.TenantId == tenant && x.SalesInvoiceId == saved.Id));
    }

    [Fact]
    public async Task Stage4AGlobalFailurePersistsBeforeFlagAndPartialLineValues()
    {
        await using var f = await Fixture.CreateAsync(); var (tenant, browser, series) = await NumberingScenarioAsync(f);
        var source = IssuanceDraft() with { NumberSeriesId = series.Id, GlobalDiscount = new(0, new(101)) };
        var created = await CreateSalesAsync(browser, tenant, source);
        using var get = await browser.SendAsync(HttpMethod.Get, $"/api/sales-invoices/{created.Id}", tenantId: tenant);
        var saved = (await ReadSalesDocumentAsync(get.Content))!;
        Assert.True(saved.ResultsBeforeGlobalDiscount); Assert.False(saved.CalculationComplete); Assert.Null(saved.Totals.Gross);
        Assert.All(saved.LineResults, x => Assert.NotNull(x.Gross)); Assert.Equal(source.GlobalDiscount, saved.Draft.GlobalDiscount);
    }

    [Theory]
    [InlineData("currency", "VatPlnPending4B")]
    [InlineData("global", "GlobalDiscountPending4B")]
    public async Task Stage4ANotYetSupportedCalculationsCannotBeApproved(string change, string code)
    {
        await using var f = await Fixture.CreateAsync(); var (tenant, browser, series) = await NumberingScenarioAsync(f);
        var source = IssuanceDraft() with { NumberSeriesId = series.Id };
        source = change == "currency" ? source with { Currency = "EUR", ExchangeRates = [new() { Id = Guid.NewGuid(), Rate = new(4.123456789012m), RateDate = new(2026, 12, 3) }] } : source with { GlobalDiscount = new(0, new(10m)) };
        var created = await CreateSalesAsync(browser, tenant, source);
        Assert.False(created.CalculationComplete); Assert.Contains(created.CalculationIssues!, x => x.Code == code);
        using var approve = await browser.SendAsync(HttpMethod.Post, $"/api/sales-invoices/{created.Id}/approve", new ApproveSalesInvoiceRequest(created.Version, created.Revision), tenantId: tenant);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, approve.StatusCode);
        using var scope = f.Scope(); Assert.False(await scope.ServiceProvider.GetRequiredService<AppDbContext>().Set<SalesInvoiceApproval>().AnyAsync(x => x.TenantId == tenant));
    }

    [Theory]
    [InlineData("quantity")]
    [InlineData("price")]
    [InlineData("percent")]
    [InlineData("unitDiscount")]
    [InlineData("range")]
    [InlineData("kind")]
    [InlineData("globalUnit")]
    [InlineData("duplicate")]
    public async Task Stage4ATechnicalFailuresCannotPartiallyCreateOrUpdateDraft(string change)
    {
        await using var f = await Fixture.CreateAsync(); var (tenant, browser, series) = await NumberingScenarioAsync(f);
        var created = await CreateSalesAsync(browser, tenant, IssuanceDraft() with { NumberSeriesId = series.Id });
        var line = created.Draft.Lines[0];
        line = change switch
        {
            "quantity" => line with { Quantity = new(1.0000001m) },
            "price" => line with { UnitPrice = new(1.000000001m) },
            "percent" => line with { Discount = new(0, new(.00001m)) },
            "unitDiscount" => line with { Discount = new(2, new(1.000000001m)) },
            "range" => line with { UnitPrice = new(decimal.MaxValue) },
            "kind" => line with { Discount = new(0, new(1m)) },
            _ => line
        };
        var invalid = created.Draft with { Notes = "MUST NOT BE SAVED", Lines = change == "duplicate" ? [line, line] : [line], GlobalDiscount = change == "globalUnit" ? new(2, new(1m)) : null };
        var payload = System.Text.Json.JsonSerializer.SerializeToNode(invalid, new System.Text.Json.JsonSerializerOptions(System.Text.Json.JsonSerializerDefaults.Web))!;
        if (change == "kind") payload["lines"]![0]!["discount"]!["kind"] = "Unsupported";
        int eventCount;
        using (var scope = f.Scope()) eventCount = await scope.ServiceProvider.GetRequiredService<AppDbContext>().Set<xKsef.Domain.SalesInvoices.History.SalesInvoiceBusinessEvent>().CountAsync(x => x.TenantId == tenant);
        using var put = await browser.SendAsync(HttpMethod.Put, $"/api/sales-invoices/{created.Id}", new { version = created.Version, draft = payload }, tenantId: tenant);
        Assert.Equal(HttpStatusCode.BadRequest, put.StatusCode);
        using var post = await browser.SendAsync(HttpMethod.Post, "/api/sales-invoices", payload, tenantId: tenant);
        Assert.Equal(HttpStatusCode.BadRequest, post.StatusCode);
        using var get = await browser.SendAsync(HttpMethod.Get, $"/api/sales-invoices/{created.Id}", tenantId: tenant);
        var saved = (await ReadSalesDocumentAsync(get.Content))!;
        Assert.Equal(created.Version, saved.Version); Assert.Equal(created.Revision, saved.Revision); Assert.Equal(created.Draft.Notes, saved.Draft.Notes); Assert.Equal(created.LineResults, saved.LineResults);
        using var after = f.Scope(); var db = after.ServiceProvider.GetRequiredService<AppDbContext>();
        Assert.Equal(1, await db.SalesInvoices.CountAsync(x => x.TenantId == tenant));
        Assert.Equal(eventCount, await db.Set<xKsef.Domain.SalesInvoices.History.SalesInvoiceBusinessEvent>().CountAsync(x => x.TenantId == tenant));
    }
}

[Collection(LocalDbIntegrationCollection.Name)]
public sealed class SalesInvoice4AMigrationTests
{
    [Fact]
    public async Task DraftStateMigrationPreservesApprovedHistoryAndRefusesUnsafeDown()
    {
        await using var owned = await SqlServerTestDatabase.CreateEmptyAsync(); await using var db = owned.CreateContext();
        var migrator = db.GetService<IMigrator>();
        await migrator.MigrateAsync();
        var tenant = new Tenant { Name = "4A", TaxEntity = new() { Name = "4A", Nip = "8567346215" } };
        db.Tenants.Add(tenant); await db.SaveChangesAsync();
        var source = new SalesInvoiceDraft { Lines = [new() { Id = Guid.NewGuid(), Quantity = 1, UnitPrice = 100 }] };
        var invoice = SalesInvoice.Create(tenant.Id, source, "actor", DateTimeOffset.UtcNow, new());
        var repository = new SalesInvoiceRepository(db); await repository.AddAsync(invoice, default);
        invoice.Approve(invoice.Revision, "actor", DateTimeOffset.UtcNow, "{\"sentinel\":true}");
        await repository.SaveAsync(invoice, invoice.RowVersion.ToArray(), default);
        var snapshot = await db.Set<SalesInvoiceApproval>().AsNoTracking().Where(x => x.SalesInvoiceId == invoice.Id).Select(x => x.SnapshotJson).SingleAsync();
        const string previous = "20261201063612_AddSalesInvoicePermissionsAndCommands";
        db.ChangeTracker.Clear(); await migrator.MigrateAsync(previous);
        await db.Database.ExecuteSqlInterpolatedAsync($"UPDATE SalesInvoices SET CalculationVersion='sales-v3' WHERE Id={invoice.Id}");
        await migrator.MigrateAsync();
        Assert.Equal(snapshot, await db.Set<SalesInvoiceApproval>().AsNoTracking().Where(x => x.SalesInvoiceId == invoice.Id).Select(x => x.SnapshotJson).SingleAsync());
        var historical = await db.SalesInvoices.AsNoTracking().SingleAsync(x => x.Id == invoice.Id);
        Assert.Equal("sales-v3", historical.CalculationVersion); Assert.True(historical.CalculationComplete); Assert.Empty(historical.CalculationIssues); Assert.False(historical.ResultsBeforeGlobalDiscount);
        var invalid = SalesInvoice.Create(tenant.Id, source with { Lines = [source.Lines[0] with { Id = Guid.NewGuid(), Quantity = -1 }] }, "actor", DateTimeOffset.UtcNow, new());
        await repository.AddAsync(invalid, default);
        await Assert.ThrowsAsync<Microsoft.Data.SqlClient.SqlException>(() => migrator.MigrateAsync(previous));
        Assert.False(db.Database.HasPendingModelChanges());
        var checks = await db.Database.SqlQuery<int>($"SELECT COUNT(*) AS Value FROM sys.check_constraints WHERE name='CK_SalesInvoiceLines_Inputs'").SingleAsync();
        Assert.Equal(0, checks);
        var columns = await db.Database.SqlQuery<int>($"SELECT COUNT(*) AS Value FROM sys.columns WHERE object_id=OBJECT_ID('SalesInvoices') AND name IN ('CalculationIssues','ResultsBeforeGlobalDiscount')").SingleAsync();
        Assert.Equal(2, columns);
    }
}
