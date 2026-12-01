using System.Text.Json.Nodes;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;
using xKsef.Contracts.SalesInvoices;

namespace xKsef.Api.Controllers;

public sealed class SalesInvoiceEnumSchemaTransformer : IOpenApiSchemaTransformer
{
    public Task TransformAsync(OpenApiSchema schema, OpenApiSchemaTransformerContext context, CancellationToken cancellationToken)
    {
        Apply(schema, context.JsonPropertyInfo); ApplyFinancialScalar(schema, context.JsonTypeInfo.Type); return Task.CompletedTask;
    }
    public static void ApplyFinancialScalar(OpenApiSchema schema, Type type)
    {
        if ((Nullable.GetUnderlyingType(type) ?? type) != typeof(ExactDecimal)) return;
        schema.Type = JsonSchemaType.String | (Nullable.GetUnderlyingType(type) is not null ? JsonSchemaType.Null : 0);
        schema.Format = "decimal"; schema.Pattern = @"^[+-]?(?:[0-9]+(?:\.[0-9]*)?|\.[0-9]+)$";
    }
    public static void Apply(OpenApiSchema schema, JsonPropertyInfo? property)
    {
        var converter = property?.CustomConverter as SalesInvoiceWireEnumConverter;
        if (converter is null && property?.AttributeProvider?.GetCustomAttributes(typeof(JsonConverterAttribute), true).SingleOrDefault() is JsonConverterAttribute attribute
            && attribute.ConverterType is { } type && typeof(SalesInvoiceWireEnumConverter).IsAssignableFrom(type)) converter = (SalesInvoiceWireEnumConverter)Activator.CreateInstance(type)!;
        if (converter is null) return;
        var nullable = Nullable.GetUnderlyingType(property!.PropertyType) is not null;
        schema.Type = JsonSchemaType.String | (nullable ? JsonSchemaType.Null : 0); schema.Format = null;
        schema.Enum = converter.Names.Select(x => (JsonNode)JsonValue.Create(x)!).ToList();
        if (nullable) schema.Enum.Add(null!);
    }
}
