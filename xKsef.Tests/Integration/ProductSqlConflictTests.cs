using System.Data.Common;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.DependencyInjection;
using xKsef.Contracts.Products;
using xKsef.Infrastructure.Persistence;

namespace xKsef.Tests.Integration;

public sealed partial class BrowserAuthenticationTests
{
    private sealed class ProductSaveBarrier : DbCommandInterceptor
    {
        public bool Armed;public bool Unknown;public int SqlTimeout=15000;private int entered;
        public TaskCompletionSource<int> Arrived { get; }=new(TaskCreationOptions.RunContinuationsAsynchronously);
        public TaskCompletionSource Release { get; }=new(TaskCreationOptions.RunContinuationsAsynchronously);
        public override async ValueTask<InterceptionResult<DbDataReader>> ReaderExecutingAsync(DbCommand command,CommandEventData data,InterceptionResult<DbDataReader> result,CancellationToken ct=default)
        {
            if(Armed && data.CommandSource==CommandSource.SaveChanges && command.CommandText.Contains("[Products]",StringComparison.Ordinal) && Interlocked.Exchange(ref entered,1)==0)
            {
                if(Unknown)throw new DbUpdateException("Synthetic unrelated failure",new InvalidOperationException("Unknown failure"));
                command.CommandText=$"SET DEADLOCK_PRIORITY LOW; SET LOCK_TIMEOUT {SqlTimeout}; "+command.CommandText;
                Arrived.TrySetResult(((SqlConnection)command.Connection!).ServerProcessId);await Release.Task.WaitAsync(ct);
            }
            return result;
        }
    }
    private sealed class ProductSaveErrors : SaveChangesInterceptor
    {
        public List<int> Numbers { get; }=[];
        public override Task SaveChangesFailedAsync(DbContextErrorEventData data,CancellationToken ct=default)
        {for(Exception? cause=data.Exception;cause is not null;cause=cause.InnerException)if(cause is SqlException sql)Numbers.Add(sql.Number);return Task.CompletedTask;}
    }
    private static async Task ClearProducts(Fixture f,Guid tenant)
    {
        using var scope=f.Scope();var db=scope.ServiceProvider.GetRequiredService<AppDbContext>();
        await SqlServerTestDatabase.ExecuteAuthorizationMaintenanceAsync(db,tenant,$"DELETE FROM ProductPrices WHERE TenantId={tenant}; DELETE FROM Products WHERE TenantId={tenant};");
    }
    [Theory, InlineData(1205,false), InlineData(1205,true), InlineData(1222,false), InlineData(1222,true)]
    public async Task ProductSaveSqlLockFailuresReturnHttpConflictAndRollback(int number,bool status)
    {
        var gate=new ProductSaveBarrier{SqlTimeout=number==1222?3000:15000};var errors=new ProductSaveErrors();await using var f=await Fixture.CreateAsync(gate,errors);var(tenant,browser,_)=await NumberingScenarioAsync(f);
        try
        {
            using var seed=await browser.SendAsync(HttpMethod.Post,"/api/products",new ProductWriteRequest(Guid.NewGuid(),new("Before"),[new("PLN",new(10),"Net"),new("EUR",new(20),"Gross")]),tenantId:tenant);
            Assert.Equal(HttpStatusCode.Created,seed.StatusCode);var created=(await seed.Content.ReadFromJsonAsync<ProductResult>())!.Current;
            using var before=await browser.SendAsync(HttpMethod.Get,$"/api/products/{created.Id}",tenantId:tenant);var original=(await before.Content.ReadFromJsonAsync<ProductDto>())!;
            using var scope=f.Scope();var cs=scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.GetConnectionString()!;
            await using var helper=new SqlConnection(cs);await helper.OpenAsync();await using var holding=(SqlTransaction)await helper.BeginTransactionAsync();await using var command=helper.CreateCommand();command.Transaction=holding;
            gate.Armed=true;var path=$"/api/products/{original.Id}"+(status?"/active-status":"");
            object payload=status?new ProductActiveRequest(false,original.Version):new ProductWriteRequest(original.Id,original.Data with{Name="Must roll back"},[new("PLN",new(99),"Gross"),new("USD",new(50),"Net")],original.Version);
            var writing=browser.SendAsync(HttpMethod.Put,path,payload,tenantId:tenant);
            var session=await gate.Arrived.Task.WaitAsync(TimeSpan.FromSeconds(10));
            command.CommandText="SET DEADLOCK_PRIORITY HIGH; UPDATE Products SET Name=Name WHERE Id=@id";command.Parameters.AddWithValue("@id",original.Id);await command.ExecuteNonQueryAsync();
            gate.Release.TrySetResult();Assert.True(await SqlServerLockObserver.SessionAsync(cs,session));
            if(number==1205)
            {
                command.Parameters.Clear();command.CommandText="DECLARE @r int; EXEC @r=sys.sp_getapplock @Resource=@resource,@LockMode='Exclusive',@LockOwner='Transaction',@LockTimeout=15000; SELECT @r";
                command.Parameters.AddWithValue("@resource",$"xKsef:product:{tenant:N}:{original.Id:N}");Assert.True(Convert.ToInt32(await command.ExecuteScalarAsync())>=0);
                await holding.RollbackAsync();
            }
            using var response=await writing.WaitAsync(TimeSpan.FromSeconds(20));Assert.Equal(HttpStatusCode.Conflict,response.StatusCode);
            using var problem=JsonDocument.Parse(await response.Content.ReadAsStringAsync());Assert.Equal("ConcurrencyConflict",problem.RootElement.GetProperty("code").GetString());Assert.Contains(number,errors.Numbers);Assert.Empty(f.Exceptions.Captured);
            if(number==1222)await holding.RollbackAsync();
            using var get=await browser.SendAsync(HttpMethod.Get,$"/api/products/{original.Id}",tenantId:tenant);var current=(await get.Content.ReadFromJsonAsync<ProductDto>())!;Assert.Equal(JsonSerializer.Serialize(original),JsonSerializer.Serialize(current));
            using var retry=await browser.SendAsync(HttpMethod.Put,path,payload,tenantId:tenant);Assert.Equal(HttpStatusCode.OK,retry.StatusCode);
        }
        finally{gate.Release.TrySetResult();await ClearProducts(f,tenant);}
    }
    [Fact]
    public async Task ProductUnknownSaveFailureRemainsHttp500AndDoesNotMutateData()
    {
        var gate=new ProductSaveBarrier{Unknown=true};await using var f=await Fixture.CreateAsync(gate);var(tenant,browser,_)=await NumberingScenarioAsync(f);
        try
        {
            using var seed=await browser.SendAsync(HttpMethod.Post,"/api/products",new ProductWriteRequest(Guid.NewGuid(),new("Before"),[]),tenantId:tenant);var original=(await seed.Content.ReadFromJsonAsync<ProductResult>())!.Current;
            gate.Armed=true;using var response=await browser.SendAsync(HttpMethod.Put,$"/api/products/{original.Id}",new ProductWriteRequest(original.Id,original.Data with{Name="Must roll back"},[],original.Version),tenantId:tenant);
            Assert.Equal(HttpStatusCode.InternalServerError,response.StatusCode);Assert.NotEmpty(f.Exceptions.Captured);Assert.DoesNotContain("Synthetic unrelated failure",await response.Content.ReadAsStringAsync());
            using var get=await browser.SendAsync(HttpMethod.Get,$"/api/products/{original.Id}",tenantId:tenant);Assert.Equal(JsonSerializer.Serialize(original),JsonSerializer.Serialize((await get.Content.ReadFromJsonAsync<ProductDto>())!));
        }
        finally{gate.Release.TrySetResult();await ClearProducts(f,tenant);}
    }
}
