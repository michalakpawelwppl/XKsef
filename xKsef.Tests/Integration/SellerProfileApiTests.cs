using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using xKsef.Application.Tenants;
using xKsef.Contracts.Tenants;
using xKsef.Infrastructure.Persistence;

namespace xKsef.Tests.Integration;

public sealed partial class BrowserAuthenticationTests
{
    [Fact]
    public async Task SellerProfileRouteErrorsAreBoundedAndTrailingSlashUsesTheSameContract()
    {
        await using var f = await Fixture.CreateAsync(); var (tenant, browser, _) = await NumberingScenarioAsync(f);
        using var badVersion = await browser.SendAsync(HttpMethod.Put, "/api/tenant/seller-profile/", new { expectedVersion = "bad", data = new { } }, tenantId: tenant);
        Assert.Equal(HttpStatusCode.BadRequest, badVersion.StatusCode); using var version = JsonDocument.Parse(await badVersion.Content.ReadAsStringAsync()); Assert.Equal("InvalidSellerProfileVersion", version.RootElement.GetProperty("code").GetString());
        using var malformed = await browser.SendAsync(HttpMethod.Put, "/api/tenant/seller-profile", new StringContent("{truncated", System.Text.Encoding.UTF8, "application/json"), tenantId: tenant);
        Assert.Equal(HttpStatusCode.BadRequest, malformed.StatusCode); using var problem = JsonDocument.Parse(await malformed.Content.ReadAsStringAsync()); Assert.Equal("InvalidRequest", problem.RootElement.GetProperty("code").GetString());
        using var method = await browser.SendAsync(HttpMethod.Delete, "/api/tenant/seller-profile", tenantId: tenant); Assert.Equal(HttpStatusCode.MethodNotAllowed, method.StatusCode);
        using var route = await browser.SendAsync(HttpMethod.Get, "/api/tenant/seller-profile/unknown", tenantId: tenant); Assert.Equal(HttpStatusCode.NotFound, route.StatusCode);
        using var anonymous = await f.Browser().SendAsync(HttpMethod.Get, "/api/tenant/seller-profile", tenantId: tenant); Assert.Equal(HttpStatusCode.Unauthorized, anonymous.StatusCode);
        using var scope = f.Scope(); Assert.False(await scope.ServiceProvider.GetRequiredService<AppDbContext>().TenantSellerProfiles.AnyAsync(x => x.TenantId == tenant));
    }
    [Fact]
    public async Task SellerProfileChangesDoNotRefreshHistoricalDraftApprovedSnapshotOrReplay()
    {
        await using var f = await Fixture.CreateAsync(); var (tenant, browser, series) = await NumberingScenarioAsync(f);
        var draft = await CreateSalesAsync(browser, tenant, IssuanceDraft()); var approved = await NumberingInvoiceAsync(browser, tenant, series.Id);
        var beforeDraft = JsonSerializer.Serialize(draft.Draft); var beforeApproval = JsonSerializer.Serialize(approved.Approval);
        using var profile = await browser.SendAsync(HttpMethod.Put, "/api/tenant/seller-profile", new { expectedVersion = (string?)null, data = new { name = "New source only", contacts = new[] { new { email = "new@source" } } } }, tenantId: tenant); Assert.Equal(HttpStatusCode.OK, profile.StatusCode);
        using var options = await browser.SendAsync(HttpMethod.Get, "/api/sales-invoices/form-options", tenantId: tenant); using var json = JsonDocument.Parse(await options.Content.ReadAsStringAsync()); Assert.Equal("New source only", json.RootElement.GetProperty("seller").GetProperty("name").GetString());
        foreach (var old in new[] { draft, approved })
        {
            using var read = await browser.SendAsync(HttpMethod.Get, $"/api/sales-invoices/{old.Id}", tenantId: tenant); var current = (await ReadSalesDocumentAsync(read.Content))!;
            Assert.Equal(JsonSerializer.Serialize(old.Draft), JsonSerializer.Serialize(current.Draft)); Assert.Equal(old.Version, current.Version);
            if (old.Id == approved.Id) Assert.Equal(beforeApproval, JsonSerializer.Serialize(current.Approval));
        }
        using var save = await browser.SendAsync(HttpMethod.Put, $"/api/sales-invoices/{draft.Id}", new xKsef.Contracts.SalesInvoices.UpdateSalesInvoiceRequest(draft.Version, draft.Draft), tenantId: tenant);
        Assert.Equal(HttpStatusCode.OK, save.StatusCode); Assert.Equal(beforeDraft, JsonSerializer.Serialize((await ReadSalesDocumentAsync(save.Content))!.Draft));
        using var scope = f.Scope(); var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var snapshot = await db.SalesInvoices.AsNoTracking().Include(x => x.Approvals).SingleAsync(x => x.TenantId == tenant && x.Id == approved.Id); Assert.Equal(approved.Version, Convert.ToBase64String(snapshot.RowVersion)); Assert.Single(snapshot.Approvals);
    }
    private sealed class ProfileStreamContent(byte[] bytes, bool knownLength) : HttpContent
    {
        protected override Task SerializeToStreamAsync(Stream stream, System.Net.TransportContext? context) => stream.WriteAsync(bytes).AsTask();
        protected override bool TryComputeLength(out long length) { length = bytes.Length; return knownLength; }
    }
    [Theory]
    [InlineData(32000, true)]
    [InlineData(32001, true)]
    [InlineData(32000, false)]
    [InlineData(32001, false)]
    public async Task SellerProfileExactBodyBoundaryWithAndWithoutContentLength(int length, bool knownLength)
    {
        await using var f = await Fixture.CreateAsync(); var (tenant, browser, _) = await NumberingScenarioAsync(f);
        var json = "{\"expectedVersion\":null,\"data\":{\"name\":\"A\"}}";
        var content = new ProfileStreamContent(System.Text.Encoding.UTF8.GetBytes(json.PadRight(length)), knownLength);
        content.Headers.ContentType = new("application/json");
        using var response = await browser.SendAsync(HttpMethod.Put, "/api/tenant/seller-profile", content, tenantId: tenant);
        Assert.Equal(length == 32000 ? HttpStatusCode.OK : HttpStatusCode.RequestEntityTooLarge, response.StatusCode);
        using var scope = f.Scope(); var rows = await scope.ServiceProvider.GetRequiredService<AppDbContext>().TenantSellerProfiles.AsNoTracking().Where(x => x.TenantId == tenant).ToArrayAsync();
        Assert.Equal(length == 32000 ? 1 : 0, rows.Length); if (rows.Length == 1) Assert.Equal("A", rows[0].Data.Name);
    }
    [Fact]
    public async Task SellerProfileApiLifecycleProviderAndDelegatedManageWithoutInvoiceRead()
    {
        await using var f = await Fixture.CreateAsync(); var (tenant, browser, _) = await NumberingScenarioAsync(f);
        using var missing = await browser.SendAsync(HttpMethod.Get, "/api/tenant/seller-profile", tenantId: tenant);
        Assert.Equal(HttpStatusCode.OK, missing.StatusCode); var before = (await missing.Content.ReadFromJsonAsync<SellerProfileDto>())!; Assert.Equal("Missing", before.Status); Assert.Null(before.Data);
        using var create = await browser.SendAsync(HttpMethod.Put, "/api/tenant/seller-profile", new { expectedVersion = (string?)null, data = new { name = "Profile name", address = new { countryCode = "PL", line1 = "Main", gln = "ABC" }, contacts = new[] { new { email = "a@b", phone = "+001" } }, eori = "E" } }, tenantId: tenant);
        Assert.True(create.IsSuccessStatusCode, await create.Content.ReadAsStringAsync()); var profile = (await create.Content.ReadFromJsonAsync<SellerProfileDto>())!;
        using var options = await browser.SendAsync(HttpMethod.Get, "/api/sales-invoices/form-options", tenantId: tenant); Assert.Equal(HttpStatusCode.OK, options.StatusCode);
        using var json = JsonDocument.Parse(await options.Content.ReadAsStringAsync()); Assert.Equal("Profile name", json.RootElement.GetProperty("seller").GetProperty("name").GetString());
        Assert.Equal(profile.Version, json.RootElement.GetProperty("sellerSource").GetProperty("sourceVersion").GetString());
        using var denyRead = await browser.SendAsync(HttpMethod.Put, $"/api/tenants/{tenant}/users/{f.UserId}/permissions/SalesInvoices.Read", new SetTenantPermissionRequest("Deny"), tenantId: tenant); Assert.Equal(HttpStatusCode.OK, denyRead.StatusCode);
        using var manage = await browser.SendAsync(HttpMethod.Put, "/api/tenant/seller-profile", new { expectedVersion = profile.Version, data = new { name = "Without invoice read" } }, tenantId: tenant); Assert.True(manage.IsSuccessStatusCode, await manage.Content.ReadAsStringAsync());
        using var forbiddenInvoices = await browser.SendAsync(HttpMethod.Get, "/api/sales-invoices/form-options", tenantId: tenant); Assert.Equal(HttpStatusCode.Forbidden, forbiddenInvoices.StatusCode);
        using var denyManage = await browser.SendAsync(HttpMethod.Put, $"/api/tenants/{tenant}/users/{f.UserId}/permissions/SellerProfile.Manage", new SetTenantPermissionRequest("Deny"), tenantId: tenant); Assert.Equal(HttpStatusCode.OK, denyManage.StatusCode);
        using var forbiddenProfile = await browser.SendAsync(HttpMethod.Get, "/api/tenant/seller-profile", tenantId: tenant); Assert.Equal(HttpStatusCode.Forbidden, forbiddenProfile.StatusCode);
        using var restoreManage = await browser.SendAsync(HttpMethod.Put, $"/api/tenants/{tenant}/users/{f.UserId}/permissions/SellerProfile.Manage", new SetTenantPermissionRequest("Inherit", (await denyManage.Content.ReadFromJsonAsync<TenantPermissionDto>())!.Version), tenantId: tenant); Assert.Equal(HttpStatusCode.OK, restoreManage.StatusCode);
        using var restored = await browser.SendAsync(HttpMethod.Get, "/api/tenant/seller-profile", tenantId: tenant); Assert.Equal("Without invoice read", (await restored.Content.ReadFromJsonAsync<SellerProfileDto>())!.Data!.Name);
        using var scope = f.Scope(); var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        Assert.Equal(before.Nip, (await db.Tenants.Where(x => x.Id == tenant).Select(x => x.TaxEntity).SingleAsync()).Nip);
        Assert.Empty(await db.SalesInvoices.Where(x => x.TenantId == tenant).ToArrayAsync());
    }
    [Theory]
    [InlineData("{\"expectedVersion\":null,\"data\":{\"nip\":\"5261040828\"}}")]
    [InlineData("{\"expectedVersion\":null,\"tenantId\":\"00000000-0000-0000-0000-000000000001\",\"data\":{}}")]
    [InlineData("{\"expectedVersion\":null,\"data\":{\"contacts\":[{\"email\":\"abc\"}]}}")]
    [InlineData("{\"expectedVersion\":\"invalid\",\"data\":{}}")]
    [InlineData("{\"data\":{}}")]
    [InlineData("{\"expectedVersion\":null,\"data\":{\"name\":\"A\",\"name\":\"B\"}}")]
    public async Task SellerProfileHttpRejectsInvalidInputAtomically(string input)
    {
        await using var f = await Fixture.CreateAsync(); var (tenant, browser, _) = await NumberingScenarioAsync(f);
        using var raw = JsonDocument.Parse(input); using var response = await browser.SendAsync(HttpMethod.Put, "/api/tenant/seller-profile", raw.RootElement, tenantId: tenant);
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode); Assert.Equal("application/problem+json", response.Content.Headers.ContentType!.MediaType);
        using var scope = f.Scope(); var db = scope.ServiceProvider.GetRequiredService<AppDbContext>(); Assert.False(await db.TenantSellerProfiles.AnyAsync(x => x.TenantId == tenant));
    }
    [Fact]
    public async Task SellerProfileDefaultUserReadsButCannotWriteAndCrossTenantIsForbidden()
    {
        await using var f = await Fixture.CreateAsync(); var tenant = await f.CreateTenantAsync(); var other = await f.CreateTenantAsync(f.OtherId); var browser = f.Browser(); using var login = await browser.LoginAsync(); await browser.CsrfAsync();
        using var get = await browser.SendAsync(HttpMethod.Get, "/api/tenant/seller-profile", tenantId: tenant); Assert.Equal(HttpStatusCode.OK, get.StatusCode); Assert.False((await get.Content.ReadFromJsonAsync<SellerProfileDto>())!.CanManage);
        using var write = await browser.SendAsync(HttpMethod.Put, "/api/tenant/seller-profile", new { expectedVersion = (string?)null, data = new { } }, tenantId: tenant); Assert.Equal(HttpStatusCode.Forbidden, write.StatusCode);
        using var foreign = await browser.SendAsync(HttpMethod.Get, "/api/tenant/seller-profile", tenantId: other); Assert.Equal(HttpStatusCode.Forbidden, foreign.StatusCode);
        using var missingHeader = await browser.SendAsync(HttpMethod.Get, "/api/tenant/seller-profile"); Assert.Equal(HttpStatusCode.BadRequest, missingHeader.StatusCode);
        var noCsrf = browser.Clone(); noCsrf.Token = null;
        using var csrf = await noCsrf.SendAsync(HttpMethod.Put, "/api/tenant/seller-profile", new { expectedVersion = (string?)null, data = new { } }, tenantId: tenant); Assert.Equal(HttpStatusCode.BadRequest, csrf.StatusCode);
    }
    [Fact]
    public async Task SellerProfileBodyLimitIsEnforcedWithoutBusinessDml()
    {
        await using var f = await Fixture.CreateAsync(); var (tenant, browser, _) = await NumberingScenarioAsync(f);
        using var response = await browser.SendAsync(HttpMethod.Put, "/api/tenant/seller-profile", new { expectedVersion = (string?)null, data = new { name = new string('A', 33000) } }, tenantId: tenant);
        Assert.Equal(HttpStatusCode.RequestEntityTooLarge, response.StatusCode);
        using var problem = JsonDocument.Parse(await response.Content.ReadAsStringAsync()); Assert.Equal("PayloadTooLarge", problem.RootElement.GetProperty("code").GetString());
        using var scope = f.Scope(); Assert.False(await scope.ServiceProvider.GetRequiredService<AppDbContext>().TenantSellerProfiles.AnyAsync(x => x.TenantId == tenant));
    }
}
