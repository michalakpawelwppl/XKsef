using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace xKsef.Contracts.SalesInvoices;

[JsonConverter(typeof(ExactDecimalConverter))]
public readonly record struct ExactDecimal(decimal Value)
{
    public static implicit operator ExactDecimal(decimal value) => new(value);
}

public sealed class ExactDecimalConverter : JsonConverter<ExactDecimal>
{
    public override ExactDecimal Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType != JsonTokenType.String || !decimal.TryParse(reader.GetString(), NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out var value))
            throw new JsonException("Kwota musi być ciągiem dziesiętnym z kropką, bez notacji wykładniczej.");
        // decimal.TryParse can silently round a longer fractional part. Reject any lossy input.
        var raw = reader.GetString()!;
        var point = raw.IndexOf('.');
        if (point >= 0 && raw.Length - point - 1 > 28) throw new JsonException("Zbyt duża skala wartości decimal.");
        var normalized = raw.TrimStart('+');
        var parts = normalized.Split('.');
        var canonicalInput = parts[0].TrimStart('0');
        if (canonicalInput == "" || canonicalInput == "-") canonicalInput += "0";
        if (parts.Length == 2 && parts[1].TrimEnd('0').Length > 0) canonicalInput += "." + parts[1].TrimEnd('0');
        var canonicalValue = value.ToString("0.############################", CultureInfo.InvariantCulture);
        if (canonicalInput != canonicalValue && !(value == 0 && normalized.TrimStart('-').All(c => c is '0' or '.')))
            throw new JsonException("Wartość nie mieści się dokładnie w decimal.");
        return new(value);
    }
    public override void Write(Utf8JsonWriter writer, ExactDecimal value, JsonSerializerOptions options) => writer.WriteStringValue(value.Value.ToString(CultureInfo.InvariantCulture));
}

