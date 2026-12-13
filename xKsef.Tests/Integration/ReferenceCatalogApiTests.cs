using System.Net;
using System.Net.Http.Json;
using Microsoft.Extensions.DependencyInjection;
using xKsef.Application.ReferenceData;
using xKsef.Application.Tenants;
using xKsef.Contracts.ReferenceData;
using xKsef.Infrastructure.Persistence;
using xKsef.Infrastructure.ReferenceData;

namespace xKsef.Tests.Integration;

public sealed partial class BrowserAuthenticationTests
{
    [Fact]
    public async Task Stage5AReferenceCatalogReadRequiresTenantAndPermissionAndHasNoWriteRoutes()
    {
        await using var f = await Fixture.CreateAsync(); var (tenant, browser, _) = await NumberingScenarioAsync(f);
        using var initial = await browser.SendAsync(HttpMethod.Get, "/api/reference-data", tenantId: tenant); Assert.Equal(HttpStatusCode.OK, initial.StatusCode);
        using var anonymous = await f.Browser().SendAsync(HttpMethod.Get, "/api/reference-data", tenantId: tenant); Assert.Equal(HttpStatusCode.Unauthorized, anonymous.StatusCode);
        using (var scope = f.Scope())
        {
            Assert.Null(scope.ServiceProvider.GetService<ReferenceCatalogPublisher>());
            Assert.NotNull(scope.ServiceProvider.GetRequiredService<IReferenceCatalogReader>());
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var current = (await new SqlReferenceCatalog(db).ReadAsync())!;
            await new ReferenceCatalogPublisher(db).PublishAsync(BundledReferenceCatalog.Read() with { Version = "test-reference-" + Guid.NewGuid().ToString("N"), Sequence = current.Sequence + 1 });
        }
        using var success = await browser.SendAsync(HttpMethod.Get, "/api/reference-data", tenantId: tenant); Assert.Equal(HttpStatusCode.OK, success.StatusCode);
        var dto = (await success.Content.ReadFromJsonAsync<ReferenceCatalogDto>())!; Assert.Equal(307, dto.Currencies.Count);
        Assert.Equal(14, dto.VatRates.Count);
        var jpy = Assert.Single(dto.Currencies, c => c.Code == "JPY"); Assert.True(jpy.Fa3Allowed); Assert.False(jpy.SalesV4Supported); Assert.Equal(0, jpy.MinorUnits);
        using var missing = await browser.SendAsync(HttpMethod.Get, "/api/reference-data"); Assert.Equal(HttpStatusCode.BadRequest, missing.StatusCode);
        using var foreign = await browser.SendAsync(HttpMethod.Get, "/api/reference-data", tenantId: Guid.NewGuid()); Assert.Equal(HttpStatusCode.Forbidden, foreign.StatusCode);
        foreach (var method in new[] { HttpMethod.Post, HttpMethod.Put, HttpMethod.Delete })
        {
            using var write = await browser.SendAsync(method, "/api/reference-data", new { value = "untrusted" }, tenantId: tenant);
            Assert.False(write.IsSuccessStatusCode);
        }
        await OverrideAsync(f, tenant, TenantPermissions.SalesInvoicesRead, "Deny");
        using var denied = await browser.SendAsync(HttpMethod.Get, "/api/reference-data", tenantId: tenant); Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
        var problem = await denied.Content.ReadFromJsonAsync<System.Text.Json.JsonElement>();
        Assert.Equal(TenantPermissions.SalesInvoicesRead, problem.GetProperty("permission").GetString());
    }
}
