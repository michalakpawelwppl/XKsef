using System.Net;
using System.Net.Http.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using xKsef.Contracts.Products;
using xKsef.Contracts.Tenants;
using xKsef.Infrastructure.Persistence;
using xKsef.Domain.Products;
namespace xKsef.Tests.Integration;
public sealed partial class BrowserAuthenticationTests
{
    [Theory] [InlineData(false)] [InlineData(true)]
    public async Task ProductCatalogLifecycleRetryIsolationAndConcurrency(bool service)
    {
        await using var f=await Fixture.CreateAsync(); var (tenant,browser,_)=await NumberingScenarioAsync(f);
        try
        {
            var request=new ProductWriteRequest(Guid.NewGuid(),new("Catalogue name",service?"Service":"Product",Code:" \tAbC\u00a0",DefaultTaxCode:"23"),[new("PLN",new(12.12345678m),"Net"),new("EUR",new(20),"Gross")]);
            using var create=await browser.SendAsync(HttpMethod.Post,"/api/products",request,tenantId:tenant); Assert.True(create.StatusCode==HttpStatusCode.Created,await create.Content.ReadAsStringAsync());
            var created=(await create.Content.ReadFromJsonAsync<ProductResult>())!.Current; Assert.Equal("AbC",created.Data.Code); Assert.True(created.IsActive); Assert.Equal(2,created.Prices.Count);
            using var retry=await browser.SendAsync(HttpMethod.Post,"/api/products",request,tenantId:tenant); Assert.Equal(HttpStatusCode.OK,retry.StatusCode); Assert.True((await retry.Content.ReadFromJsonAsync<ProductResult>())!.Replayed);
            using var conflict=await browser.SendAsync(HttpMethod.Post,"/api/products",request with { ProductId=Guid.NewGuid(),Data=request.Data with {Code="abc"}},tenantId:tenant); Assert.Equal(HttpStatusCode.Conflict,conflict.StatusCode);
            using var changedPayload=await browser.SendAsync(HttpMethod.Post,"/api/products",request with {Data=request.Data with {Name="Different"}},tenantId:tenant); Assert.Equal(HttpStatusCode.Conflict,changedPayload.StatusCode);
            var update=request with {Version=created.Version,Data=created.Data with {Name="Updated"},Prices=[new("PLN",new(30),"Gross")]};
            using var edit=await browser.SendAsync(HttpMethod.Put,"/api/products/"+created.Id,update,tenantId:tenant); Assert.True(edit.IsSuccessStatusCode,await edit.Content.ReadAsStringAsync()); var edited=(await edit.Content.ReadFromJsonAsync<ProductResult>())!.Current; Assert.NotEqual(created.Version,edited.Version); Assert.Single(edited.Prices);
            using var stale=await browser.SendAsync(HttpMethod.Put,"/api/products/"+created.Id,update,tenantId:tenant); Assert.Equal(HttpStatusCode.Conflict,stale.StatusCode);
            using var afterEditReplay=await browser.SendAsync(HttpMethod.Post,"/api/products",request,tenantId:tenant); Assert.Equal("Updated",(await afterEditReplay.Content.ReadFromJsonAsync<ProductResult>())!.Current.Data.Name);
            using var deactivate=await browser.SendAsync(HttpMethod.Put,$"/api/products/{created.Id}/active-status",new ProductActiveRequest(false,edited.Version),tenantId:tenant); Assert.True(deactivate.IsSuccessStatusCode,await deactivate.Content.ReadAsStringAsync()); var inactive=(await deactivate.Content.ReadFromJsonAsync<ProductDto>())!; Assert.False(inactive.IsActive);
            using var collisionInactive=await browser.SendAsync(HttpMethod.Post,"/api/products",request with {ProductId=Guid.NewGuid()},tenantId:tenant); Assert.Equal(HttpStatusCode.Conflict,collisionInactive.StatusCode);
            using var reactivate=await browser.SendAsync(HttpMethod.Put,$"/api/products/{created.Id}/active-status",new ProductActiveRequest(true,inactive.Version),tenantId:tenant); Assert.Equal(HttpStatusCode.OK,reactivate.StatusCode);
            using var list=await browser.SendAsync(HttpMethod.Get,"/api/products?q=Up&active=all&pageSize=1",tenantId:tenant); Assert.True(list.IsSuccessStatusCode,await list.Content.ReadAsStringAsync()); Assert.Single((await list.Content.ReadFromJsonAsync<ProductPage>())!.Items);
            var copy=request with {ProductId=Guid.NewGuid(),Data=edited.Data with {Code=null},CopySourceId=created.Id,CopySourceVersion=(await reactivate.Content.ReadFromJsonAsync<ProductDto>())!.Version};
            using var copied=await browser.SendAsync(HttpMethod.Post,"/api/products",copy,tenantId:tenant); Assert.Equal(HttpStatusCode.Created,copied.StatusCode);
            var other=await f.CreateTenantAsync(); using var foreign=await browser.SendAsync(HttpMethod.Get,"/api/products/"+created.Id,tenantId:other); Assert.Equal(HttpStatusCode.NotFound,foreign.StatusCode);
            using var denied=await browser.SendAsync(HttpMethod.Put,$"/api/tenants/{tenant}/users/{f.UserId}/permissions/SalesInvoices.Read",new SetTenantPermissionRequest("Deny"),tenantId:tenant); Assert.True(denied.IsSuccessStatusCode,await denied.Content.ReadAsStringAsync());
            using var stillCatalog=await browser.SendAsync(HttpMethod.Get,"/api/products",tenantId:tenant); Assert.Equal(HttpStatusCode.OK,stillCatalog.StatusCode);
            using var options=await browser.SendAsync(HttpMethod.Get,"/api/products/form-options",tenantId:tenant); Assert.Equal(HttpStatusCode.OK,options.StatusCode);
            using var sourceScope=f.Scope();var db=sourceScope.ServiceProvider.GetRequiredService<AppDbContext>(); Assert.Equal(2,await db.Set<Product>().CountAsync(x=>x.TenantId==tenant));
            await Assert.ThrowsAsync<InvalidOperationException>(()=>db.Set<ProductPrice>().Where(x=>x.TenantId==tenant).ExecuteDeleteAsync());
            var root=await db.Set<Product>().SingleAsync(x=>x.Id==created.Id); db.Remove(root); await Assert.ThrowsAsync<NotSupportedException>(()=>db.SaveChangesAsync());
        }
        finally { using var scope=f.Scope();var db=scope.ServiceProvider.GetRequiredService<AppDbContext>(); await SqlServerTestDatabase.ExecuteAuthorizationMaintenanceAsync(db,tenant,$"DELETE FROM ProductPrices WHERE TenantId={tenant}; DELETE FROM Products WHERE TenantId={tenant};"); }
    }
    [Theory] [InlineData("Products.Write")] [InlineData("Products.ChangeActiveStatus")] [InlineData("Products.Read")]
    public async Task ProductCatalogUserDefaultsAndGranularOverrides(string permission)
    {
        await using var f=await Fixture.CreateAsync();var (tenant,admin,_)=await NumberingScenarioAsync(f);
        using(var scope=f.Scope()){var db=scope.ServiceProvider.GetRequiredService<AppDbContext>();db.UserTenants.Add(new(){TenantId=tenant,UserId=f.OtherId,Role="User"});await db.SaveChangesAsync();}
        var user=f.Browser();using var login=await user.LoginAsync(f.OtherLogin);await user.CsrfAsync();
        var request=new ProductWriteRequest(Guid.NewGuid(),new("A"),[]);
        try
        {
            using var seeded=await admin.SendAsync(HttpMethod.Post,"/api/products",request with {ProductId=Guid.NewGuid()},tenantId:tenant); Assert.Equal(HttpStatusCode.Created,seeded.StatusCode);var seed=(await seeded.Content.ReadFromJsonAsync<ProductResult>())!.Current;
            using var read=await user.SendAsync(HttpMethod.Get,"/api/products",tenantId:tenant);Assert.Equal(HttpStatusCode.OK,read.StatusCode);
            using var denied=await user.SendAsync(HttpMethod.Post,"/api/products",request,tenantId:tenant);Assert.Equal(HttpStatusCode.Forbidden,denied.StatusCode);
            using var set=await admin.SendAsync(HttpMethod.Put,$"/api/tenants/{tenant}/users/{f.OtherId}/permissions/{permission}",new SetTenantPermissionRequest(permission=="Products.Read"?"Deny":"Allow"),tenantId:tenant);Assert.True(set.IsSuccessStatusCode,await set.Content.ReadAsStringAsync());
            using var after=await user.SendAsync(HttpMethod.Get,"/api/products",tenantId:tenant);Assert.Equal(permission=="Products.Read"?HttpStatusCode.Forbidden:HttpStatusCode.OK,after.StatusCode);
            using var write=await user.SendAsync(HttpMethod.Post,"/api/products",request,tenantId:tenant);Assert.Equal(permission=="Products.Write"?HttpStatusCode.Created:HttpStatusCode.Forbidden,write.StatusCode);
            using var status=await user.SendAsync(HttpMethod.Put,$"/api/products/{seed.Id}/active-status",new ProductActiveRequest(false,seed.Version),tenantId:tenant);Assert.Equal(permission=="Products.ChangeActiveStatus"?HttpStatusCode.OK:HttpStatusCode.Forbidden,status.StatusCode);
        }
        finally {using var scope=f.Scope();var db=scope.ServiceProvider.GetRequiredService<AppDbContext>();await SqlServerTestDatabase.ExecuteAuthorizationMaintenanceAsync(db,tenant,$"DELETE FROM ProductPrices WHERE TenantId={tenant}; DELETE FROM Products WHERE TenantId={tenant};");}
    }

