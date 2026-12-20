using System.Globalization;
using xKsef.Domain.SalesInvoices.Calculation;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace xKsef.Domain.SalesInvoices.History;

public enum SalesInvoiceEventKind { Created = 0, Approved = 1, ApprovalRevoked = 2, Issued = 3, IssuedEdited = 4, Cancelled = 5, IssueModeChanged = 6, TechnicalCorrection = 7 }
public sealed record PendingSalesInvoiceEvent(Guid Id, SalesInvoiceEventKind Kind, int Revision, DateTimeOffset At, string ActorId, Guid? OperationId, string? Before, string? After);
public sealed record HistoryLineResult(Guid Id, int Ordinal, decimal? Net, decimal? Vat, decimal? Gross, decimal? VatPln, decimal DiscountAllocation, decimal RoundingAdjustment, VatAmountOrigin? VatOrigin, decimal? BaseAdjustment);
public sealed record HistoryTaxResult(string TaxCode, decimal Net, decimal Vat, decimal Gross, decimal VatPln, VatCalculationDetails? Details);
public sealed record SalesInvoiceHistoryImage(
    [property: JsonRequired] int Version, [property: JsonRequired] Guid TenantId, [property: JsonRequired] Guid InvoiceId,
    [property: JsonRequired] int Revision, [property: JsonRequired] SalesInvoiceDraft Data,
    [property: JsonRequired] DocumentStatus DocumentStatus, [property: JsonRequired] KsefStatus? KsefStatus,
    [property: JsonRequired] InvoiceIssueMode? IssueMode, [property: JsonRequired] InvoiceIssueMode? OriginalIssueMode,
    [property: JsonRequired] bool IsKsefRequired, string? InvoiceNumber, string? KsefNumber, Guid? ReservationId, Guid? ApprovalId,
    [property: JsonRequired] string CalculationVersion, [property: JsonRequired] bool CalculationComplete,
    decimal? Net, decimal? Vat, decimal? Gross, decimal? VatPln, decimal GlobalDiscount,
    [property: JsonRequired] IReadOnlyList<HistoryLineResult> Lines, [property: JsonRequired] IReadOnlyList<HistoryTaxResult> Taxes,
    InvoiceSettlementAmounts? Settlement, IReadOnlyList<string>? AcceptedWarnings = null,
    [property: JsonRequired] IReadOnlyList<InvoiceActionReason>? ActionReasons = null,
    [property: JsonRequired] Guid? ActiveOperationId = null, [property: JsonRequired] Guid? LastCompletedOperationId = null,
    [property: JsonRequired] Guid? PendingReservationId = null, [property: JsonRequired] string? PendingNumber = null,
    [property: JsonRequired] InvoiceIssueMode? SubmissionMode = null, [property: JsonRequired] bool HasUncertainOutcome = false);

