using System.Globalization;
using System.Numerics;
using System.Security.Cryptography;
using System.Text.Json;

namespace xKsef.Application.SalesInvoices.Operations;

public static class SalesInvoiceOperationHash
{
    public const string Version = "sales-invoice/v2";
    public static string VersionFor(SalesInvoiceOperationCommand command) => HasProducts(command) ? "sales-invoice/v4" : HasReferences(command) ? "sales-invoice/v3" : Version;
    private static xKsef.Domain.SalesInvoices.SalesInvoiceDraft? Draft(SalesInvoiceOperationCommand c) => c.Parameters is SalesInvoiceSaveApproveInput input ? input.Data : c.Parameters as xKsef.Domain.SalesInvoices.SalesInvoiceDraft;
    private static bool HasProducts(SalesInvoiceOperationCommand c) => Draft(c) is { } d && (d.ProductCopySources is not null || d.ProductSelectionContexts is not null || d.Lines?.Any(l => l is not null && (l.SourceProductId is not null || l.ProductSourceSnapshot is not null || l.SourceSelection is not null || l.CopySourceLineId is not null)) == true);
    private static bool HasReferences(SalesInvoiceOperationCommand c) => Draft(c) is { } d && (d.CurrencyReference is not null || d.Lines?.Any(l => l is not null && (l.VatReference is not null || l.ExemptionReference is not null || l.ExemptionMode is not null || l.ExemptionReferenceId is not null || l.TaxSelectionOrigin is not null)) == true);
    public static void Validate(SalesInvoiceOperationCommand command)
    {
        if (command.TenantId == Guid.Empty || command.OperationId == Guid.Empty || command.InvoiceId == Guid.Empty || !Enum.IsDefined(command.Kind)
            || string.IsNullOrWhiteSpace(command.InitiatorId) || command.ExpectedVersion is { Length: not 8 }) throw new ArgumentException("Invalid operation or version.");
    }
    public static byte[] Compute(SalesInvoiceOperationCommand command, string? version = null)
    {
        Validate(command);
        version ??= VersionFor(command);
        if (version is "sales-invoice/v1" or "sales-invoice/v2" && HasReferences(command)) throw new SalesInvoiceOperationConflictException("UnsupportedHashVersion");
        if (version != "sales-invoice/v4" && HasProducts(command)) throw new SalesInvoiceOperationConflictException("UnsupportedHashVersion");
        // Dispatch by the persisted version on replay. Do not fall back to the current version.
        return version switch
        {
            "sales-invoice/v1" => ComputeV1(command),
            "sales-invoice/v2" => ComputeV2(command),
            "sales-invoice/v3" => ComputeV3(command),
            "sales-invoice/v4" => ComputeV4(command),
            _ => throw new SalesInvoiceOperationConflictException("UnsupportedHashVersion")
        };
    }
    private static byte[] ComputeV4(SalesInvoiceOperationCommand command)
    {
        var d = Draft(command);
        return ComputeCanonical(JsonSerializer.SerializeToElement(new { Version = "sales-invoice/v4", Previous = Convert.ToHexString(ComputeV3(command)), d?.ProductSelectionContexts, d?.ProductCopySources,
            Lines = d?.Lines?.Select(l => l is null ? null : new { l.Id, l.SourceProductId, l.ProductSourceSnapshot, l.SourceSelection, l.CopySourceLineId }).ToArray() }));
    }
    private static byte[] ComputeV3(SalesInvoiceOperationCommand command)
    {
        var d = Draft(command);
        var fields = JsonSerializer.SerializeToElement(new { Version = "sales-invoice/v3", Previous = Convert.ToHexString(ComputeV2(command)), d?.CurrencyReference,
            Lines = d?.Lines?.Select(l => l is null ? null : new { l.Id, l.VatReference, l.ExemptionReference, l.ExemptionMode, l.ExemptionReferenceId, l.TaxSelectionOrigin }).ToArray() });
        return ComputeCanonical(fields);
    }
    private static byte[] ComputeV2(SalesInvoiceOperationCommand command)
    {
        var revision = "";
        var kind = (int)command.Kind;
        if (command.Parameters is SalesInvoiceSaveApproveInput input)
        {
            revision = input.Revision.ToString(CultureInfo.InvariantCulture);
            command = command with { Kind = xKsef.Domain.SalesInvoices.Operations.SalesInvoiceOperationKind.Create, Parameters = input.Data };
        }
        var text = "sales-invoice/v2|" + kind.ToString(CultureInfo.InvariantCulture) + "|" + revision + "|" + Convert.ToHexString(ComputeV1(command));
        return SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(text));
    }
    private static byte[] ComputeV1(SalesInvoiceOperationCommand command)
    {
        if ((int)command.Kind > 3) throw new SalesInvoiceOperationConflictException("UnsupportedHashVersion");
        const string version = "sales-invoice/v1";
        var parameters = SalesInvoiceOperationV1.Parameters(command.Parameters);
        var input = new Dictionary<string, object?> { ["Version"] = version, ["Kind"] = (int)command.Kind, ["InvoiceId"] = command.InvoiceId,
            ["ExpectedVersion"] = command.ExpectedVersion is null ? null : Convert.ToBase64String(command.ExpectedVersion), ["Parameters"] = parameters };
        using var stream = new MemoryStream(); using (var writer = new Utf8JsonWriter(stream)) WriteV1Value(writer, input);
        return SHA256.HashData(stream.ToArray());
    }
    private static void WriteV1Value(Utf8JsonWriter writer, object? value)
    {
        switch (value)
        {
            case null: writer.WriteNullValue(); break;
            case IReadOnlyDictionary<string, object?> fields:
                writer.WriteStartObject(); foreach (var field in fields.OrderBy(x => x.Key, StringComparer.Ordinal)) { writer.WritePropertyName(field.Key); WriteV1Value(writer, field.Value); } writer.WriteEndObject(); break;
            case object?[] items: writer.WriteStartArray(); foreach (var item in items) WriteV1Value(writer, item); writer.WriteEndArray(); break;
            case JsonElement json: Write(writer, json); break;
            case string text: writer.WriteStringValue(text); break;
            case Guid id: writer.WriteStringValue(id.ToString("D")); break;
            case DateOnly date: writer.WriteStringValue(date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)); break;
            case DateTimeOffset date: writer.WriteStringValue(date.ToString("O", CultureInfo.InvariantCulture)); break;
            case bool flag: writer.WriteBooleanValue(flag); break;
            case Enum code: writer.WriteNumberValue(Convert.ToInt32(code, CultureInfo.InvariantCulture)); break;
            case decimal number: writer.WriteRawValue(number.ToString("G29", CultureInfo.InvariantCulture)); break;
            case BigInteger number: writer.WriteRawValue(number.ToString(CultureInfo.InvariantCulture)); break;
            case int number: writer.WriteNumberValue(number); break;
            default: throw new ArgumentException("Unsupported v1 scalar.");
        }
    }
    internal static byte[] ComputeCanonical(JsonElement input)
    {
        using var stream = new MemoryStream(); using (var writer = new Utf8JsonWriter(stream)) Write(writer, input);
        return SHA256.HashData(stream.ToArray());
    }
    private static void Write(Utf8JsonWriter writer, JsonElement value)
    {
        switch (value.ValueKind)
        {
            case JsonValueKind.Object:
                writer.WriteStartObject();
                var properties = value.EnumerateObject().ToArray();
                if (properties.Select(x => x.Name).Distinct(StringComparer.Ordinal).Count() != properties.Length) throw new ArgumentException("Powtórzone pole danych operacji.");
                foreach (var property in properties.OrderBy(x => x.Name, StringComparer.Ordinal)) { writer.WritePropertyName(property.Name); Write(writer, property.Value); }
                writer.WriteEndObject(); break;
            case JsonValueKind.Array:
                writer.WriteStartArray(); foreach (var item in value.EnumerateArray()) Write(writer, item); writer.WriteEndArray(); break;
            case JsonValueKind.Number:
                // Exact integers (including PaymentTerm BigInteger) and decimals; never pass through double.
                var text = value.GetRawText(); var exponentAt = text.IndexOfAny(['e', 'E']);
                var exponent = exponentAt < 0 ? 0 : int.Parse(text[(exponentAt + 1)..], CultureInfo.InvariantCulture);
                if (Math.Abs((long)exponent) > 10000) throw new ArgumentException("Zbyt duży wykładnik liczby.");
                var mantissa = exponentAt < 0 ? text : text[..exponentAt]; var dot = mantissa.IndexOf('.');
                var scale = (dot < 0 ? 0 : mantissa.Length - dot - 1) - exponent;
                var coefficient = BigInteger.Parse(mantissa.Replace(".", ""), CultureInfo.InvariantCulture);
                if (scale < 0) { coefficient *= BigInteger.Pow(10, -scale); scale = 0; }
                while (scale > 0 && coefficient % 10 == 0) { coefficient /= 10; scale--; }
                var digits = BigInteger.Abs(coefficient).ToString(CultureInfo.InvariantCulture).PadLeft(scale + 1, '0');
                writer.WriteRawValue((coefficient.Sign < 0 ? "-" : "") + (scale == 0 ? digits : digits.Insert(digits.Length - scale, "."))); break;
            default: value.WriteTo(writer); break;
        }
    }
}

public sealed record SalesInvoiceSaveApproveInput(xKsef.Domain.SalesInvoices.SalesInvoiceDraft Data, int Revision);
