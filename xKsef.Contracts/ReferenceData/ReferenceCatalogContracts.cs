using xKsef.Contracts.SalesInvoices;

namespace xKsef.Contracts.ReferenceData;

public sealed record ReferenceSourceDto(string Id, string Url, string Edition, DateOnly VerifiedOn, string Sha256);
public sealed record ReferencePeriodDto(DateOnly? From, DateOnly? Until, string FromKind = "Unknown", string UntilKind = "Unknown");
public sealed record VatReferenceDto(string Id, string Code, ExactDecimal Value, string Treatment, string Description, string SourceId, ExactDecimal? NumericRateValue = null);
public sealed record ExemptionReferenceDto(string Id, string Kind, string Text, string Description, string SourceId);
public sealed record CurrencyReferenceDto(string Code, string Name, string? Symbol, int? MinorUnits, bool IsActive, ReferencePeriodDto Period, string? WithdrawalPeriod, string SourceId, bool Fa3Allowed, bool SalesV4Supported);
public sealed record ReferenceCatalogDto(long Sequence, string Version, DateOnly VerifiedThrough, IReadOnlyList<ReferenceSourceDto> Sources, IReadOnlyList<VatReferenceDto> VatRates, IReadOnlyList<ExemptionReferenceDto> Exemptions, IReadOnlyList<CurrencyReferenceDto> Currencies);
