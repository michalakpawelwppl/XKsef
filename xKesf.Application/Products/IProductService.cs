using xKsef.Contracts.Products;
namespace xKsef.Application.Products;
public sealed record ProductQuery(string? Q = null, string Active = "active", string? Kind = null, string Sort = "name", bool Descending = false, int Page = 1, int PageSize = 50);
public interface IProductService
{
    Task<ProductPage> ListAsync(Guid tenant, string user, ProductQuery query, CancellationToken ct);
    Task<ProductDto> GetAsync(Guid tenant, string user, Guid id, CancellationToken ct);
    Task<ProductResult> WriteAsync(Guid tenant, string user, ProductWriteRequest request, bool create, CancellationToken ct);
    Task<ProductDto> ActiveAsync(Guid tenant, string user, Guid id, ProductActiveRequest request, CancellationToken ct);
    Task<xKsef.Contracts.ReferenceData.ReferenceCatalogDto> OptionsAsync(Guid tenant, string user, CancellationToken ct);
}
