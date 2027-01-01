using System.Net;
using System.Net.Http.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using xKsef.Contracts.SalesInvoices;
using xKsef.Application.Tenants;
using xKsef.Domain.SalesInvoices;
using xKsef.Infrastructure.Persistence;

namespace xKsef.Tests.Integration;

public sealed partial class BrowserAuthenticationTests
{
    [Fact]
    public async Task Stage4CFirstSavePreservesLocalBuyerSnapshotAndCatalog()
    {
        await using var f = await Fixture.CreateAsync(); var (tenant, browser, series) = await NumberingScenarioAsync(f);
        Guid contractor;
        using (var scope = f.Scope()) contractor = await scope.ServiceProvider.GetRequiredService<xKsef.Application.Contractors.IContractorService>().CreateAsync(tenant, new() { FullName = "Kartoteka", ShortName = "K", Nip = "8567346215" });
        var source = IssuanceDraft() with { NumberSeriesId = series.Id, Buyer = new() { SourceContractorId = contractor, Name = "Lokalna nazwa", IdentifierKind = 0, Identifier = "8567346215", Address = new("PL", "Lokalny adres") } };
        var saved = await CreateSalesAsync(browser, tenant, source);
        Assert.Equal("Lokalna nazwa", saved.Draft.Buyer!.Name); Assert.Equal("Lokalny adres", saved.Draft.Buyer.Address!.Line1); Assert.Equal(contractor, saved.Draft.Buyer.SourceContractorId);
        using var check = f.Scope(); var original = await check.ServiceProvider.GetRequiredService<xKsef.Application.Contractors.IContractorService>().GetByIdAsync(tenant, contractor);
        Assert.Equal("Kartoteka", original!.ContractorData.FullName);
    }

    [Fact]
    public async Task Stage4CPreviewRejectsMissingCsrfAndInvalidStructure()
    {
        await using var f = await Fixture.CreateAsync(); var (tenant, browser, _) = await NumberingScenarioAsync(f);
        browser.Token = null;
        using var csrf = await browser.SendAsync(HttpMethod.Post, "/api/sales-invoices/preview", new PreviewSalesInvoiceRequest(IssuanceDraft()), tenantId: tenant); Assert.Equal(HttpStatusCode.BadRequest, csrf.StatusCode);
        await browser.CsrfAsync();
        using var invalid = await browser.SendAsync(HttpMethod.Post, "/api/sales-invoices/preview", new { draft = (object?)null }, tenantId: tenant); Assert.Equal(HttpStatusCode.BadRequest, invalid.StatusCode);
    }

    [Theory]
    [InlineData(0)][InlineData(1)][InlineData(2)]
    public async Task Stage4CNullDiscountSurvivesApiSqlAndRetry(int kind)
    {
        await using var f = await Fixture.CreateAsync(); var (tenant, browser, series) = await NumberingScenarioAsync(f);
        var source = IssuanceDraft() with { NumberSeriesId = series.Id, Lines = [IssuanceDraft().Lines[0] with { Id = Guid.NewGuid(), Discount = new(kind, null) }] };
        var request = new CreateSalesInvoiceRequest(Guid.NewGuid(), Guid.NewGuid(), source);
        using var created = await browser.SendAsync(HttpMethod.Post, "/api/sales-invoices", request, tenantId: tenant);
        Assert.True(created.IsSuccessStatusCode, await created.Content.ReadAsStringAsync());
        var saved = (await ReadSalesDocumentAsync(created.Content))!; Assert.False(saved.CalculationComplete); Assert.Null(saved.Draft.Lines[0].Discount!.Value);
        using var retry = await browser.SendAsync(HttpMethod.Post, "/api/sales-invoices", request, tenantId: tenant); Assert.True(retry.IsSuccessStatusCode);
        using var get = await browser.SendAsync(HttpMethod.Get, $"/api/sales-invoices/{saved.Id}", tenantId: tenant);
        var reloaded = (await ReadSalesDocumentAsync(get.Content))!; Assert.Null(reloaded.Draft.Lines[0].Discount!.Value); Assert.Null(reloaded.LineResults[0].Gross);
        using var scope = f.Scope(); var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var sql = await db.SalesInvoices.Include(x => x.Lines).SingleAsync(x => x.Id == saved.Id); Assert.Null(sql.Lines[0].Discount!.Value);
        using var approve = await browser.SendAsync(HttpMethod.Post, $"/api/sales-invoices/{saved.Id}/approve", new ApproveSalesInvoiceRequest(saved.Version, saved.Revision, Guid.NewGuid()), tenantId: tenant);
        Assert.False(approve.IsSuccessStatusCode);
    }

