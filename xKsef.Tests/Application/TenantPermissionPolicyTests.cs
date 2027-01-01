using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using xKsef.Application.Tenants;
using xKsef.Contracts.SalesInvoices;
using xKsef.Domain.Tenants;

namespace xKsef.Tests.Application;

public sealed class TenantPermissionPolicyTests
{
    [Theory]
    [InlineData("Admin", "SalesInvoices.Approve", "Inherit", true)]
    [InlineData("Admin", "SalesInvoices.Approve", "Deny", false)]
    [InlineData("Admin", "SalesInvoices.Approve", "Allow", true)]
    [InlineData("User", "SalesInvoices.Approve", "Inherit", false)]
    [InlineData("User", "SalesInvoices.Approve", "Allow", true)]
    [InlineData("User", "SalesInvoices.Approve", "Deny", false)]
    [InlineData("User", "SalesInvoices.Read", "Inherit", true)]
    [InlineData("User", "SalesInvoices.EditDraft", "Inherit", true)]
    [InlineData("User", "SalesInvoices.DeleteDraft", "Inherit", true)]
    [InlineData("User", "SalesInvoices.Issue", "Inherit", false)]
    [InlineData("User", "SalesInvoices.Unapprove", "Inherit", false)]
    [InlineData("User", "SalesInvoices.Diagnostics", "Inherit", false)]
    [InlineData("User", "InvoiceNumberSeries.Manage", "Inherit", false)]
    [InlineData("Admin", "SalesInvoices.Diagnostics", "Inherit", true)]
    [InlineData("Unknown", "SalesInvoices.Read", "Allow", false)]
    public void RoleAndExplicitOverrideResolveIndependently(string role, string permission, string value, bool expected)
    {
        var overrides = new Dictionary<string, TenantPermissionOverrideValue> { [permission] = Enum.Parse<TenantPermissionOverrideValue>(value) };
        Assert.Equal(expected, TenantPermissionPolicy.Allows([role], overrides, permission));
        Assert.False(TenantPermissionPolicy.Allows([], overrides, permission));
        Assert.False(TenantPermissionPolicy.Allows([role], overrides, "Unknown"));
    }
    [Theory]
    [InlineData("Admin")]
    [InlineData("User")]
    public void ReadDenyBlocksDocumentRightsIncludingExplicitAllows(string role)
    {
        var overrides = TenantPermissions.Business.ToDictionary(x => x, _ => TenantPermissionOverrideValue.Allow);
        overrides[TenantPermissions.SalesInvoicesRead] = TenantPermissionOverrideValue.Deny;
        foreach (var permission in TenantPermissions.Business.Where(x => x.StartsWith("SalesInvoices.", StringComparison.Ordinal)))
            Assert.False(TenantPermissionPolicy.Allows([role], overrides, permission));
        Assert.True(TenantPermissionPolicy.Allows([role], overrides, TenantPermissions.InvoiceNumberSeriesManage));
        Assert.True(TenantPermissionPolicy.Allows([role], overrides, TenantPermissions.SellerProfileManage));
    }
    [Fact]
    public void AdministratorRetainsPermissionAdministrationEvenWhenBusinessReadIsDenied()
    {
        var overrides = new Dictionary<string, TenantPermissionOverrideValue> { [TenantPermissions.SalesInvoicesRead] = TenantPermissionOverrideValue.Deny, [TenantPermissions.PermissionsManage] = TenantPermissionOverrideValue.Deny };
        Assert.True(TenantPermissionPolicy.Allows(["Admin"], overrides, TenantPermissions.PermissionsManage));
        Assert.False(TenantPermissionPolicy.Allows(["User"], overrides, TenantPermissions.PermissionsManage));
    }
    [Fact]
    public void IssuePermissionDoesNotGrantFutureApprovalOrEditing()
    {
        var overrides = new Dictionary<string, TenantPermissionOverrideValue> { [TenantPermissions.SalesInvoicesIssue] = TenantPermissionOverrideValue.Allow, [TenantPermissions.SalesInvoicesEditDraft] = TenantPermissionOverrideValue.Deny };
        Assert.True(TenantPermissionPolicy.Allows(["User"], overrides, TenantPermissions.SalesInvoicesIssue));
        Assert.False(TenantPermissionPolicy.Allows(["User"], overrides, TenantPermissions.SalesInvoicesApprove));
        Assert.False(TenantPermissionPolicy.Allows(["User"], overrides, TenantPermissions.SalesInvoicesEditDraft));
    }
    [Fact]
    public void SalesInvoiceWireEnumsUseNamesAndRetainExactFinancialStrings()
    {
        var dto = new SalesInvoiceDraftDto { Kind = 0, SaleDateMode = 1, Buyer = new() { SellerStatus = 1 }, Lines = [new() { UnitPrice = new(1.12345678m), Quantity = new(0.000001m) }] };
        var options = new JsonSerializerOptions(JsonSerializerDefaults.Web); var json = JsonSerializer.Serialize(dto, options);
        using var parsed = JsonDocument.Parse(json);
        Assert.Equal("Vat", parsed.RootElement.GetProperty("kind").GetString());
        Assert.Equal("SameAsIssueDate", parsed.RootElement.GetProperty("saleDateMode").GetString());
        Assert.Equal("1.12345678", parsed.RootElement.GetProperty("lines")[0].GetProperty("unitPrice").GetString());
        var restored = JsonSerializer.Deserialize<SalesInvoiceDraftDto>(json, options)!;
        Assert.Equal(dto.SaleDateMode, restored.SaleDateMode); Assert.Equal(dto.Buyer.SellerStatus, restored.Buyer!.SellerStatus); Assert.Equal(dto.Lines[0].Quantity, restored.Lines[0].Quantity);
    }
    [Theory]
    [InlineData("0")]
    [InlineData("\"Unknown\"")]
    [InlineData("\"vat\"")]
    public void InvalidWireEnumIsRejected(string value)
        => Assert.Throws<JsonException>(() => JsonSerializer.Deserialize<SalesInvoiceDraftDto>("{\"kind\":" + value + "}", new JsonSerializerOptions(JsonSerializerDefaults.Web)));

