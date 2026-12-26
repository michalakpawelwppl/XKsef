using System.Net;
using System.Net.Http.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using xKsef.Application.Tenants;
using xKsef.Contracts.Products;
using xKsef.Contracts.SalesInvoices;
using xKsef.Domain.SalesInvoices;
using xKsef.Infrastructure.Persistence;

namespace xKsef.Tests.Integration;

public sealed partial class BrowserAuthenticationTests
{
    [Theory] [InlineData("PLN", true)] [InlineData("EUR", false)]
    public async Task Stage6DCompareIsReadOnlyAndDistinguishesZeroMissingAndUnavailable(string currency, bool hasEntry)
    {
        await using var f = await Fixture.CreateAsync(); var (tenant, browser, _) = await NumberingScenarioAsync(f);
        var product = await Product6B(browser, tenant);
        using var update = await browser.SendAsync(HttpMethod.Put, $"/api/products/{product.Current.Id}", new ProductWriteRequest(product.Current.Id, product.Current.Data, [new("PLN", new(0), "Net")], product.Current.Version), tenantId: tenant);
        Assert.True(update.IsSuccessStatusCode); var current = (await update.Content.ReadFromJsonAsync<ProductResult>())!.Current;
        var selection = await Resolve6B(browser, tenant, new(current, false), new() { Id = Guid.NewGuid() });
        var invoice = await CreateSalesAsync(browser, tenant, Selected6B(selection)); var unknown = Guid.NewGuid();
        using var response = await browser.SendAsync(HttpMethod.Post, "/api/sales-invoices/product-sources/compare", new CompareProductSourcesRequest(invoice.Id, invoice.Version, currency, [current.Id, unknown]), tenantId: tenant);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode); Assert.True(response.Headers.CacheControl?.NoStore);
        var result = (await response.Content.ReadFromJsonAsync<CompareProductSourcesResponse>())!;
        Assert.Equal(tenant, result.Context.TenantId); Assert.Equal(invoice.Version, result.Context.InvoiceVersion); Assert.Equal(currency, result.Context.Currency);
        var known = result.Items.Single(i => i.ProductId == current.Id); Assert.Equal("Active", known.Status); Assert.Equal(hasEntry, known.Source!.Price.Value.HasEntry);
        Assert.Equal(hasEntry ? 0m : null, known.Source.Price.Value.Amount?.Value); Assert.Equal("Unavailable", result.Items.Single(i => i.ProductId == unknown).Status);
        using var get = await browser.SendAsync(HttpMethod.Get, $"/api/sales-invoices/{invoice.Id}", tenantId: tenant);
        var after = (await get.Content.ReadFromJsonAsync<SalesInvoiceDto>())!; Assert.Equal(invoice.Version, after.Version); Assert.Equal(invoice.Draft.Lines[0].ProductSourceSnapshot, after.Draft.Lines[0].ProductSourceSnapshot);
        using var scope = f.Scope(); var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        Assert.Equal(invoice.Draft.Lines[0].SourceProductId, (await db.Set<SalesInvoiceLine>().AsNoTracking().SingleAsync(l => l.Id == invoice.Draft.Lines[0].Id)).SourceProductId);
    }

    [Fact]
    public async Task Stage6DCompareShowsInactiveButRefreshStillRejectsIt()
    {
        await using var f = await Fixture.CreateAsync(); var (tenant, browser, _) = await NumberingScenarioAsync(f); var product = await Product6B(browser, tenant);
        var selected = await Resolve6B(browser, tenant, product, new() { Id = Guid.NewGuid() }); var invoice = await CreateSalesAsync(browser, tenant, Selected6B(selected));
        using var inactive = await browser.SendAsync(HttpMethod.Put, $"/api/products/{product.Current.Id}/active-status", new ProductActiveRequest(false, product.Current.Version), tenantId: tenant); Assert.True(inactive.IsSuccessStatusCode);
        var changed = (await inactive.Content.ReadFromJsonAsync<ProductDto>())!;
        using var comparison = await browser.SendAsync(HttpMethod.Post, "/api/sales-invoices/product-sources/compare", new CompareProductSourcesRequest(invoice.Id, invoice.Version, "PLN", [changed.Id]), tenantId: tenant);
        Assert.Equal("Inactive", (await comparison.Content.ReadFromJsonAsync<CompareProductSourcesResponse>())!.Items[0].Status);
        using var resolve = await browser.SendAsync(HttpMethod.Post, "/api/sales-invoices/product-selections/resolve", new ResolveProductSelectionsRequest(invoice.Id, invoice.Version, "PLN", [new(invoice.Draft.Lines[0].Id, changed.Id, changed.Version, "Refresh", ["Name"], invoice.Draft.Lines[0])]), tenantId: tenant);
        Assert.Equal(HttpStatusCode.Conflict, resolve.StatusCode);
        var saved = await Save6B(browser, tenant, invoice, invoice.Draft with { Notes = "Still editable" }); Assert.Equal(invoice.Draft.Lines[0].ProductSourceSnapshot, saved.Draft.Lines[0].ProductSourceSnapshot);
    }

    [Theory] [InlineData(TenantPermissions.ProductsRead)] [InlineData(TenantPermissions.SalesInvoicesRead)]
    public async Task Stage6DCompareRequiresBothReadPermissions(string permission)
    {
        await using var f = await Fixture.CreateAsync(); var (tenant, browser, _) = await NumberingScenarioAsync(f); var product = await Product6B(browser, tenant);
        await OverrideAsync(f, tenant, permission, "Deny");
        using var response = await browser.SendAsync(HttpMethod.Post, "/api/sales-invoices/product-sources/compare", new CompareProductSourcesRequest(null, null, "PLN", [product.Current.Id]), tenantId: tenant);
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Theory] [InlineData(0)] [InlineData(201)] [InlineData(-1)]
    public async Task Stage6DCompareRejectsMalformedBatches(int count)
    {
        await using var f = await Fixture.CreateAsync(); var (tenant, browser, _) = await NumberingScenarioAsync(f);
        var ids = count < 0 ? new[] { Guid.Empty } : Enumerable.Range(0, count).Select(_ => Guid.NewGuid()).ToArray();
        using var response = await browser.SendAsync(HttpMethod.Post, "/api/sales-invoices/product-sources/compare", new CompareProductSourcesRequest(null, null, "PLN", ids), tenantId: tenant);
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Stage6DSavedComparisonNeedsReadButNotEditOrWrite()
    {
        await using var f = await Fixture.CreateAsync(); var (tenant, browser, _) = await NumberingScenarioAsync(f); var product = await Product6B(browser, tenant);
        var invoice = await CreateSalesAsync(browser, tenant, new() { Lines = [new() { Id = Guid.NewGuid(), Description = "Manual" }] });
        await OverrideAsync(f, tenant, TenantPermissions.SalesInvoicesEditDraft, "Deny"); await OverrideAsync(f, tenant, TenantPermissions.ProductsWrite, "Deny");
        using var saved = await browser.SendAsync(HttpMethod.Post, "/api/sales-invoices/product-sources/compare", new CompareProductSourcesRequest(invoice.Id, invoice.Version, "PLN", [product.Current.Id]), tenantId: tenant);
        Assert.Equal(HttpStatusCode.OK, saved.StatusCode);
        using var unsaved = await browser.SendAsync(HttpMethod.Post, "/api/sales-invoices/product-sources/compare", new CompareProductSourcesRequest(null, null, "PLN", [product.Current.Id]), tenantId: tenant);
        Assert.Equal(HttpStatusCode.Forbidden, unsaved.StatusCode);
    }

    [Theory] [InlineData("stale")] [InlineData("foreign")] [InlineData("unknown")]
    public async Task Stage6DComparisonRejectsWrongDocumentScope(string scope)
    {
        await using var f = await Fixture.CreateAsync(); var (tenant, browser, _) = await NumberingScenarioAsync(f); var product = await Product6B(browser, tenant);
        var invoice = await CreateSalesAsync(browser, tenant, new() { Lines = [new() { Id = Guid.NewGuid() }] });
        var id = scope == "unknown" ? Guid.NewGuid() : invoice.Id; var version = scope == "stale" ? Convert.ToBase64String(new byte[8]) : invoice.Version;
        if (scope == "foreign") { var (otherTenant, _, _) = await NumberingScenarioAsync(f); tenant = otherTenant; }
        using var response = await browser.SendAsync(HttpMethod.Post, "/api/sales-invoices/product-sources/compare", new CompareProductSourcesRequest(id, version, "PLN", [product.Current.Id]), tenantId: tenant);
        Assert.Equal(scope == "stale" ? HttpStatusCode.Conflict : HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Stage6DComparisonIncludesPreferenceChangesWithAnUnchangedProductVersion()
    {
        await using var f = await Fixture.CreateAsync(); var (tenant, browser, _) = await NumberingScenarioAsync(f); var product = await Product6B(browser, tenant);
        using var first = await browser.SendAsync(HttpMethod.Post, "/api/sales-invoices/product-sources/compare", new CompareProductSourcesRequest(null, null, "PLN", [product.Current.Id]), tenantId: tenant);
        var before = (await first.Content.ReadFromJsonAsync<CompareProductSourcesResponse>())!;
        using (var serviceScope = f.Scope()) await serviceScope.ServiceProvider.GetRequiredService<xKsef.Application.ReferenceData.IVatSettingsService>().WriteAsync(tenant, f.UserId, true, new(new(DefaultCode: "23"), null), default);
        using var second = await browser.SendAsync(HttpMethod.Post, "/api/sales-invoices/product-sources/compare", new CompareProductSourcesRequest(null, null, "PLN", [product.Current.Id]), tenantId: tenant);
        var after = (await second.Content.ReadFromJsonAsync<CompareProductSourcesResponse>())!;
        Assert.Equal(before.Items[0].ProductVersion, after.Items[0].ProductVersion); Assert.NotEqual(before.Context.CompanyVersion, after.Context.CompanyVersion); Assert.Equal(before.Items[0].Source!.Name, after.Items[0].Source!.Name);
    }
}
