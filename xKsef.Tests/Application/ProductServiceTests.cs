using xKsef.Application.Products;
using xKsef.Application.Tenants;
using xKsef.Contracts.Products;
using xKsef.Contracts.ReferenceData;
namespace xKsef.Tests.Application;
public sealed class ProductServiceTests
{
    private sealed class Denied : ITenantPermissionService
    { public Task<bool> HasPermissionAsync(string user,Guid tenant,string permission,CancellationToken ct=default)=>Task.FromResult(false); }
    private sealed class Repository : IProductRepository
    {
        public int Calls { get; private set; }
        private Task<T> Unexpected<T>() { Calls++;throw new InvalidOperationException("Unauthorized repository access"); }
        public Task<ProductPage> ListAsync(Guid t,string u,ProductQuery q,CancellationToken ct)=>Unexpected<ProductPage>();
        public Task<ProductDto> GetAsync(Guid t,string u,Guid id,CancellationToken ct)=>Unexpected<ProductDto>();
        public Task<ProductResult> WriteAsync(Guid t,string u,ProductWriteRequest r,bool create,CancellationToken ct)=>Unexpected<ProductResult>();
        public Task<ProductDto> ActiveAsync(Guid t,string u,Guid id,ProductActiveRequest r,CancellationToken ct)=>Unexpected<ProductDto>();
        public Task<ReferenceCatalogDto> OptionsAsync(Guid t,string u,CancellationToken ct)=>Unexpected<ReferenceCatalogDto>();
    }
    [Theory] [InlineData("read")] [InlineData("write")] [InlineData("status")]
    public async Task DeniedApplicationOperationNeverAccessesRepository(string operation)
    {
        var repository=new Repository();var service=new ProductService(repository,new Denied());var tenant=Guid.NewGuid();var id=Guid.NewGuid();
        await Assert.ThrowsAsync<TenantPermissionDeniedException>(async()=>{if(operation=="read")await service.GetAsync(tenant,"actor",id,default);else if(operation=="write")await service.WriteAsync(tenant,"actor",new(id,new("P"),[]),true,default);else await service.ActiveAsync(tenant,"actor",id,new(false,"AAAAAAAAAAE="),default);});
        Assert.Equal(0,repository.Calls);
    }
}