    [Fact] public async Task ProductCatalogConcurrentCodesNullIndexesAndAggregateVersion()
    {
        await using var f=await Fixture.CreateAsync();var (tenant,browser,_)=await NumberingScenarioAsync(f);
        async Task<bool> Create(string? code) { using var scope=f.Scope();var service=scope.ServiceProvider.GetRequiredService<xKsef.Application.Products.IProductService>(); try { await service.WriteAsync(tenant,f.UserId,new(Guid.NewGuid(),new("Repeated name",Code:code,Gtin:"00001"),[]),true,default);return true;}catch(ProductException e) when(e.Code=="CodeAlreadyExists"){return false;} }
        try
        {
            var race=await Task.WhenAll(Create("Race"),Create("race"));Assert.Single(race,x=>x);Assert.All(await Task.WhenAll(Create(null),Create(" ")),Assert.True);
            using var scope=f.Scope();var service=scope.ServiceProvider.GetRequiredService<xKsef.Application.Products.IProductService>();var page=await service.ListAsync(tenant,f.UserId,new(Active:"all"),default);Assert.Equal(3,page.Total);var p=page.Items[0];
            var priced=await service.WriteAsync(tenant,f.UserId,new(p.Id,p.Data,[new("PLN",new(12),"Net")],p.Version),false,default);Assert.NotEqual(p.Version,priced.Current.Version);
            var db=scope.ServiceProvider.GetRequiredService<AppDbContext>();db.ChangeTracker.Clear();var price=await db.Set<ProductPrice>().SingleAsync(x=>x.ProductId==p.Id);price.Amount=50;await Assert.ThrowsAsync<InvalidOperationException>(()=>db.SaveChangesAsync());db.ChangeTracker.Clear();
            using var literal=await browser.SendAsync(HttpMethod.Get,"/api/products?q=%25&active=all",tenantId:tenant);Assert.Equal(0,(await literal.Content.ReadFromJsonAsync<ProductPage>())!.Total);
        }
        finally {using var scope=f.Scope();var db=scope.ServiceProvider.GetRequiredService<AppDbContext>();await SqlServerTestDatabase.ExecuteAuthorizationMaintenanceAsync(db,tenant,$"DELETE FROM ProductPrices WHERE TenantId={tenant}; DELETE FROM Products WHERE TenantId={tenant};");}
    }

