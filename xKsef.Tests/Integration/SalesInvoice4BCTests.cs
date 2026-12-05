using System.Net;
using System.Net.Http.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using xKsef.Application.SalesInvoices.Snapshots;
using xKsef.Application.Tenants;
using xKsef.Contracts.SalesInvoices;
using xKsef.Domain.SalesInvoices;
using xKsef.Infrastructure.Persistence;

namespace xKsef.Tests.Integration;

public sealed partial class BrowserAuthenticationTests
{
    [Theory]
    [InlineData(0, 0)][InlineData(0, 1)][InlineData(1, 0)][InlineData(1, 1)]
    [InlineData(2, 0)][InlineData(2, 1)][InlineData(3, 0)][InlineData(3, 1)]
    public async Task Stage4BCCurrencySurvivesSqlRecalculationApprovalReplayAndSnapshot(int method, int basis)
    {
        await using var f = await Fixture.CreateAsync(); var (tenant, browser, series) = await NumberingScenarioAsync(f);
        var source = IssuanceDraft() with { NumberSeriesId = series.Id, Currency = "EUR", VatMethod = method,
            Lines = [IssuanceDraft().Lines[0] with { Id = Guid.NewGuid(), Quantity = new(3m), UnitPrice = new(basis == 0 ? 10m : 12.3m), PriceBasis = basis, Discount = new(2, new(basis == 0 ? 1m : 1.23m)) }], ExchangeRates = [] };
        var partial = await CreateSalesAsync(browser, tenant, source);
        Assert.False(partial.CalculationComplete); Assert.Equal(27m, partial.Totals.Net!.Value.Value); Assert.Null(partial.Totals.VatPln);
        Assert.Null(Assert.Single(partial.LineResults).VatPln);
        using (var get = await browser.SendAsync(HttpMethod.Get, $"/api/sales-invoices/{partial.Id}", tenantId: tenant))
        {
            var stored = (await ReadSalesDocumentAsync(get.Content))!;
            Assert.Equal(partial.Totals, stored.Totals); Assert.Null(stored.LineResults[0].VatPln);
        }
        var complete = source with { ExchangeRates = [new() { Id = Guid.NewGuid(), Rate = new(432.1m), QuotedUnits = new(100m), RateDate = new(2026, 12, 3) }] };
        using var put = await browser.SendAsync(HttpMethod.Put, $"/api/sales-invoices/{partial.Id}", new UpdateSalesInvoiceRequest(partial.Version, complete), tenantId: tenant);
        Assert.True(put.IsSuccessStatusCode, await put.Content.ReadAsStringAsync()); var saved = (await ReadSalesDocumentAsync(put.Content))!;
        Assert.True(saved.CalculationComplete); Assert.Equal(26.83m, saved.Totals.VatPln!.Value.Value); Assert.Equal("sales-v4", saved.CalculationVersion);
        using var recalc = await browser.SendAsync(HttpMethod.Post, $"/api/sales-invoices/{saved.Id}/recalculate", new RecalculateSalesInvoiceRequest(saved.Version), tenantId: tenant);
        Assert.True(recalc.IsSuccessStatusCode, await recalc.Content.ReadAsStringAsync()); saved = (await ReadSalesDocumentAsync(recalc.Content))!;
        using (var scope = f.Scope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var sql = await db.SalesInvoices.AsNoTracking().Include(x => x.Lines).Include(x => x.TaxSummaries).SingleAsync(x => x.TenantId == tenant && x.Id == saved.Id);
            Assert.Equal(26.83m, sql.VatAmountPln); Assert.Null(sql.Lines.Single().VatAmountPln); Assert.Equal(26.83m, sql.TaxSummaries.Single().VatAmountPln);
        }
        // Changing the tax rate snapshot invalidates previous tax confirmations by design.
        var confirmed = saved.Draft with { Fa3 = saved.Draft.Fa3 with { Qualifications = SalesInvoiceSnapshotTestData.ConfirmedQualificationsDto() } };
        using var confirm = await browser.SendAsync(HttpMethod.Put, $"/api/sales-invoices/{saved.Id}", new UpdateSalesInvoiceRequest(saved.Version, confirmed), tenantId: tenant);
        Assert.True(confirm.IsSuccessStatusCode, await confirm.Content.ReadAsStringAsync()); saved = (await ReadSalesDocumentAsync(confirm.Content))!;
        var request = new ApproveSalesInvoiceRequest(saved.Version, saved.Revision, Guid.NewGuid());
        using var approve = await browser.SendAsync(HttpMethod.Post, $"/api/sales-invoices/{saved.Id}/approve", request, tenantId: tenant);
        Assert.True(approve.IsSuccessStatusCode, await approve.Content.ReadAsStringAsync());
        using var replay = await browser.SendAsync(HttpMethod.Post, $"/api/sales-invoices/{saved.Id}/approve", request, tenantId: tenant);
        Assert.True(replay.IsSuccessStatusCode, await replay.Content.ReadAsStringAsync());
        using (var scope = f.Scope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var approval = await db.Set<SalesInvoiceApproval>().SingleAsync(x => x.TenantId == tenant && x.SalesInvoiceId == saved.Id);
            var frozen = approval.SnapshotJson;
            var snapshot = scope.ServiceProvider.GetRequiredService<ISalesInvoiceApprovalSnapshotReader>().Read(approval);
            Assert.Equal("sales-v4", snapshot.CalculatorVersion); Assert.Null(snapshot.Calculations!.Lines![0].VatPln);
            Assert.Equal(26.83m, snapshot.Calculations.Totals!.VatPln!.Value.Value);
            Assert.Equal(frozen, approval.SnapshotJson);
        }
    }

