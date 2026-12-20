using System.Text.Json.Serialization;
using xKsef.Contracts.SalesInvoices;
namespace xKsef.Contracts.Products;
[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
[JsonNumberHandling(JsonNumberHandling.Strict)]
public sealed record ProductDataDto(string Name, string Kind = "Product", string? Code = null, string? Unit = null, string? Description = null, string? Gtin = null, string? Pkwiu = null, string? Cn = null, string? Pkob = null, string? Gtu = null, int? Procedure = null, int Annex15 = 0, string? DefaultTaxCode = null, string ExemptionMode = "Inherit", string? ExemptionId = null, InvoiceExemptionBasisDto? Exemption = null);
[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record ProductPriceDto(string Currency, [property: JsonRequired] ExactDecimal Amount, [property: JsonRequired] string PriceBasis);
[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record ProductWriteRequest(Guid ProductId, ProductDataDto Data, IReadOnlyList<ProductPriceDto> Prices, string? Version = null, Guid? CopySourceId = null, string? CopySourceVersion = null, ProductCreateSourceDto? CreateSource = null);
[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record ProductCreateSourceDto(string Kind, Guid? InvoiceId, Guid LineId, string? InvoiceVersion);
[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record ProductActiveRequest([property: JsonRequired] bool IsActive, [property: JsonRequired] string Version);
public sealed record ProductDto(Guid Id, ProductDataDto Data, IReadOnlyList<ProductPriceDto> Prices, bool IsActive, string Version);
public sealed record ProductResult(ProductDto Current, bool Replayed = false, string? CreationIdentity = null);
public sealed record ProductPage(IReadOnlyList<ProductDto> Items, int Total, int Page, int PageSize, bool CanWrite, bool CanChangeActiveStatus);