    [Theory]
    [InlineData("{\"name\":\"P\",\"annex15\":\"2\"}","[]")]
    [InlineData("{\"name\":\"P\",\"procedure\":\"1\"}","[]")]
    [InlineData("{\"name\":\"P\",\"tenantId\":\"forged\"}","[]")]
    [InlineData("{\"name\":\"P\"}","[{\"currency\":\"PLN\",\"priceBasis\":\"Net\"}]")]
    [InlineData("{\"name\":\"P\"}","[{\"currency\":\"PLN\",\"amount\":1,\"priceBasis\":\"Net\"}]")]
    public async Task ProductCatalogRejectsMalformedWireData(string data,string prices)
    {
        await using var f=await Fixture.CreateAsync();var (tenant,browser,_)=await NumberingScenarioAsync(f);
        var payload=System.Text.Json.JsonDocument.Parse("{\"productId\":\""+Guid.NewGuid()+"\",\"data\":"+data+",\"prices\":"+prices+"}");
        using var response=await browser.SendAsync(HttpMethod.Post,"/api/products",payload.RootElement,tenantId:tenant);Assert.Equal(HttpStatusCode.BadRequest,response.StatusCode);
    }
    private sealed class ProductReadGate : Microsoft.EntityFrameworkCore.Diagnostics.DbCommandInterceptor
    {
        public TaskCompletionSource Arrived { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);
        public TaskCompletionSource Release { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);
        private int entered;
        public override async ValueTask<Microsoft.EntityFrameworkCore.Diagnostics.InterceptionResult<System.Data.Common.DbDataReader>> ReaderExecutingAsync(System.Data.Common.DbCommand command,Microsoft.EntityFrameworkCore.Diagnostics.CommandEventData data,Microsoft.EntityFrameworkCore.Diagnostics.InterceptionResult<System.Data.Common.DbDataReader> result,CancellationToken ct=default)
        {
            if(command.CommandText.Contains("FROM [Products]",StringComparison.Ordinal) && Interlocked.Exchange(ref entered,1)==0) { Arrived.TrySetResult();await Release.Task.WaitAsync(ct); }
            return result;
        }
    }
    [Fact] public async Task ProductCatalogReaderProtectsTheWholeAggregateUntilReadCompletes()
    {
        await using var f=await Fixture.CreateAsync();var (tenant,browser,_)=await NumberingScenarioAsync(f);var gate=new ProductReadGate();
        try
        {
            using var seed=await browser.SendAsync(HttpMethod.Post,"/api/products",new ProductWriteRequest(Guid.NewGuid(),new("Coherent"),[new("PLN",new(10),"Net")]),tenantId:tenant);Assert.Equal(HttpStatusCode.Created,seed.StatusCode);var product=(await seed.Content.ReadFromJsonAsync<ProductResult>())!.Current;
            using var readScope=f.Scope();var source=readScope.ServiceProvider.GetRequiredService<AppDbContext>();var cs=source.Database.GetConnectionString()!;
            await using var readDb=new AppDbContext(new DbContextOptionsBuilder<AppDbContext>().UseSqlServer(cs).AddInterceptors(gate).Options);
            var reader=new xKsef.Infrastructure.Products.ProductRepository(readDb,readScope.ServiceProvider.GetRequiredService<xKsef.Application.Tenants.ITenantPermissionService>(),f.Clock);
            var reading=reader.GetAsync(tenant,f.UserId,product.Id,default);await gate.Arrived.Task.WaitAsync(TimeSpan.FromSeconds(10));
            using var writeScope=f.Scope();var writeDb=writeScope.ServiceProvider.GetRequiredService<AppDbContext>();await writeDb.Database.OpenConnectionAsync();var session=((Microsoft.Data.SqlClient.SqlConnection)writeDb.Database.GetDbConnection()).ServerProcessId;
            var writing=writeScope.ServiceProvider.GetRequiredService<xKsef.Application.Products.IProductService>().ActiveAsync(tenant,f.UserId,product.Id,new(false,product.Version),default);
            try { Assert.True(await SqlServerLockObserver.SessionAsync(cs,session));Assert.False(writing.IsCompleted); }
            finally { gate.Release.TrySetResult(); }
            var observed=await reading;var updated=await writing;Assert.True(observed.IsActive);Assert.False(updated.IsActive);Assert.NotEqual(observed.Version,updated.Version);Assert.Equal(10,observed.Prices[0].Amount.Value);
        }
        finally {gate.Release.TrySetResult();using var scope=f.Scope();var db=scope.ServiceProvider.GetRequiredService<AppDbContext>();await SqlServerTestDatabase.ExecuteAuthorizationMaintenanceAsync(db,tenant,$"DELETE FROM ProductPrices WHERE TenantId={tenant}; DELETE FROM Products WHERE TenantId={tenant};");}
    }
}
