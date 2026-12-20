using System.Text.Json;
using System.Text.Json.Serialization;
using xKsef.Domain.SalesInvoices;

namespace xKsef.Application.SalesInvoices.Snapshots;

public sealed class ApprovedProductSourceConverter : JsonConverter<ProductSourceSnapshot>
{
    private static readonly JsonSerializerOptions Options = Create();
    private static JsonSerializerOptions Create()
    {
        var options = new JsonSerializerOptions { UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow };
        options.Converters.Add(new DecimalString()); return options;
    }
    public override ProductSourceSnapshot? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        var value = JsonSerializer.Deserialize<ProductSourceSnapshot>(ref reader, Options);
        value?.Validate(value.ProductId); return value;
    }
    public override void Write(Utf8JsonWriter writer, ProductSourceSnapshot value, JsonSerializerOptions options) => JsonSerializer.Serialize(writer, value, Options);
    private sealed class DecimalString : JsonConverter<decimal>
    {
        public override decimal Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) => new SnapshotDecimalConverter().Read(ref reader, typeof(SnapshotDecimal), options).Value;
        public override void Write(Utf8JsonWriter writer, decimal value, JsonSerializerOptions options) => new SnapshotDecimalConverter().Write(writer, new(value), options);
    }
}
