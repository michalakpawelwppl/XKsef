using System.Text.Json;
using System.Text.Json.Serialization;

namespace xKsef.Contracts.Tenants;

[JsonConverter(typeof(SellerProfileOptionalConverterFactory))]
public readonly record struct SellerProfileOptional<T>(bool IsPresent, T? Value);

public sealed class SellerProfileOptionalConverterFactory : JsonConverterFactory
{
    public override bool CanConvert(Type type) => type.IsGenericType && type.GetGenericTypeDefinition() == typeof(SellerProfileOptional<>);
    public override JsonConverter CreateConverter(Type type, JsonSerializerOptions options) => (JsonConverter)Activator.CreateInstance(typeof(OptionalConverter<>).MakeGenericType(type.GetGenericArguments()))!;
    private sealed class OptionalConverter<T> : JsonConverter<SellerProfileOptional<T>>
    {
        public override SellerProfileOptional<T> Read(ref Utf8JsonReader reader, Type type, JsonSerializerOptions options) => new(true, JsonSerializer.Deserialize<T>(ref reader, options));
        public override void Write(Utf8JsonWriter writer, SellerProfileOptional<T> value, JsonSerializerOptions options) => JsonSerializer.Serialize(writer, value.Value, options);
    }
}
[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record SellerProfileAddressPatch
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)] public SellerProfileOptional<string> CountryCode { get; init; }
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)] public SellerProfileOptional<string> Line1 { get; init; }
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)] public SellerProfileOptional<string> Line2 { get; init; }
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)] public SellerProfileOptional<string> Gln { get; init; }
}
[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record SellerProfileContactDto(string? Email, string? Phone);
[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record SellerProfilePatch
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)] public SellerProfileOptional<string> Name { get; init; }
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)] public SellerProfileOptional<SellerProfileAddressPatch> Address { get; init; }
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)] public SellerProfileOptional<SellerProfileAddressPatch> CorrespondenceAddress { get; init; }
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)] public SellerProfileOptional<IReadOnlyList<SellerProfileContactDto>> Contacts { get; init; }
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)] public SellerProfileOptional<string> Eori { get; init; }
}
[JsonConverter(typeof(SellerProfileWriteConverter))]
public sealed record SellerProfileWriteRequest(string? ExpectedVersion, SellerProfilePatch Data);
public sealed class SellerProfileWriteConverter : JsonConverter<SellerProfileWriteRequest>
{
    public override SellerProfileWriteRequest Read(ref Utf8JsonReader reader, Type type, JsonSerializerOptions options)
    {
        using var document = JsonDocument.ParseValue(ref reader);
        void Duplicates(JsonElement element)
        {
            if (element.ValueKind == JsonValueKind.Object)
            {
                var names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                foreach (var property in element.EnumerateObject()) { if (!names.Add(property.Name)) throw new JsonException("Duplicate member."); Duplicates(property.Value); }
            }
            else if (element.ValueKind == JsonValueKind.Array) foreach (var item in element.EnumerateArray()) Duplicates(item);
        }
        var root = document.RootElement; Duplicates(root);
        if (root.ValueKind != JsonValueKind.Object) throw new JsonException("Expected object.");
        string? version = null; SellerProfilePatch? data = null; var versionPresent = false;
        foreach (var property in root.EnumerateObject())
        {
            if (property.Name.Equals("expectedVersion", StringComparison.OrdinalIgnoreCase))
            {
                versionPresent = true;
                if (property.Value.ValueKind is not (JsonValueKind.String or JsonValueKind.Null)) throw new JsonException("Invalid version type.");
                version = property.Value.ValueKind == JsonValueKind.Null ? null : property.Value.GetString();
            }
            else if (property.Name.Equals("data", StringComparison.OrdinalIgnoreCase)) data = property.Value.Deserialize<SellerProfilePatch>(options);
            else throw new JsonException("Unknown member.");
        }
        if (!versionPresent || data is null) throw new JsonException("Expected version and data.");
        return new(version, data);
    }
    public override void Write(Utf8JsonWriter writer, SellerProfileWriteRequest value, JsonSerializerOptions options)
    {
        writer.WriteStartObject(); writer.WriteString("expectedVersion", value.ExpectedVersion); writer.WritePropertyName("data"); JsonSerializer.Serialize(writer, value.Data, options); writer.WriteEndObject();
    }
}
public sealed record SellerProfileAddressDto(string CountryCode, string? Line1, string? Line2, string? Gln);
public sealed record SellerProfileDataDto(string? Name, SellerProfileAddressDto? Address, SellerProfileAddressDto? CorrespondenceAddress, IReadOnlyList<SellerProfileContactDto> Contacts, string? Eori);
public sealed record SellerProfileDto(string Status, SellerProfileDataDto? Data, string? Version, string Nip, bool CanManage, int DataFormatVersion = 1, string? SuggestedName = null);
public sealed record SellerProfileSourceDto(string Status, SellerProfileDataDto? Data, string? SourceVersion, string Nip, int DataFormatVersion = 1);