    [Fact]
    public async Task Stage4BCConversionIsReadOnlyAndRequiresTenantAndEditPermission()
    {
        await using var f = await Fixture.CreateAsync(); var (tenant, browser, series) = await NumberingScenarioAsync(f);
        var source = IssuanceDraft() with { NumberSeriesId = series.Id };
        var created = await CreateSalesAsync(browser, tenant, source);
        var request = new ConvertSalesInvoicePriceRequest(created.Draft, created.Draft.Lines[0].Id, 1);
        using var converted = await browser.SendAsync(HttpMethod.Post, "/api/sales-invoices/convert-price", request, tenantId: tenant);
        Assert.True(converted.IsSuccessStatusCode, await converted.Content.ReadAsStringAsync());
        var response = await converted.Content.ReadFromJsonAsync<ConvertSalesInvoicePriceResponse>();
        Assert.True(response!.Succeeded); Assert.Equal(1, response.Line!.PriceBasis);
        using var missingDraft = await browser.SendAsync(HttpMethod.Post, "/api/sales-invoices/convert-price", new { Draft = (SalesInvoiceDraftDto?)null, request.LineId, TargetBasis = "Gross" }, tenantId: tenant);
        Assert.Equal(HttpStatusCode.BadRequest, missingDraft.StatusCode);
        using var get = await browser.SendAsync(HttpMethod.Get, $"/api/sales-invoices/{created.Id}", tenantId: tenant);
        var unchanged = (await ReadSalesDocumentAsync(get.Content))!; Assert.Equal(created.Version, unchanged.Version); Assert.Equal(0, unchanged.Draft.Lines[0].PriceBasis);
        using var foreign = await browser.SendAsync(HttpMethod.Post, "/api/sales-invoices/convert-price", request, tenantId: Guid.NewGuid());
        Assert.Equal(HttpStatusCode.Forbidden, foreign.StatusCode);
        await OverrideAsync(f, tenant, TenantPermissions.SalesInvoicesEditDraft, "Deny");
        using var denied = await browser.SendAsync(HttpMethod.Post, "/api/sales-invoices/convert-price", request, tenantId: tenant);
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
    }
}