public sealed record DiscountDto([property: JsonConverter(typeof(DiscountKindWireConverter))] int Kind, [property: JsonRequired] ExactDecimal? Value);
public sealed record SalesInvoiceFormSeriesDto(Guid Id, string Name, bool IsDefault);
public sealed record SalesInvoiceFormOptionsDto(InvoicePartyDto Seller, IReadOnlyList<SalesInvoiceFormSeriesDto> Series, IReadOnlyList<string> Currencies, IReadOnlyList<string> TaxCodes, IReadOnlyList<SalesInvoiceActionDto> AllowedActions, string? DefaultTaxCode = null, string? DefaultTaxOrigin = null, xKsef.Contracts.ReferenceData.ReferenceCatalogDto? ReferenceCatalog = null, InvoiceExemptionBasisDto? DefaultExemption = null, xKsef.Contracts.Tenants.SellerProfileSourceDto? SellerSource = null);
public sealed record PreviewSalesInvoiceRequest([property: JsonRequired] [param: System.ComponentModel.DataAnnotations.Required] SalesInvoiceDraftDto Draft);
public sealed record PreviewSalesInvoiceGroupDto(string TaxCode, ExactDecimal Net, ExactDecimal Vat, ExactDecimal Gross, ExactDecimal? VatPln);
public sealed record PreviewSalesInvoiceResponse(string CalculationVersion, bool IsComplete, bool ResultsBeforeGlobalDiscount, SalesInvoiceTotalsDto Totals, IReadOnlyList<SalesInvoiceLineResultDto> Lines, IReadOnlyList<PreviewSalesInvoiceGroupDto> TaxSummaries, IReadOnlyList<SalesInvoiceIssueDto> Issues);
public sealed record InvoiceAddressDto(string CountryCode, string Line1, string? Line2 = null, string? Gln = null);
public sealed record InvoiceContactDto(string? Email, string? Phone);
[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record InvoicePartyDto
{
    public string? Name { get; init; }
    [JsonConverter(typeof(TaxIdentifierKindWireConverter))] public int IdentifierKind { get; init; }
    public string? Identifier { get; init; }
    public string? IdentifierCountryCode { get; init; }
    public InvoiceAddressDto? Address { get; init; }
    public InvoiceAddressDto? CorrespondenceAddress { get; init; }
    public IReadOnlyList<InvoiceContactDto> Contacts { get; init; } = [];
    public Guid? SourceContractorId { get; init; }
    public string? Eori { get; init; }
    public string? BuyerLinkKey { get; init; }
    public string? CustomerNumber { get; init; }
    [JsonConverter(typeof(SellerInformationStatusWireConverter))] public int? SellerStatus { get; init; }
    [JsonConverter(typeof(QualificationValueWireConverter))] public int TaxpayerStatus { get; init; }
    public QualificationDecisionDto PlPrefix { get; init; } = new();
}
[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record SalesInvoiceLineDto
{
    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)] public Guid? SourceProductId { get; init; }
    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)] public ProductSourceSnapshotDto? ProductSourceSnapshot { get; init; }
    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)] public IReadOnlyList<ProductSourceSelectionDto>? SourceSelection { get; init; }
    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)] public Guid? CopySourceLineId { get; init; }
    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)] public xKsef.Contracts.ReferenceData.ReferenceValueSnapshotDto? VatReference { get; init; }
    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)] public xKsef.Contracts.ReferenceData.ReferenceValueSnapshotDto? ExemptionReference { get; init; }
    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)] public string? TaxSelectionOrigin { get; init; }
    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)] public string? ExemptionMode { get; init; }
    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)] public string? ExemptionReferenceId { get; init; }

    public Guid Id { get; init; }
    public string? Description { get; init; }
    public string? Unit { get; init; }
    public ExactDecimal? Quantity { get; init; }
    public ExactDecimal? UnitPrice { get; init; }
    [JsonConverter(typeof(PriceBasisWireConverter))] public int PriceBasis { get; init; }
    public string TaxCode { get; init; } = "23";
    public DiscountDto? Discount { get; init; }
    public string? ProductCode { get; init; }
    public string? Gtin { get; init; }
    public string? Pkwiu { get; init; }
    public string? Cn { get; init; }
    public string? Gtu { get; init; }
    public DateOnly? SaleDate { get; init; }
    public InvoiceTaxTreatmentDto? TaxTreatment { get; init; }
    public InvoiceExemptionBasisDto? ExemptionBasis { get; init; }
    [JsonConverter(typeof(InvoiceProcedureCodeWireConverter))] public int? Procedure { get; init; }
    public string? Pkob { get; init; }
    public QualificationDecisionDto Annex15 { get; init; } = new();
    public ExactDecimal? ExciseAmount { get; init; }
}
[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record ExchangeRateDto
{
    public Guid Id { get; init; }
    public string FromCurrency { get; init; } = "EUR";
    public string ToCurrency { get; init; } = "PLN";
    public ExactDecimal Rate { get; init; }
    public ExactDecimal QuotedUnits { get; init; } = new(1m);
    public ExactDecimal? OriginalRate { get; init; }
    [JsonConverter(typeof(ExchangeRateSourceWireConverter))] public int Source { get; init; }
    public string? SourceReference { get; init; }
    public DateOnly? RateDate { get; init; }
    public DateOnly? ReferenceDate { get; init; }
    public string? SelectionRule { get; init; }
    public DateTimeOffset? RetrievedAt { get; init; }
    public bool IsManualOverride { get; init; }
    public string? OverrideReason { get; init; }
    public Guid? OriginalSnapshotId { get; init; }
}
public sealed record PaymentTermDto(DateOnly? DueDate, [property: JsonConverter(typeof(PaymentTermQuantityConverter))] System.Numerics.BigInteger? Quantity = null, string? Unit = null, string? StartingEvent = null);
public sealed record BankAccountDto(string Number, string? Swift = null, string? BankName = null, string? Description = null, [property: JsonConverter(typeof(BankOwnAccountTypeWireConverter))] int? BankOwnAccountType = null);
public sealed record AdditionalDescriptionDto(string Key, string Value, Guid? LineId = null);
public sealed record SalesInvoiceDetailsDto
{
    [JsonConverter(typeof(InvoicePaymentStatusWireConverter))] public int? PaymentStatus { get; init; }
    public DateOnly? PaymentDate { get; init; }
    public IReadOnlyList<PartialPaymentDto> PartialPayments { get; init; } = [];
    public CashDiscountDto? CashDiscount { get; init; }
    public string? PaymentLink { get; init; }
    public string? KsefPaymentId { get; init; }
    public InvoiceSettlementDto? Settlement { get; init; }
    public int Version { get; init; } = 1;
    public int? PaymentMethod { get; init; }
    public string? OtherPaymentDescription { get; init; }
    public IReadOnlyList<PaymentTermDto> PaymentTerms { get; init; } = [];
    public IReadOnlyList<BankAccountDto> BankAccounts { get; init; } = [];
    public IReadOnlyList<BankAccountDto> FactorBankAccounts { get; init; } = [];
    public IReadOnlyList<AdditionalDescriptionDto> AdditionalDescriptions { get; init; } = [];
}
[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record SalesInvoiceDraftDto
{
    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)] public IReadOnlyList<ProductCopySourceDto>? ProductCopySources { get; init; }
    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)] public IReadOnlyList<ProductSelectionContextDto>? ProductSelectionContexts { get; init; }
    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)] public xKsef.Contracts.ReferenceData.ReferenceValueSnapshotDto? CurrencyReference { get; init; }

    public int ModelVersion { get; init; } = 1;
    public string? IssuePlace { get; init; }
    [JsonConverter(typeof(SaleDateModeWireConverter))] public int? SaleDateMode { get; init; }
    public InvoiceSalePeriodDto? SalePeriod { get; init; }
    public IReadOnlyList<InvoiceParticipantDto> Participants { get; init; } = [];
    public SalesInvoiceFa3Dto Fa3 { get; init; } = new();
    public Guid? NumberSeriesId { get; init; }
    [JsonConverter(typeof(SalesInvoiceKindWireConverter))] public int Kind { get; init; }
    public DateOnly? PlannedIssueDate { get; init; }
    public DateOnly? SaleDate { get; init; }
    public string Currency { get; init; } = "PLN";
    [JsonConverter(typeof(VatCalculationMethodWireConverter))] public int VatMethod { get; init; }
    public DiscountDto? GlobalDiscount { get; init; }
    [JsonConverter(typeof(PriceBasisWireConverter))] public int GlobalDiscountBasis { get; init; }
    [JsonConverter(typeof(PdfPresentationLanguageWireConverter))] public int PdfLanguage { get; init; }
    public string? Notes { get; init; }
    public InvoicePartyDto? Seller { get; init; }
    public InvoicePartyDto? Buyer { get; init; }
    public IReadOnlyList<SalesInvoiceLineDto> Lines { get; init; } = [];
    public IReadOnlyList<ExchangeRateDto> ExchangeRates { get; init; } = [];
    public SalesInvoiceDetailsDto Details { get; init; } = new();
}
[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record UpdateSalesInvoiceRequest(string Version, SalesInvoiceDraftDto Draft);
[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record RecalculateSalesInvoiceRequest(string Version);
[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
[method: JsonConstructor]
public sealed record ApproveSalesInvoiceRequest(string Version, int Revision, Guid OperationId)
{
    public ApproveSalesInvoiceRequest(string Version, int Revision) : this(Version, Revision, Guid.Empty) { }
}
public sealed record SalesInvoiceApprovalDto(Guid Id, string ApprovedBy, DateTimeOffset ApprovedAt, int SourceRevision, int ApprovedRevision);
public sealed record SalesInvoiceIssueDto(string Path, string Code, string Message);
public sealed record SalesInvoiceIssuanceValidationDto(bool IsReadyForIssuance, IReadOnlyList<SalesInvoiceIssueDto> Errors, IReadOnlyList<SalesInvoiceIssueDto> Warnings);
public sealed record SalesInvoiceTotalsDto(ExactDecimal? Net, ExactDecimal? Vat, ExactDecimal? Gross, ExactDecimal? VatPln, ExactDecimal GlobalDiscountAmount);
public sealed record SalesInvoiceLineResultDto(Guid Id, ExactDecimal? Net, ExactDecimal? Vat, ExactDecimal? Gross, ExactDecimal? VatPln, ExactDecimal GlobalDiscountAllocation, ExactDecimal VatRoundingAdjustment, [property: JsonConverter(typeof(VatAmountOriginWireConverter))] int? VatAmountOrigin = null, ExactDecimal? VatBaseRoundingAdjustment = null);
public sealed record VatCalculationDetailsDto(int Version, [property: JsonConverter(typeof(VatCalculationMethodWireConverter))] int Method, [property: JsonConverter(typeof(PriceBasisWireConverter))] int Basis, ExactDecimal TaxBase, ExactDecimal Rate);
public sealed record SalesInvoiceTaxSummaryDto(string TaxCode, ExactDecimal Net, ExactDecimal Vat, ExactDecimal Gross, ExactDecimal VatPln, VatCalculationDetailsDto? CalculationDetails = null);
public sealed record ExchangeRateHistoryDto(ExchangeRateDto Snapshot, bool IsCurrent, DateTimeOffset CreatedAt, string CreatedBy);
public sealed record SalesInvoiceDto(Guid Id, [property: JsonConverter(typeof(DocumentStatusWireConverter))] int DocumentStatus, int Revision, string Version, SalesInvoiceDraftDto Draft, bool CalculationComplete, string CalculationVersion, SalesInvoiceTotalsDto Totals, IReadOnlyList<SalesInvoiceLineResultDto> LineResults, IReadOnlyList<SalesInvoiceTaxSummaryDto> TaxSummaries, IReadOnlyList<ExchangeRateHistoryDto> ExchangeRateHistory, IReadOnlyList<SalesInvoiceIssueDto> MissingData, DateTimeOffset CreatedAt, DateTimeOffset UpdatedAt, SalesInvoiceApprovalDto? Approval = null, string? InvoiceNumber = null, string? KsefNumber = null, Guid? FinalNumberReservationId = null, IReadOnlyList<QualificationDecisionStateDto>? QualificationDecisions = null, InvoiceSettlementAmountsDto? SettlementAmounts = null, [property: JsonConverter(typeof(KsefStatusWireConverter))] int? KsefStatus = null, [property: JsonConverter(typeof(InvoiceIssueModeWireConverter))] int? InvoiceIssueMode = null, bool IsKsefRequired = true, IReadOnlyList<SalesInvoiceActionDto>? AllowedActions = null, bool ResultsBeforeGlobalDiscount = false, IReadOnlyList<SalesInvoiceIssueDto>? CalculationIssues = null);
public sealed record SalesInvoiceListItemDto(Guid Id, [property: JsonConverter(typeof(DocumentStatusWireConverter))] int DocumentStatus, DateOnly? PlannedIssueDate, string Currency, ExactDecimal? Net, ExactDecimal? Vat, ExactDecimal? Gross, DateTimeOffset UpdatedAt, int Revision);
public sealed record SalesInvoiceListDto(IReadOnlyList<SalesInvoiceListItemDto> Items, int TotalCount, int Page, int PageSize, IReadOnlyList<SalesInvoiceActionDto>? AllowedActions = null);

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record ConvertSalesInvoicePriceRequest([property: JsonRequired] [param: System.ComponentModel.DataAnnotations.Required] SalesInvoiceDraftDto Draft, [property: JsonRequired] Guid LineId,
    [property: JsonRequired, JsonConverter(typeof(PriceBasisWireConverter))] int TargetBasis);
public sealed record ConvertSalesInvoicePriceResponse(bool Succeeded, string? Code, string? Message, SalesInvoiceLineDto? Line);
