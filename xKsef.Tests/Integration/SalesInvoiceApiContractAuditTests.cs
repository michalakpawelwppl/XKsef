using System.Net;
using System.Text.Json;
using xKsef.Domain.InvoiceNumberSeries;

namespace xKsef.Tests.Integration;

public sealed partial class BrowserAuthenticationTests
{
    [Theory]
    [InlineData("/api/sales-invoices", null)]
    [InlineData("/api/sales-invoices", "invalid")]
    [InlineData("/api/sales-invoices", "00000000-0000-0000-0000-000000000000")]
    [InlineData("/api/Contractors", null)]
    [InlineData("/api/Contractors", "invalid")]
    [InlineData("/api/invoice-number-series", null)]
    [InlineData("/api/invoice-number-series", "invalid")]
    [InlineData("/api/Invoices", null)]
    [InlineData("/api/Invoices", "invalid")]
    public async Task SharedTenantAuthorizationReturnsSafeProblemDetailsForInvalidHeaders(string path, string? header)
    {
        await using var f = await Fixture.CreateAsync(); var browser = f.Browser(); using var login = await browser.LoginAsync();
        using var request = new HttpRequestMessage(HttpMethod.Get, path); request.Headers.TryAddWithoutValidation("Cookie", browser.CookieHeader);
        if (header is not null) request.Headers.TryAddWithoutValidation("X-Tenant-Id", header);
        using var response = await f.Client.SendAsync(request);
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode); Assert.Equal("application/problem+json", response.Content.Headers.ContentType!.MediaType);
        using var body = JsonDocument.Parse(await response.Content.ReadAsStringAsync()); var root = body.RootElement;
        Assert.Equal(400, root.GetProperty("status").GetInt32()); Assert.Equal("InvalidTenantHeader", root.GetProperty("code").GetString()); Assert.False(string.IsNullOrWhiteSpace(root.GetProperty("traceId").GetString()));
        Assert.True(root.TryGetProperty("title", out _)); Assert.False(root.TryGetProperty("stackTrace", out _)); Assert.False(root.TryGetProperty("connectionString", out _));
    }

    [Fact]
    public async Task SharedTenantAuthorizationPreservesMembershipChecksAndDoesNotDiscloseForeignTenants()
    {
        await using var f = await Fixture.CreateAsync(); var own = await f.CreateTenantAsync(); var foreign = await f.CreateTenantAsync(f.OtherId);
        var browser = f.Browser(); using var login = await browser.LoginAsync();
        foreach (var path in new[] { "/api/sales-invoices", "/api/Contractors" })
        {
            using var allowed = await browser.SendAsync(HttpMethod.Get, path, tenantId: own); Assert.Equal(HttpStatusCode.OK, allowed.StatusCode);
            using var denied = await browser.SendAsync(HttpMethod.Get, path, tenantId: foreign); using var absent = await browser.SendAsync(HttpMethod.Get, path, tenantId: Guid.NewGuid());
            Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode); Assert.Equal(denied.StatusCode, absent.StatusCode); Assert.Equal(await denied.Content.ReadAsStringAsync(), await absent.Content.ReadAsStringAsync());
        }
        var anonymous = f.Browser(); using var missing = await anonymous.SendAsync(HttpMethod.Get, "/api/sales-invoices", tenantId: own); Assert.Equal(HttpStatusCode.Unauthorized, missing.StatusCode);
    }

    [Fact]
    public async Task SalesInvoice3EHttpMapsTheActualSeriesDependencyConflictToTheExisting409Code()
    {
        await using var f = await Fixture.CreateAsync(); var (tenant, browser, series) = await NumberingScenarioAsync(f); var invoice = await CreateSalesAsync(browser, tenant, IssuanceDraft() with { NumberSeriesId = series.Id });
        var thrown = false;
        f.SalesSql.BeforeCommand = command =>
        {
            if (!thrown && command.CommandText.Contains("FROM [InvoiceNumberSeries]", StringComparison.Ordinal)) { thrown = true; throw new InvoiceNumberSeriesConflictException(); }
        };
        using var response = await browser.SendAsync(HttpMethod.Get, $"/api/sales-invoices/{invoice.Id}", tenantId: tenant); f.SalesSql.BeforeCommand = null;
        Assert.True(thrown); Assert.Equal(HttpStatusCode.Conflict, response.StatusCode); Assert.Equal("application/problem+json", response.Content.Headers.ContentType!.MediaType);
        using var body = JsonDocument.Parse(await response.Content.ReadAsStringAsync()); Assert.Equal("ConcurrencyConflict", body.RootElement.GetProperty("code").GetString()); Assert.Equal(409, body.RootElement.GetProperty("status").GetInt32());
        Assert.True(body.RootElement.TryGetProperty("traceId", out _)); Assert.False(body.RootElement.TryGetProperty("exception", out _));
        using var retry = await browser.SendAsync(HttpMethod.Get, $"/api/sales-invoices/{invoice.Id}", tenantId: tenant); Assert.Equal(HttpStatusCode.OK, retry.StatusCode);
    }

    [Fact]
    public async Task SalesInvoice3EGeneratedOpenApiMatchesRealWireEnumsAndOperationContracts()
    {
        await using var f = await Fixture.CreateAsync();
        using var response = await f.Client.GetAsync("/openapi/v1.json"); Assert.True(response.StatusCode == HttpStatusCode.OK, string.Join(Environment.NewLine, f.Exceptions.Captured.Select(x => x.ToString())));
        using var document = JsonDocument.Parse(await response.Content.ReadAsStringAsync()); var root = document.RootElement; var schemas = root.GetProperty("components").GetProperty("schemas");
        JsonElement Resolve(JsonElement schema)
        {
            if (schema.TryGetProperty("$ref", out var reference)) return Resolve(schemas.GetProperty(reference.GetString()!.Split('/')[^1]));
            if (schema.TryGetProperty("anyOf", out var choices) || schema.TryGetProperty("oneOf", out choices)) return Resolve(choices.EnumerateArray().First(x => !x.TryGetProperty("type", out var type) || type.ValueKind != JsonValueKind.String || type.GetString() != "null"));
            return schema;
        }
        JsonElement Property(string type, string property) => Resolve(Resolve(schemas.GetProperty(type)).GetProperty("properties").GetProperty(property));
        void StringEnum(JsonElement schema, params string[] expected)
        {
            var type = schema.GetProperty("type"); Assert.True(type.ValueKind == JsonValueKind.String ? type.GetString() == "string" : type.EnumerateArray().Any(x => x.GetString() == "string"));
            Assert.Equal(expected, schema.GetProperty("enum").EnumerateArray().Where(x => x.ValueKind != JsonValueKind.Null).Select(x => x.GetString()));
        }
        StringEnum(Property("SalesInvoiceDto", "documentStatus"), "Draft", "Approved", "Issued", "Cancelled");
        StringEnum(Property("SalesInvoiceDto", "ksefStatus"), "NotRequired", "Pending", "Processing", "Accepted", "Rejected", "ActionRequired");
        StringEnum(Property("SalesInvoiceDraftDto", "vatMethod"), "PerLineNet", "PerLineGross", "ByNetTotals", "ByGrossTotals");
        StringEnum(Property("DiscountDto", "kind"), "Percent", "Amount", "UnitAmount");
        Assert.True(schemas.GetProperty("SalesInvoiceDto").GetProperty("properties").TryGetProperty("resultsBeforeGlobalDiscount", out _));
        Assert.True(schemas.GetProperty("SalesInvoiceDto").GetProperty("properties").TryGetProperty("calculationIssues", out _));
        var money = Property("SalesInvoiceLineDto", "unitPrice"); Assert.True(money.TryGetProperty("type", out var moneyType), money.GetRawText()); Assert.True(moneyType.ValueKind == JsonValueKind.String ? moneyType.GetString() == "string" : moneyType.EnumerateArray().Any(x => x.GetString() == "string"));
        var paths = root.GetProperty("paths");
        foreach (var (path, method) in new[] { ("/api/sales-invoices", "post"), ("/api/sales-invoices/{id}/save-and-approve", "post"), ("/api/sales-invoices/{id}/history", "get"), ("/api/sales-invoices/{id}/status", "get"), ("/api/sales-invoices/{id}/operations/{operation}", "get"), ("/api/tenants/{tenantId}/users/{userId}/permissions/{permission}", "put") })
            Assert.True(paths.GetProperty(path).TryGetProperty(method, out _));
        var create = paths.GetProperty("/api/sales-invoices").GetProperty("post");
        var requestSchema = Resolve(create.GetProperty("requestBody").GetProperty("content").GetProperty("application/json").GetProperty("schema"));
        Assert.True(requestSchema.GetProperty("properties").TryGetProperty("operationId", out _)); Assert.True(requestSchema.GetProperty("properties").TryGetProperty("invoiceId", out _)); Assert.True(requestSchema.GetProperty("properties").TryGetProperty("data", out _));
        Assert.True(create.GetProperty("responses").TryGetProperty("201", out _)); Assert.True(create.GetProperty("responses").TryGetProperty("202", out _));
        var tenant = await f.CreateTenantAsync(); var browser = f.Browser(); using var login = await browser.LoginAsync(); await browser.CsrfAsync(); var invoice = await CreateSalesAsync(browser, tenant);
        using var actual = await browser.SendAsync(HttpMethod.Get, $"/api/sales-invoices/{invoice.Id}", tenantId: tenant); using var json = JsonDocument.Parse(await actual.Content.ReadAsStringAsync());
        Assert.Contains(json.RootElement.GetProperty("documentStatus").GetString(), Property("SalesInvoiceDto", "documentStatus").GetProperty("enum").EnumerateArray().Select(x => x.GetString()));
    }
}
