using System.Net;
using System.Net.Http.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using xKsef.Contracts.ReferenceData;
using xKsef.Contracts.SalesInvoices;
using xKsef.Infrastructure.Persistence;

namespace xKsef.Tests.Integration;

public sealed partial class BrowserAuthenticationTests
{
    private static async Task<VatSettingsDto> VatRead(Browser browser, Guid tenant)
    {
        using var response = await browser.SendAsync(HttpMethod.Get, "/api/vat-settings", tenantId: tenant);
        Assert.True(response.IsSuccessStatusCode, response.StatusCode + ": " + await response.Content.ReadAsStringAsync()); return (await response.Content.ReadFromJsonAsync<VatSettingsDto>())!;
    }
    private static async Task<VatSettingsDto> VatWrite(Browser browser, Guid tenant, bool company, VatPreferencesDto? settings, string? version)
    {
        using var response = await browser.SendAsync(HttpMethod.Put, "/api/vat-settings/" + (company ? "company" : "user"), new VatSettingsWriteRequest(settings, version), tenantId: tenant);
        Assert.True(response.IsSuccessStatusCode, await response.Content.ReadAsStringAsync()); return (await response.Content.ReadFromJsonAsync<VatSettingsDto>())!;
    }
    [Fact] public async Task Stage5VatCompanyUserPersistenceResetIsolationAndConcurrency()
    {
        await using var f = await Fixture.CreateAsync(); var (tenant, browser, _) = await NumberingScenarioAsync(f);
        var initial = await VatRead(browser, tenant); Assert.Equal(14, initial.Catalog.VatRates.Count); Assert.True(initial.CanManageCompany);
        var company = await VatWrite(browser, tenant, true, new(["8", "5", "zw"], ["zw", "8", "5"], "8"), initial.CompanyVersion);
        Assert.Equal(["zw", "8", "5"], company.EffectiveCodes); Assert.Equal("8", company.DefaultCode);
        using var stale = await browser.SendAsync(HttpMethod.Put, "/api/vat-settings/company", new VatSettingsWriteRequest(new(DefaultCode: "5"), null), tenantId: tenant); Assert.Equal(HttpStatusCode.Conflict, stale.StatusCode);
        var own = await VatWrite(browser, tenant, false, new(Order: ["5", "8", "zw"], DefaultCode: "5"), company.UserVersion);
        Assert.Equal("5", own.DefaultCode); Assert.Equal("User", own.DefaultOrigin);
        using var logout = await browser.SendAsync(HttpMethod.Post, "/api/browser-auth/logout"); await browser.CsrfAsync(); using var login = await browser.LoginAsync(); Assert.Equal(HttpStatusCode.OK, login.StatusCode); await browser.CsrfAsync();
        var reloaded = await VatRead(browser, tenant); Assert.Equal("5", reloaded.DefaultCode); Assert.Equal(own.UserVersion, reloaded.UserVersion);
        var (otherTenant, otherBrowser, _) = await NumberingScenarioAsync(f); var other = await VatRead(otherBrowser, otherTenant); Assert.Equal(14, other.EffectiveCodes.Count); Assert.Null(other.Company);
        var reset = await VatWrite(otherBrowser, tenant, false, null, reloaded.UserVersion); Assert.Equal("8", reset.DefaultCode); Assert.Null(reset.User);
        using var scope = f.Scope(); var service = scope.ServiceProvider.GetRequiredService<xKsef.Application.ReferenceData.IVatSettingsService>();
        await Assert.ThrowsAsync<xKsef.Application.Tenants.TenantPermissionDeniedException>(() => service.ReadAsync(tenant, f.OtherId, default));
    }
    [Fact] public async Task Stage5VatDocumentPreservesSelectionsSnapshotsAndIdempotentReplay()
    {
        await using var f = await Fixture.CreateAsync(); var (tenant, browser, series) = await NumberingScenarioAsync(f);
        var source = IssuanceDraft() with { NumberSeriesId = series.Id, Lines = [IssuanceDraft().Lines[0] with { TaxSelectionOrigin = "Default", ExemptionMode = "Inherit" }] };
        var request = new CreateSalesInvoiceRequest(Guid.NewGuid(), Guid.NewGuid(), source);
        using var created = await browser.SendAsync(HttpMethod.Post, "/api/sales-invoices", request, tenantId: tenant);
        Assert.True(created.IsSuccessStatusCode, await created.Content.ReadAsStringAsync()); var saved = (await ReadSalesDocumentAsync(created.Content))!;
        Assert.Equal("System", saved.Draft.Lines[0].VatReference!.Origin); Assert.NotNull(saved.Draft.CurrencyReference);
        var settings = await VatRead(browser, tenant); await VatWrite(browser, tenant, true, new(["8"], ["8"], "8"), settings.CompanyVersion);
        var changed = saved.Draft with { Lines = [saved.Draft.Lines[0] with { Quantity = new(2m) }] };
        using var put = await browser.SendAsync(HttpMethod.Put, $"/api/sales-invoices/{saved.Id}", new UpdateSalesInvoiceRequest(saved.Version, changed), tenantId: tenant);
        Assert.True(put.IsSuccessStatusCode, await put.Content.ReadAsStringAsync()); var updated = (await ReadSalesDocumentAsync(put.Content))!;
        Assert.Equal("23", updated.Draft.Lines[0].TaxCode); Assert.Equal(saved.Draft.Lines[0].VatReference, updated.Draft.Lines[0].VatReference);
        using var retry = await browser.SendAsync(HttpMethod.Post, "/api/sales-invoices", request, tenantId: tenant); Assert.True(retry.IsSuccessStatusCode, await retry.Content.ReadAsStringAsync());
        using var newDisabled = await browser.SendAsync(HttpMethod.Post, "/api/sales-invoices", request with { InvoiceId = Guid.NewGuid(), OperationId = Guid.NewGuid() }, tenantId: tenant); Assert.Equal(HttpStatusCode.BadRequest, newDisabled.StatusCode);
        using var scope = f.Scope(); var db = scope.ServiceProvider.GetRequiredService<AppDbContext>(); var row = await db.SalesInvoices.Include(x => x.Lines).SingleAsync(x => x.Id == saved.Id);
        Assert.Equal(saved.Draft.Lines[0].VatReference!.Version, row.Lines[0].VatReference!.Version);
    }
    [Theory] [InlineData("2017-01-01")] [InlineData("2026-12-13")] [InlineData("2049-12-31")]
    public async Task Stage5VatAllFourteenCodesPersistForEveryInvoiceDate(string date)
    {
        await using var f = await Fixture.CreateAsync(); var (tenant, browser, series) = await NumberingScenarioAsync(f);
        var settings = await VatRead(browser, tenant); var line = IssuanceDraft().Lines[0];
        var source = IssuanceDraft() with { NumberSeriesId = series.Id, PlannedIssueDate = DateOnly.Parse(date), Lines = settings.Catalog.VatRates.Select(v => line with { Id = Guid.NewGuid(), TaxCode = v.Code }).ToArray() };
        using var response = await browser.SendAsync(HttpMethod.Post, "/api/sales-invoices", new CreateSalesInvoiceRequest(Guid.NewGuid(), Guid.NewGuid(), source), tenantId: tenant);
        Assert.True(response.IsSuccessStatusCode, await response.Content.ReadAsStringAsync()); var saved = (await ReadSalesDocumentAsync(response.Content))!; Assert.Equal(14, saved.Draft.Lines.Count);
    }
    [Fact] public async Task Stage5VatPreferencesArePrivateAndCompanyWriteRequiresAdministrator()
    {
        await using var f = await Fixture.CreateAsync(); var (tenant, admin, _) = await NumberingScenarioAsync(f);
        using (var scope = f.Scope()) { var db = scope.ServiceProvider.GetRequiredService<AppDbContext>(); db.UserTenants.Add(new() { TenantId = tenant, UserId = f.OtherId, Role = "User" }); await db.SaveChangesAsync(); }
        var user = f.Browser(); using var login = await user.LoginAsync(f.OtherLogin); await user.CsrfAsync();
        var initial = await VatRead(user, tenant); Assert.False(initial.CanManageCompany);
        using var denied = await user.SendAsync(HttpMethod.Put, "/api/vat-settings/company", new VatSettingsWriteRequest(new(DefaultCode: "5"), null), tenantId: tenant);
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode); Assert.Contains("Tenant.PermissionsManage", await denied.Content.ReadAsStringAsync());
        using var enable = await user.SendAsync(HttpMethod.Put, "/api/vat-settings/user", new VatSettingsWriteRequest(new(EnabledCodes: ["5"]), null), tenantId: tenant); Assert.Equal(HttpStatusCode.BadRequest, enable.StatusCode);
        await VatWrite(user, tenant, false, new(DefaultCode: "5"), initial.UserVersion);
        Assert.Equal("23", (await VatRead(admin, tenant)).DefaultCode); Assert.Equal("5", (await VatRead(user, tenant)).DefaultCode);
    }
    [Fact] public async Task Stage5VatLegacyMetadataRemainsUnknownOnAnOrdinaryEdit()
    {
        await using var f = await Fixture.CreateAsync(); var (tenant, browser, series) = await NumberingScenarioAsync(f); Guid id;
        using (var scope = f.Scope())
        {
            var input = xKsef.Application.SalesInvoices.SalesInvoiceContractMapper.ToDomain(IssuanceDraft() with { NumberSeriesId = series.Id, Lines = [IssuanceDraft().Lines[0] with { Id = Guid.NewGuid() }] });
            var legacy = xKsef.Domain.SalesInvoices.SalesInvoice.Create(tenant, input, f.UserId, f.Clock.GetUtcNow(), new()); id = legacy.Id;
            await scope.ServiceProvider.GetRequiredService<xKsef.Application.SalesInvoices.ISalesInvoiceRepository>().AddAsync(legacy, default);
        }
        using var get = await browser.SendAsync(HttpMethod.Get, $"/api/sales-invoices/{id}", tenantId: tenant); var old = (await ReadSalesDocumentAsync(get.Content))!;
        var changed = old.Draft with { Lines = [old.Draft.Lines[0] with { Quantity = new(2m), VatReference = new(999, "forged", "fake", "23", "Company") }] };
        using var put = await browser.SendAsync(HttpMethod.Put, $"/api/sales-invoices/{id}", new UpdateSalesInvoiceRequest(old.Version, changed), tenantId: tenant);
        Assert.True(put.IsSuccessStatusCode, await put.Content.ReadAsStringAsync()); var saved = (await ReadSalesDocumentAsync(put.Content))!;
        Assert.Null(saved.Draft.CurrencyReference); Assert.Null(saved.Draft.Lines[0].VatReference); Assert.Null(saved.Draft.Lines[0].ExemptionReference);
    }
    [Fact] public async Task Stage5VatApprovalCapturesReferenceMetadataAndOldHashVersionsStayFrozen()
    {
        await using var f = await Fixture.CreateAsync(); var (tenant, browser, series) = await NumberingScenarioAsync(f);
        var input = IssuanceDraft() with { NumberSeriesId = series.Id, Lines = [IssuanceDraft().Lines[0] with { TaxSelectionOrigin = "Default" }] };
        using var create = await browser.SendAsync(HttpMethod.Post, "/api/sales-invoices", new CreateSalesInvoiceRequest(Guid.NewGuid(), Guid.NewGuid(), input), tenantId: tenant);
        Assert.True(create.IsSuccessStatusCode, await create.Content.ReadAsStringAsync()); var saved = (await ReadSalesDocumentAsync(create.Content))!;
        using var approve = await browser.SendAsync(HttpMethod.Post, $"/api/sales-invoices/{saved.Id}/approve", new ApproveSalesInvoiceRequest(saved.Version, saved.Revision, Guid.NewGuid()), tenantId: tenant);
        Assert.True(approve.IsSuccessStatusCode, await approve.Content.ReadAsStringAsync());
        using var scope = f.Scope(); var db = scope.ServiceProvider.GetRequiredService<AppDbContext>(); var approval = await db.Set<xKsef.Domain.SalesInvoices.SalesInvoiceApproval>().SingleAsync(x => x.SalesInvoiceId == saved.Id);
        var captured = new xKsef.Application.SalesInvoices.Snapshots.SalesInvoiceApprovalSnapshotReader().Read(approval);
        Assert.Equal("fa3-model-v2", captured.ProjectionVersion); Assert.NotNull(captured.Input!.Lines![0].VatReference); Assert.NotNull(captured.Input.CurrencyReference);
        Assert.DoesNotContain("VatReference", captured.Disclosure!.Fields!.Single(x => x.Path == "Lines[1].Input").Value!.Value.GetRawText());
    }
    [Fact] public async Task Stage5VatExemptionResolutionFreezesInheritedValuesAndRecordsExplicitOmission()
    {
        await using var f = await Fixture.CreateAsync(); var (tenant, browser, series) = await NumberingScenarioAsync(f);
        var settings = await VatRead(browser, tenant);
        var first = await VatWrite(browser, tenant, true, new(ExemptionMode: "Explicit", Exemption: new(Kind: 0, Text: "Pierwsza treść")), settings.CompanyVersion);
        var line = IssuanceDraft().Lines[0] with { Id = Guid.NewGuid(), TaxCode = "zw", ExemptionMode = "Inherit" };
        using var created = await browser.SendAsync(HttpMethod.Post, "/api/sales-invoices", new CreateSalesInvoiceRequest(Guid.NewGuid(), Guid.NewGuid(), IssuanceDraft() with { NumberSeriesId = series.Id, Lines = [line, line with { Id = Guid.NewGuid(), ExemptionMode = "None" }] }), tenantId: tenant);
        Assert.True(created.IsSuccessStatusCode, await created.Content.ReadAsStringAsync()); var invoice = (await ReadSalesDocumentAsync(created.Content))!;
        Assert.Equal("Pierwsza treść", invoice.Draft.Lines[0].ExemptionBasis!.Text); Assert.Equal("Company", invoice.Draft.Lines[0].ExemptionReference!.Origin);
        Assert.Null(invoice.Draft.Lines[1].ExemptionBasis); Assert.Equal("Explicit", invoice.Draft.Lines[1].ExemptionReference!.Origin); Assert.Equal("none", invoice.Draft.Lines[1].ExemptionReference!.EntryId);
        await VatWrite(browser, tenant, true, new(ExemptionMode: "Explicit", Exemption: new(Kind: 0, Text: "Druga treść")), first.CompanyVersion);
        using var updated = await browser.SendAsync(HttpMethod.Put, $"/api/sales-invoices/{invoice.Id}", new UpdateSalesInvoiceRequest(invoice.Version, invoice.Draft with { Lines = invoice.Draft.Lines.Select(x => x with { Quantity = new(2m) }).ToArray() }), tenantId: tenant);
        Assert.True(updated.IsSuccessStatusCode, await updated.Content.ReadAsStringAsync()); var saved = (await ReadSalesDocumentAsync(updated.Content))!;
        Assert.Equal("Pierwsza treść", saved.Draft.Lines[0].ExemptionBasis!.Text); Assert.Equal(invoice.Draft.Lines[0].ExemptionReference, saved.Draft.Lines[0].ExemptionReference);
    }
    [Fact] public async Task Stage5VatPublicationDoesNotRefreshExistingReferenceSnapshots()
    {
        await using var f = await Fixture.CreateAsync(); var (tenant, browser, series) = await NumberingScenarioAsync(f);
        var input = IssuanceDraft() with { NumberSeriesId = series.Id };
        using var first = await browser.SendAsync(HttpMethod.Post, "/api/sales-invoices", new CreateSalesInvoiceRequest(Guid.NewGuid(), Guid.NewGuid(), input), tenantId: tenant);
        Assert.True(first.IsSuccessStatusCode, await first.Content.ReadAsStringAsync()); var invoice = (await ReadSalesDocumentAsync(first.Content))!;
        string version;
        using (var scope = f.Scope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>(); var p = (await new xKsef.Infrastructure.ReferenceData.SqlReferenceCatalog(db).ReadAsync())!;
            version = "next-vat-" + Guid.NewGuid().ToString("N"); await new xKsef.Infrastructure.ReferenceData.ReferenceCatalogPublisher(db).PublishAsync(p with { Sequence = p.Sequence + 1, Version = version });
        }
        using var update = await browser.SendAsync(HttpMethod.Put, $"/api/sales-invoices/{invoice.Id}", new UpdateSalesInvoiceRequest(invoice.Version, invoice.Draft with { Notes = "Nowa notatka" }), tenantId: tenant);
        Assert.True(update.IsSuccessStatusCode, await update.Content.ReadAsStringAsync()); var saved = (await ReadSalesDocumentAsync(update.Content))!;
        Assert.Equal(invoice.Draft.CurrencyReference, saved.Draft.CurrencyReference); Assert.Equal(invoice.Draft.Lines[0].VatReference, saved.Draft.Lines[0].VatReference);
        using var second = await browser.SendAsync(HttpMethod.Post, "/api/sales-invoices", new CreateSalesInvoiceRequest(Guid.NewGuid(), Guid.NewGuid(), input), tenantId: tenant);
        Assert.True(second.IsSuccessStatusCode, await second.Content.ReadAsStringAsync()); Assert.Equal(version, (await ReadSalesDocumentAsync(second.Content))!.Draft.Lines[0].VatReference!.Version);
    }
}