    [Fact]
    public async Task Stage4CPreviewReturnsB2GroupsWithoutFxAndNeverWrites()
    {
        await using var f = await Fixture.CreateAsync(); var (tenant, browser, series) = await NumberingScenarioAsync(f);
        var source = IssuanceDraft() with { NumberSeriesId = series.Id, Currency = "EUR", VatMethod = 2, Lines = Enumerable.Range(0,3).Select(_ => IssuanceDraft().Lines[0] with { Id = Guid.NewGuid(), Quantity = new(1m), UnitPrice = new(.024m) }).ToArray() };
        int before;
        using (var scope = f.Scope()) before = await scope.ServiceProvider.GetRequiredService<AppDbContext>().SalesInvoices.CountAsync();
        using var response = await browser.SendAsync(HttpMethod.Post, "/api/sales-invoices/preview", new PreviewSalesInvoiceRequest(source), tenantId: tenant);
        Assert.True(response.IsSuccessStatusCode, await response.Content.ReadAsStringAsync());
        var result = (await response.Content.ReadFromJsonAsync<PreviewSalesInvoiceResponse>())!;
        Assert.False(result.IsComplete); Assert.Equal(.07m, result.Totals.Net!.Value.Value); Assert.Equal(.02m, result.Totals.Vat!.Value.Value); Assert.Equal(.09m, result.Totals.Gross!.Value.Value);
        Assert.Null(result.Totals.VatPln); Assert.Null(Assert.Single(result.TaxSummaries).VatPln); Assert.Equal(.06m, result.Lines.Sum(x => x.Gross!.Value.Value));
        using (var scope = f.Scope()) Assert.Equal(before, await scope.ServiceProvider.GetRequiredService<AppDbContext>().SalesInvoices.CountAsync());
        using var foreign = await browser.SendAsync(HttpMethod.Post, "/api/sales-invoices/preview", new PreviewSalesInvoiceRequest(source), tenantId: Guid.NewGuid()); Assert.Equal(HttpStatusCode.Forbidden, foreign.StatusCode);
        await OverrideAsync(f, tenant, TenantPermissions.SalesInvoicesEditDraft, "Deny");
        using var denied = await browser.SendAsync(HttpMethod.Post, "/api/sales-invoices/preview", new PreviewSalesInvoiceRequest(source), tenantId: tenant); Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
    }

    [Fact]
    public async Task Stage4CFormOptionsDoesNotRequireSeriesAdministration()
    {
        await using var f = await Fixture.CreateAsync(); var (tenant, browser, series) = await NumberingScenarioAsync(f);
        using var profile = await browser.SendAsync(HttpMethod.Put, "/api/tenant/seller-profile", new { expectedVersion = (string?)null, data = new { name = "Seller without series administration" } }, tenantId: tenant);
        Assert.Equal(HttpStatusCode.OK, profile.StatusCode);
        await OverrideAsync(f, tenant, TenantPermissions.InvoiceNumberSeriesManage, "Deny");
        using var response = await browser.SendAsync(HttpMethod.Get, "/api/sales-invoices/form-options", tenantId: tenant);
        Assert.True(response.IsSuccessStatusCode, await response.Content.ReadAsStringAsync()); var options = (await response.Content.ReadFromJsonAsync<SalesInvoiceFormOptionsDto>())!;
        Assert.Contains(options.Series, x => x.Id == series.Id); Assert.Equal(135, options.Currencies.Count); Assert.NotNull(options.Seller.Name);
        Assert.Equal("Seller without series administration", options.Seller.Name); Assert.Equal("Present", options.SellerSource!.Status);
        using var administration = await browser.SendAsync(HttpMethod.Get, "/api/invoice-number-series", tenantId: tenant); Assert.Equal(HttpStatusCode.Forbidden, administration.StatusCode);
    }
}
