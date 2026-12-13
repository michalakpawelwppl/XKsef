using System.Text.Json.Serialization;
using xKsef.Contracts.SalesInvoices;

namespace xKsef.Contracts.ReferenceData;

public sealed record ReferenceValueSnapshotDto(long Sequence, string Version, string EntryId, string Value, string Origin);
[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record VatPreferencesDto(IReadOnlyList<string>? EnabledCodes = null, IReadOnlyList<string>? Order = null, string? DefaultCode = null, string ExemptionMode = "Inherit", InvoiceExemptionBasisDto? Exemption = null, string? ExemptionId = null);
public sealed record VatSettingsWriteRequest(VatPreferencesDto? Settings, string? Version);
public sealed record VatSettingsDto(ReferenceCatalogDto Catalog, VatPreferencesDto? Company, string? CompanyVersion, VatPreferencesDto? User, string? UserVersion, IReadOnlyList<string> EffectiveCodes, string? DefaultCode, string DefaultOrigin, InvoiceExemptionBasisDto? DefaultExemption, string ExemptionOrigin, bool CanManageCompany);
