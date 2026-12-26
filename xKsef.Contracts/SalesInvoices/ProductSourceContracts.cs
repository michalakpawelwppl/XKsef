using System.Text.Json.Serialization;
using xKsef.Contracts.ReferenceData;

namespace xKsef.Contracts.SalesInvoices;

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
[JsonNumberHandling(JsonNumberHandling.Strict)]
public sealed record ProductSourceGroupDto<T>(string SourceVersion, T Value);
[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
[JsonNumberHandling(JsonNumberHandling.Strict)]
public sealed record ProductIdentitySourceDto(string? Code, string? Unit, string? Gtin, string? Pkwiu, string? Cn, string? Pkob, string? Gtu,
    [property: JsonConverter(typeof(InvoiceProcedureCodeWireConverter))] int? Procedure);
[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
[JsonNumberHandling(JsonNumberHandling.Strict)]
public sealed record ProductVatSourceDto(string? ProductTaxCode, string? TaxCode, InvoiceTaxTreatmentDto? TaxTreatment, ReferenceValueSnapshotDto? Reference, string Origin, ReferenceValueSnapshotDto? ProductReference = null);
[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
[JsonNumberHandling(JsonNumberHandling.Strict)]
public sealed record ProductExemptionSourceDto(string ProductMode, string Mode, InvoiceExemptionBasisDto? Basis, string? ReferenceId, ReferenceValueSnapshotDto? Reference, string Origin, InvoiceExemptionBasisDto? ProductBasis = null, string? ProductReferenceId = null, ReferenceValueSnapshotDto? ProductReference = null);
[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
[JsonNumberHandling(JsonNumberHandling.Strict)]
public sealed record ProductPriceSourceDto(string Currency, bool HasEntry, ExactDecimal? Amount,
    [property: JsonConverter(typeof(PriceBasisWireConverter))] int? PriceBasis, ReferenceValueSnapshotDto? CurrencyReference);
[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
[JsonNumberHandling(JsonNumberHandling.Strict)]
public sealed record ProductSourceSnapshotDto(int Format, Guid ProductId, ProductSourceGroupDto<string> Name, ProductSourceGroupDto<ProductIdentitySourceDto> Identity,
    ProductSourceGroupDto<ProductVatSourceDto> Vat, ProductSourceGroupDto<ProductExemptionSourceDto> Exemption,
    ProductSourceGroupDto<int> Annex15, ProductSourceGroupDto<ProductPriceSourceDto> Price);

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
[JsonNumberHandling(JsonNumberHandling.Strict)]
public sealed record ProductSelectionContextDto(Guid Id, int Format, Guid TenantId, string ActorId, Guid? InvoiceId, string? InvoiceVersion, string Currency,
    long CatalogSequence, string CatalogVersion, string CatalogIntegrity, string? CompanyVersion, string? UserVersion);
[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record ProductSourceSelectionDto(Guid StepId, Guid ContextId, string Kind, Guid ProductId, string ProductVersion, IReadOnlyList<string> Groups,
    string ResultDigest, string? ExplicitTaxCode = null, string? CreationIdentity = null);
[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record ResolveProductSelectionItem(Guid LineId, Guid ProductId, string ProductVersion, string Kind, IReadOnlyList<string> Groups,
    SalesInvoiceLineDto Line, string? ExplicitTaxCode = null, string? CreationIdentity = null);
[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record ResolveProductSelectionsRequest(Guid? InvoiceId, string? InvoiceVersion, string Currency, IReadOnlyList<ResolveProductSelectionItem> Items, IReadOnlyList<ProductSelectionContextDto>? PriorContexts = null, IReadOnlyList<ProductCopySourceDto>? PriorCopySources = null);
public sealed record ResolvedProductSelectionDto(SalesInvoiceLineDto Proposal, ProductSourceSelectionDto Selection, bool RequiresTaxSelection);
public sealed record ResolveProductSelectionsResponse(ProductSelectionContextDto Context, IReadOnlyList<ResolvedProductSelectionDto> Items);

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record CompareProductSourcesRequest(Guid? InvoiceId, string? InvoiceVersion, string Currency, IReadOnlyList<Guid> ProductIds);
public sealed record ComparedProductSourceDto(Guid ProductId, string Status, string? ProductVersion, ProductSourceSnapshotDto? Source, bool RequiresTaxSelection);
public sealed record CompareProductSourcesResponse(ProductSelectionContextDto Context, DateTimeOffset CheckedAt, IReadOnlyList<ComparedProductSourceDto> Items);
[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record ProductCopySourceDto(Guid LineId, Guid? CopySourceLineId, IReadOnlyList<ProductSourceSelectionDto> Steps,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] Guid? OriginLineId = null);