/// <summary>Internal full business snapshot, never an XML/PDF export or public API contract.</summary>
public static class SalesInvoiceHistoryJson
{
    private static readonly JsonSerializerOptions Options = CreateOptions();
    private static JsonSerializerOptions CreateOptions()
    {
        var options = new JsonSerializerOptions { UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow, MaxDepth = 128 };
        options.Converters.Add(new ExactHistoryDecimalConverter()); return options;
    }
    public static string Capture(SalesInvoice invoice) => JsonSerializer.Serialize(new SalesInvoiceHistoryImage(invoice.Lines.Any(l => l.SourceProductId is not null) ? 2 : 1, invoice.TenantId, invoice.Id, invoice.Revision, invoice.ToDraft(),
        invoice.DocumentStatus, invoice.KsefStatus, invoice.InvoiceIssueMode, invoice.OriginalIssueMode, invoice.IsKsefRequired, invoice.InvoiceNumber, invoice.KsefNumber,
        invoice.FinalNumberReservationId, invoice.CurrentApprovalId, invoice.CalculationVersion, invoice.CalculationComplete, invoice.NetAmount, invoice.VatAmount, invoice.GrossAmount,
        invoice.VatAmountPln, invoice.GlobalDiscountAmount,
        invoice.Lines.OrderBy(x => x.Ordinal).ThenBy(x => x.Id).Select(x => new HistoryLineResult(x.Id, x.Ordinal, x.NetAmount, x.VatAmount, x.GrossAmount, x.VatAmountPln, x.GlobalDiscountAllocation, x.VatRoundingAdjustment, x.VatAmountOrigin, x.VatBaseRoundingAdjustment)).ToArray(),
        invoice.TaxSummaries.OrderBy(x => x.TaxCode, StringComparer.Ordinal).Select(x => new HistoryTaxResult(x.TaxCode, x.NetAmount, x.VatAmount, x.GrossAmount, x.VatAmountPln, x.CalculationDetails)).ToArray(), invoice.SettlementAmounts,
        ActionReasons: invoice.ActionReasons, ActiveOperationId: invoice.ActiveOperationId, LastCompletedOperationId: invoice.LastCompletedOperationId,
        PendingReservationId: invoice.PendingNumberReservationId, PendingNumber: invoice.PendingInvoiceNumber, SubmissionMode: invoice.SubmissionMode, HasUncertainOutcome: invoice.HasUncertainOutcome), Options);
    public static SalesInvoiceHistoryImage Read(string json)
    {
        using var document = JsonDocument.Parse(json);
        if (!document.RootElement.TryGetProperty("Data", out var data) || data.ValueKind != JsonValueKind.Object) throw new JsonException("Brak danych snapshotu.");
        foreach (var property in typeof(SalesInvoiceDraft).GetProperties())
            // Version 1 predates reference metadata; null references are omitted when writing.
            if (property.Name is not (nameof(SalesInvoiceDraft.CurrencyReference) or nameof(SalesInvoiceDraft.ProductSelectionContexts) or nameof(SalesInvoiceDraft.ProductCopySources)))
            if (!data.TryGetProperty(property.Name, out _)) throw new JsonException("Niekompletny format snapshotu: " + property.Name);
        var value = JsonSerializer.Deserialize<SalesInvoiceHistoryImage>(json, Options) ?? throw new JsonException("Brak snapshotu.");
        RequireCompleteShape(document.RootElement, JsonSerializer.SerializeToElement(value, Options));
        if (value.Version is not (1 or 2) || value.TenantId == Guid.Empty || value.InvoiceId == Guid.Empty || value.Data is null || value.Lines is null || value.Taxes is null || value.Revision <= 0 || string.IsNullOrWhiteSpace(value.CalculationVersion)
            || value.Data.Lines is null || value.Data.Lines.Any(x => x is null) || value.Lines.Any(x => x is null || x.Id == Guid.Empty || x.Ordinal <= 0) || value.Lines.Count != value.Data.Lines.Count || value.Lines.Select(x => x.Id).Distinct().Count() != value.Lines.Count
            || !value.Lines.Select(x => x.Id).ToHashSet().SetEquals(value.Data.Lines.Select(x => x.Id))
            || !SalesInvoiceState.IsValid(value.DocumentStatus, value.KsefStatus, value.IssueMode, value.IsKsefRequired, value.InvoiceNumber, value.KsefNumber)) throw new JsonException("Nieobsługiwany lub nieprawidłowy snapshot historii.");
        if (value.Version == 1 && value.Data.Lines.Any(l => l.SourceProductId is not null || l.ProductSourceSnapshot is not null)) throw new JsonException("Product sources require history version 2.");
        foreach (var line in value.Data.Lines)
        {
            if ((line.SourceProductId is null) != (line.ProductSourceSnapshot is null) || line.SourceSelection is not null || line.CopySourceLineId is not null) throw new JsonException("Invalid persisted product source.");
            line.ProductSourceSnapshot?.Validate(line.SourceProductId);
        }
        if (value.Data.ProductSelectionContexts is not null || value.Data.ProductCopySources is not null) throw new JsonException("Source commands are not historical data.");
        return value;
    }
    private static void RequireCompleteShape(JsonElement stored, JsonElement shape)
    {
        // Missing nullable amounts and nested input fields must not silently become defaults.
        if (shape.ValueKind == JsonValueKind.Object)
            foreach (var property in shape.EnumerateObject())
            {
                if (!stored.TryGetProperty(property.Name, out var child)) throw new JsonException("Niekompletny format snapshotu: " + property.Name);
                RequireCompleteShape(child, property.Value);
            }
        else if (shape.ValueKind == JsonValueKind.Array)
            for (var index = 0; index < shape.GetArrayLength(); index++) RequireCompleteShape(stored[index], shape[index]);
    }
    private sealed class ExactHistoryDecimalConverter : JsonConverter<decimal>
    {
        public override void Write(Utf8JsonWriter writer, decimal value, JsonSerializerOptions options) => writer.WriteStringValue(value.ToString(CultureInfo.InvariantCulture));
        public override decimal Read(ref Utf8JsonReader reader, Type type, JsonSerializerOptions options)
        {
            if (reader.TokenType != JsonTokenType.String) throw new JsonException("Oczekiwano dokładnej liczby dziesiętnej.");
            var text = reader.GetString()!;
            if (!decimal.TryParse(text, NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out var value)) throw new JsonException("Nieprawidłowa liczba.");
            static string Canonical(string input)
            {
                var parts = input.TrimStart('+').Split('.'); var number = parts[0].TrimStart('0');
                if (number is "" or "-") number += "0";
                return number + (parts.Length == 2 && parts[1].TrimEnd('0').Length > 0 ? "." + parts[1].TrimEnd('0') : "");
            }
            if (Canonical(text) != value.ToString("0.############################", CultureInfo.InvariantCulture) && !(value == 0 && text.TrimStart('-').All(x => x is '0' or '.'))) throw new JsonException("Utrata dokładności liczby.");
            return value;
        }
    }
}