    [Fact]
    public async Task UnexpectedApiFailureNeverReturnsExceptionDetails()
    {
        using var services = new ServiceCollection().AddOptions().BuildServiceProvider();
        var context = new Microsoft.AspNetCore.Http.DefaultHttpContext { RequestServices = services }; context.Request.Path = "/api/sales-invoices"; context.TraceIdentifier = "test-trace";
        await using var output = new MemoryStream(); context.Response.Body = output;
        var handled = await new xKsef.Api.ExceptionHandlers.SalesInvoiceExceptionHandler().TryHandleAsync(context, new InvalidOperationException("SYNTHETIC_DETAIL_MUST_NOT_LEAK"), default);
        Assert.True(handled); Assert.Equal(500, context.Response.StatusCode);
        var text = System.Text.Encoding.UTF8.GetString(output.ToArray()); Assert.DoesNotContain("SYNTHETIC_DETAIL", text); Assert.DoesNotContain("StackTrace", text);
        using var json = JsonDocument.Parse(text); Assert.Equal("UnexpectedError", json.RootElement.GetProperty("code").GetString()); Assert.Equal("test-trace", json.RootElement.GetProperty("traceId").GetString());
    }

    [Fact]
    public void OpenApiUsesTheSameNullableWireEnumNamesAsJson()
    {
        var options = new JsonSerializerOptions(JsonSerializerDefaults.Web) { TypeInfoResolver = new System.Text.Json.Serialization.Metadata.DefaultJsonTypeInfoResolver() };
        var property = options.GetTypeInfo(typeof(SalesInvoiceDto)).Properties.Single(x => x.Name == "ksefStatus");
        var schema = new Microsoft.OpenApi.OpenApiSchema { Type = Microsoft.OpenApi.JsonSchemaType.Integer, Format = "int32" };
        xKsef.Api.Controllers.SalesInvoiceEnumSchemaTransformer.Apply(schema, property);
        Assert.Equal(Microsoft.OpenApi.JsonSchemaType.String | Microsoft.OpenApi.JsonSchemaType.Null, schema.Type); Assert.Null(schema.Format);
        Assert.Contains(schema.Enum!, x => x is null); Assert.Contains(schema.Enum!, x => x is not null && x.GetValue<string>() == "Accepted");
        Assert.Equal(Enum.GetNames<xKsef.Domain.SalesInvoices.KsefStatus>(), schema.Enum!.Where(x => x is not null).Select(x => x.GetValue<string>()));
        var amount = new Microsoft.OpenApi.OpenApiSchema(); xKsef.Api.Controllers.SalesInvoiceEnumSchemaTransformer.ApplyFinancialScalar(amount, typeof(ExactDecimal?));
        Assert.Equal(Microsoft.OpenApi.JsonSchemaType.String | Microsoft.OpenApi.JsonSchemaType.Null, amount.Type); Assert.Equal("decimal", amount.Format); Assert.NotNull(amount.Pattern);
    }

    [Fact]
    public void EveryWireEnumMapMatchesItsDomainNumericIdentities()
    {
        var domain = typeof(xKsef.Domain.SalesInvoices.DocumentStatus).Assembly.GetTypes().Where(x => x.IsEnum && x.Namespace!.StartsWith("xKsef.Domain.SalesInvoices", StringComparison.Ordinal)).ToArray();
        var converters = typeof(SalesInvoiceWireEnumConverter).Assembly.GetTypes().Where(x => !x.IsAbstract && typeof(SalesInvoiceWireEnumConverter).IsAssignableFrom(x));
        foreach (var type in converters)
        {
            var expected = domain.Single(x => x.Name == type.Name.Replace("WireConverter", "", StringComparison.Ordinal));
            var converter = (SalesInvoiceWireEnumConverter)Activator.CreateInstance(type)!;
            Assert.Equal(Enum.GetNames(expected), converter.Names);
            var options = new JsonSerializerOptions(); options.Converters.Add(converter);
            foreach (var value in Enum.GetValues(expected))
            {
                var code = Convert.ToInt32(value); var json = JsonSerializer.Serialize(code, options);
                Assert.Equal("\"" + value + "\"", json); Assert.Equal(code, JsonSerializer.Deserialize<int>(json, options));
            }
        }
    }
}
