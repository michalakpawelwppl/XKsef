using xKsef.Application.Tenants;
using xKsef.Contracts.Products;
using xKsef.Contracts.ReferenceData;
namespace xKsef.Application.Products;

public interface IProductRepository : IProductService { }

// The repository repeats authorization inside its protected SQL transaction before COMMIT.
public sealed class ProductService(IProductRepository repository, ITenantPermissionService permissions) : IProductService
{
    private async Task<T> Run<T>(Guid tenant, string user, string permission, Func<Task<T>> action, CancellationToken ct)
    {
        if (tenant == Guid.Empty || string.IsNullOrWhiteSpace(user)) throw new ArgumentException("Tenant and actor are required.");
        async Task Authorize() { if (!await permissions.HasPermissionAsync(user,tenant,permission,ct)) throw new TenantPermissionDeniedException(permission); }
        await Authorize(); var result = await action(); await Authorize(); return result;
    }
    public Task<ProductPage> ListAsync(Guid tenant,string user,ProductQuery query,CancellationToken ct) => Run(tenant,user,TenantPermissions.ProductsRead,()=>repository.ListAsync(tenant,user,query,ct),ct);
    public Task<ProductDto> GetAsync(Guid tenant,string user,Guid id,CancellationToken ct) => Run(tenant,user,TenantPermissions.ProductsRead,()=>repository.GetAsync(tenant,user,id,ct),ct);
    public Task<ProductResult> WriteAsync(Guid tenant,string user,ProductWriteRequest request,bool create,CancellationToken ct) => Run(tenant,user,TenantPermissions.ProductsWrite,()=>repository.WriteAsync(tenant,user,request,create,ct),ct);
    public Task<ProductDto> ActiveAsync(Guid tenant,string user,Guid id,ProductActiveRequest request,CancellationToken ct) => Run(tenant,user,TenantPermissions.ProductsChangeActiveStatus,()=>repository.ActiveAsync(tenant,user,id,request,ct),ct);
    public Task<ReferenceCatalogDto> OptionsAsync(Guid tenant,string user,CancellationToken ct) => Run(tenant,user,TenantPermissions.ProductsRead,()=>repository.OptionsAsync(tenant,user,ct),ct);
}
