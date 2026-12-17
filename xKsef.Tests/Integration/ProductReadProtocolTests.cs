using System.Data.Common;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.EntityFrameworkCore.Storage;
using xKsef.Application.Products;
using xKsef.Application.Tenants;
using xKsef.Contracts.Products;
using xKsef.Domain.Tenants;
using xKsef.Infrastructure.Persistence;
using xKsef.Infrastructure.Products;
using xKsef.Infrastructure.ReferenceData;
using xKsef.Infrastructure.Tenants;

namespace xKsef.Tests.Integration;

[Collection(LocalDbIntegrationCollection.Name)]
public sealed class ProductReadProtocolTests
{
    private sealed class Allowed : ITenantPermissionService { public Task<bool> HasPermissionAsync(string user,Guid tenant,string permission,CancellationToken ct=default)=>Task.FromResult(true); }
    private sealed class Database(SqlServerTestDatabase owned) : IAsyncDisposable
    {
        public Guid Tenant { get; }=Guid.NewGuid();public Guid Other { get; }=Guid.NewGuid();public string Actor { get; }="product-read-actor";
        public string Connection=>owned.InstanceConnectionString;public List<ProductDto> Products { get; }=[];
        public AppDbContext Context(params IInterceptor[] interceptors)=>new(new DbContextOptionsBuilder<AppDbContext>().UseSqlServer(Connection).AddInterceptors(interceptors).Options);
        public static ITenantPermissionService Permissions(AppDbContext db)=>new TenantPermissionService(new TenantAccessService(db),new TenantPermissionOverrideReader(db),db);
        public ProductRepository Repository(AppDbContext db)=>new(db,Permissions(db),TimeProvider.System);
        public static async Task<Database> Create(bool bulk=false)
        {
            var f=new Database(await SqlServerTestDatabase.CreateEmptyAsync());
            try
            {
                await using var db=f.Context();await db.Database.MigrateAsync();db.Users.Add(new(){Id=f.Actor,UserName=f.Actor});
                db.Tenants.AddRange(new(){Id=f.Tenant,Name="Products",TaxEntity=new(){Name="Products",Nip="8567346215"}},new(){Id=f.Other,Name="Other",TaxEntity=new(){Name="Other",Nip="9876543210"}});
                db.UserTenants.AddRange(new(){TenantId=f.Tenant,UserId=f.Actor,Role="Admin"},new(){TenantId=f.Other,UserId=f.Actor,Role="Admin"});await db.SaveChangesAsync();db.ChangeTracker.Clear();
                if(bulk)
                {
                    await using var sql=new SqlConnection(f.Connection);await sql.OpenAsync();await using var c=sql.CreateCommand();c.CommandTimeout=120;
                    c.CommandText="SET QUOTED_IDENTIFIER ON; SET ANSI_NULLS ON; SET ANSI_PADDING ON; SET ANSI_WARNINGS ON; SET ARITHABORT ON; SET CONCAT_NULL_YIELDS_NULL ON; SET NUMERIC_ROUNDABORT OFF; WITH n AS(SELECT TOP(100000) ROW_NUMBER() OVER(ORDER BY (SELECT NULL)) n FROM sys.all_objects a CROSS JOIN sys.all_objects b) INSERT Products(Id,TenantId,Data,Name,Kind,IsActive,CreatedBy,UpdatedBy,CreatedAt,UpdatedAt,CreationHashVersion,CreationPayloadHash) SELECT NEWID(),@tenant,CONCAT(N'{\"Name\":\"P',n,N'\",\"Kind\":\"Product\"}'),CONCAT(N'P',n),'Product',1,@actor,@actor,SYSDATETIMEOFFSET(),SYSDATETIMEOFFSET(),'product-create/v1',CONVERT(binary(32),0) FROM n; INSERT ProductPrices(TenantId,ProductId,Currency,Amount,PriceBasis) SELECT TenantId,Id,'PLN',12.12345678,0 FROM Products; INSERT Products(Id,TenantId,Data,Name,Kind,IsActive,CreatedBy,UpdatedBy,CreatedAt,UpdatedAt,CreationHashVersion,CreationPayloadHash) SELECT TOP(100) NEWID(),@other,N'{\"Name\":\"Other\",\"Kind\":\"Product\"}','Other','Product',1,@actor,@actor,SYSDATETIMEOFFSET(),SYSDATETIMEOFFSET(),'product-create/v1',CONVERT(binary(32),0) FROM sys.all_objects;";
                    c.Parameters.AddWithValue("@tenant",f.Tenant);c.Parameters.AddWithValue("@other",f.Other);c.Parameters.AddWithValue("@actor",f.Actor);await c.ExecuteNonQueryAsync();
                }
                else
                {
                    await new ReferenceCatalogPublisher(db).PublishAsync(BundledReferenceCatalog.Read());
                    for(int i=1;i<=3;i++){var r=await f.Repository(db).WriteAsync(f.Tenant,f.Actor,new(Guid.Parse($"00000000-0000-0000-0000-{i:D12}"),new(((char)('A'+i-1)).ToString()),[new("PLN",new(10),"Net")]),true,default);f.Products.Add(r.Current);}
                }
                return f;
            }
            catch{await f.DisposeAsync();throw;}
        }
        public async ValueTask DisposeAsync()=>await owned.DisposeAsync();
    }
    private sealed class ReadGate : DbCommandInterceptor
    {
        public TaskCompletionSource Arrived { get; }=new(TaskCreationOptions.RunContinuationsAsynchronously);public TaskCompletionSource Release { get; }=new(TaskCreationOptions.RunContinuationsAsynchronously);private int entered;
        public override async ValueTask<InterceptionResult<DbDataReader>> ReaderExecutingAsync(DbCommand command,CommandEventData data,InterceptionResult<DbDataReader> result,CancellationToken ct=default)
        {if(command.CommandText.Contains("[ProductPrices]",StringComparison.Ordinal) && Interlocked.Exchange(ref entered,1)==0){Arrived.TrySetResult();await Release.Task.WaitAsync(ct);}return result;}
    }
    private sealed class CommitGate : DbTransactionInterceptor
    {
        public TaskCompletionSource Arrived { get; }=new(TaskCreationOptions.RunContinuationsAsynchronously);public TaskCompletionSource Release { get; }=new(TaskCreationOptions.RunContinuationsAsynchronously);
        public override async ValueTask<InterceptionResult> TransactionCommittingAsync(DbTransaction tx,TransactionEventData data,InterceptionResult result,CancellationToken ct=default)
        {Arrived.TrySetResult();await Release.Task.WaitAsync(ct);return result;}
    }
    private sealed class ReadFailure : DbCommandInterceptor
    {
        public override ValueTask<DbDataReader> ReaderExecutedAsync(DbCommand command,CommandExecutedEventData data,DbDataReader reader,CancellationToken ct=default)
        {if(command.CommandText.Contains("[ProductPrices]",StringComparison.Ordinal)){reader.Dispose();throw new IOException("Synthetic read failure");}return ValueTask.FromResult(reader);}
    }
    private static async Task WaitForLock(Database f,int session)
    {
        using var timeout=new CancellationTokenSource(TimeSpan.FromSeconds(10));await using var sql=new SqlConnection(f.Connection);await sql.OpenAsync(timeout.Token);await using var c=sql.CreateCommand();
        c.CommandText="SELECT COUNT(*) FROM sys.dm_exec_requests WHERE session_id=@id AND database_id=DB_ID() AND wait_type LIKE 'LCK[_]M[_]%'";c.Parameters.AddWithValue("@id",session);
        while(Convert.ToInt32(await c.ExecuteScalarAsync(timeout.Token))==0)await Task.Delay(20,timeout.Token);
    }
    private static async Task<int> Session(AppDbContext db){await db.Database.OpenConnectionAsync();return ((SqlConnection)db.Database.GetDbConnection()).ServerProcessId;}
    private static async Task<ProductDto> Read(Database f,AppDbContext db,bool list,CancellationToken ct=default)=>list?(await f.Repository(db).ListAsync(f.Tenant,f.Actor,new(PageSize:2),ct)).Items[0]:await f.Repository(db).GetAsync(f.Tenant,f.Actor,f.Products[0].Id,ct);

    [Fact]
    public async Task ProductListSqlRoundtripBudgetIsConstantForPages1_50_100WithRealAuthorizationAndTwoTenants()
    {
        await using var f=await Database.Create(bulk:true);
        foreach(var real in new[]{false,true})foreach(var tenant in new[]{f.Tenant,f.Other})
        {
            var counts=new List<long>();
            foreach(var size in new[]{1,50,100})
            {
                await using var connection=new SqlConnection(f.Connection){StatisticsEnabled=true};await connection.OpenAsync();await using var db=new AppDbContext(new DbContextOptionsBuilder<AppDbContext>().UseSqlServer(connection).Options);
                ITenantPermissionService permissions=real?Database.Permissions(db):new Allowed();connection.ResetStatistics();
                var p=await new ProductRepository(db,permissions,TimeProvider.System).ListAsync(tenant,f.Actor,new(PageSize:size),default);var rounds=(long)connection.RetrieveStatistics()["ServerRoundtrips"]!;
                Assert.Equal(size,p.Items.Count);Assert.Equal(tenant==f.Tenant?100000:100,p.Total);Assert.All(p.Items,x=>Assert.Equal(tenant==f.Tenant?1:0,x.Prices.Count));
                // Includes BEGIN/COMMIT and native applock/APPLOCK_MODE calls, not only EF commands.
                Assert.InRange(rounds,1,real?24:8);counts.Add(rounds);
            }
            Assert.Single(counts.Distinct());
        }
    }
    [Theory, InlineData("name",false), InlineData("name",true), InlineData("code",false), InlineData("code",true), InlineData("kind",false), InlineData("kind",true)]
    public async Task ProductSearchRanksExactCodeAndRepeatedGtinBeforePrefixAndContainsAcrossPages(string sort,bool descending)
    {
        await using var f=await Database.Create();await using var db=f.Context();var repository=f.Repository(db);var products=new List<(ProductDto Product,int Rank)>();
        foreach(var row in new (string Name,string? Code,string? Gtin,string Kind,int Rank)[]{("Z exact code","needle",null,"Product",0),("Y exact GTIN", "GTIN-A", "needle", "Service",0),("Y exact GTIN","GTIN-B","needle","Product",0),("A prefix","needle-prefix","prefix-other","Product",1),("B prefix GTIN","INDEX-B","needle-more","Service",1),("needle name prefix","NAME",null,"Product",1),("A remaining needle","REMAINDER",null,"Product",2)})
        {
            var p=await repository.WriteAsync(f.Tenant,f.Actor,new(Guid.NewGuid(),new(row.Name,row.Kind,Code:row.Code,Gtin:row.Gtin),[]),true,default);products.Add((p.Current,row.Rank));
        }
        await repository.WriteAsync(f.Other,f.Actor,new(Guid.NewGuid(),new("A foreign exact",Code:"needle",Gtin:"needle"),[]),true,default);
        string? Key(ProductDto p)=>sort=="code"?p.Data.Code:sort=="kind"?p.Data.Kind:p.Data.Name;
        var expected=products.GroupBy(x=>x.Rank).OrderBy(g=>g.Key).SelectMany(g=>(descending?g.OrderByDescending(x=>Key(x.Product),StringComparer.OrdinalIgnoreCase):g.OrderBy(x=>Key(x.Product),StringComparer.OrdinalIgnoreCase)).ThenBy(x=>new System.Data.SqlTypes.SqlGuid(x.Product.Id))).Select(x=>x.Product.Id).ToArray();
        var query=new ProductQuery(Q:"needle",Sort:sort,Descending:descending,PageSize:50);var all=await repository.ListAsync(f.Tenant,f.Actor,query,default);Assert.Equal(7,all.Total);Assert.Equal(expected,all.Items.Select(x=>x.Id));
        for(int i=0;i<expected.Length;i++){var page=await repository.ListAsync(f.Tenant,f.Actor,query with{Page=i+1,PageSize=1},default);Assert.Equal(7,page.Total);Assert.Equal(expected[i],Assert.Single(page.Items).Id);}
        var empty=await repository.ListAsync(f.Tenant,f.Actor,query with{Page=expected.Length+1,PageSize=1},default);Assert.Empty(empty.Items);
    }
    [Theory, InlineData(false), InlineData(true)]
    public async Task ProductReadHoldsCoherentRootPriceAndVersionWhileUnrelatedProductCanWrite(bool list)
    {
        await using var f=await Database.Create();var gate=new ReadGate();await using var reader=f.Context(gate);var reading=Read(f,reader,list);await gate.Arrived.Task.WaitAsync(TimeSpan.FromSeconds(10));
        try
        {
            await using var independent=f.Context();var third=f.Products[2];await f.Repository(independent).ActiveAsync(f.Tenant,f.Actor,third.Id,new(false,third.Version),default).WaitAsync(TimeSpan.FromSeconds(5));
            await using var writer=f.Context();var sid=await Session(writer);var first=f.Products[0];var writing=f.Repository(writer).WriteAsync(f.Tenant,f.Actor,new(first.Id,first.Data with{Name="Changed"},[new("PLN",new(99),"Gross")],first.Version),false,default);
            await WaitForLock(f,sid);Assert.False(writing.IsCompleted);gate.Release.TrySetResult();var seen=await reading;var after=(await writing).Current;
            Assert.Equal(first.Version,seen.Version);Assert.Equal(first.Data.Name,seen.Data.Name);Assert.Equal(10,seen.Prices.Single().Amount.Value);Assert.NotEqual(seen.Version,after.Version);Assert.Equal(99,after.Prices.Single().Amount.Value);
        }
        finally{gate.Release.TrySetResult();}
    }
    [Theory, InlineData("permission",false), InlineData("membership",false), InlineData("tenant",false), InlineData("permission",true), InlineData("membership",true), InlineData("tenant",true)]
    public async Task ProductReadAuthorizationProtectionLastsUntilActualCommit(string mode,bool list)
    {
        await using var f=await Database.Create();var gate=new CommitGate();await using var reader=f.Context(gate);var reading=Read(f,reader,list);await gate.Arrived.Task.WaitAsync(TimeSpan.FromSeconds(10));
        try
        {
            await using var revoke=f.Context();var session=await Session(revoke);
            async Task Revoke(){await using var tx=await TenantAuthorizationTransactions.BeginAuthorizationChangeAsync(revoke,f.Tenant);if(mode=="permission")revoke.Add(new TenantPermissionOverride{TenantId=f.Tenant,UserId=f.Actor,Permission=TenantPermissions.ProductsRead,Value=TenantPermissionOverrideValue.Deny,UpdatedBy=f.Actor,UpdatedAt=DateTimeOffset.UtcNow});else if(mode=="membership")revoke.UserTenants.Remove(await revoke.UserTenants.SingleAsync(x=>x.TenantId==f.Tenant));else(await revoke.Tenants.SingleAsync(x=>x.Id==f.Tenant)).IsActive=false;await revoke.SaveChangesAsync();await tx.CommitAsync();}
            var revoking=Revoke();await WaitForLock(f,session);Assert.False(revoking.IsCompleted);gate.Release.TrySetResult();await reading;await revoking;
            await using var after=f.Context();await Assert.ThrowsAsync<TenantPermissionDeniedException>(()=>Read(f,after,list));
        }
        finally{gate.Release.TrySetResult();}
    }
    [Fact]
    public async Task ProductBatchCancellationReleasesPartiallyAcquiredLocksAndCanReadAgain()
    {
        await using var f=await Database.Create();await using var blocker=f.Context();await using var tx=await TenantAuthorizationTransactions.BeginBusinessAsync(blocker,f.Tenant,[]);
        await using var c=blocker.Database.GetDbConnection().CreateCommand();c.Transaction=tx.GetDbTransaction();c.CommandText="DECLARE @r int; EXEC @r=sys.sp_getapplock @Resource=@resource,@LockMode='Exclusive',@LockOwner='Transaction',@LockTimeout=1000; SELECT @r";c.Parameters.Add(new SqlParameter("@resource",$"xKsef:product:{f.Tenant:N}:{f.Products[1].Id:N}"));Assert.True(Convert.ToInt32(await c.ExecuteScalarAsync())>=0);
        await using var reader=f.Context();var session=await Session(reader);using var cancel=new CancellationTokenSource();var reading=Read(f,reader,true,cancel.Token);await WaitForLock(f,session);
        await using(var observe=new SqlConnection(f.Connection)){await observe.OpenAsync();await using var check=observe.CreateCommand();check.CommandText="SELECT COUNT(*) FROM sys.dm_tran_locks WHERE request_session_id=@id AND resource_database_id=DB_ID() AND resource_type='APPLICATION' AND request_status='GRANT' AND request_mode='S'";check.Parameters.AddWithValue("@id",session);Assert.True(Convert.ToInt32(await check.ExecuteScalarAsync())>=2);}
        cancel.Cancel();await Assert.ThrowsAnyAsync<OperationCanceledException>(()=>reading);Assert.Null(reader.Database.CurrentTransaction);await tx.RollbackAsync();
        await using(var writer=f.Context()){var first=f.Products[0];await f.Repository(writer).ActiveAsync(f.Tenant,f.Actor,first.Id,new(false,first.Version),default).WaitAsync(TimeSpan.FromSeconds(5));}
        await using var fresh=f.Context();Assert.Single((await f.Repository(fresh).ListAsync(f.Tenant,f.Actor,new(Active:"inactive"),default)).Items);
    }
    [Fact]
    public async Task ProductReadFailureRollsBackSharedLocksWithoutChangingAggregate()
    {
        await using var f=await Database.Create();await using(var reader=f.Context(new ReadFailure())){await Assert.ThrowsAsync<IOException>(()=>Read(f,reader,true));Assert.Null(reader.Database.CurrentTransaction);}
        await using var db=f.Context();var first=f.Products[0];var current=await f.Repository(db).GetAsync(f.Tenant,f.Actor,first.Id,default);Assert.Equal(first.Version,current.Version);Assert.Equal(10,current.Prices.Single().Amount.Value);
        await f.Repository(db).ActiveAsync(f.Tenant,f.Actor,first.Id,new(false,first.Version),default).WaitAsync(TimeSpan.FromSeconds(5));
    }
    [Fact]
    public async Task ProductBatchPreservesPerProductWaitsBeyondDefaultCommandTimeout()
    {
        await using var f=await Database.Create();
        await using(var seed=f.Context()){var fourth=await f.Repository(seed).WriteAsync(f.Tenant,f.Actor,new(Guid.Parse("00000000-0000-0000-0000-000000000004"),new("D"),[new("PLN",new(10),"Net")]),true,default);f.Products.Add(fourth.Current);}
        var holders=new List<(SqlConnection Connection,SqlTransaction Transaction)>();
        try
        {
            foreach(var product in f.Products)
            {
                var sql=new SqlConnection(f.Connection);await sql.OpenAsync();var tx=(SqlTransaction)await sql.BeginTransactionAsync();holders.Add((sql,tx));await using var lockCommand=sql.CreateCommand();lockCommand.Transaction=tx;
                lockCommand.CommandText="DECLARE @r int; EXEC @r=sys.sp_getapplock @Resource=@resource,@LockMode='Exclusive',@LockOwner='Transaction',@LockTimeout=1000; SELECT @r";lockCommand.Parameters.AddWithValue("@resource",$"xKsef:product:{f.Tenant:N}:{product.Id:N}");Assert.True(Convert.ToInt32(await lockCommand.ExecuteScalarAsync())>=0);
            }
            await using var reader=f.Context();var session=await Session(reader);var reading=f.Repository(reader).ListAsync(f.Tenant,f.Actor,new(PageSize:100),default);
            foreach(var holder in holders)
            {
                await WaitForLock(f,session);
                // Four observed SQL lock waits of eight seconds exceed a default 30s command timeout,
                // while every individual wait remains within the established ten-second lock budget.
                await Task.Delay(TimeSpan.FromSeconds(8));await holder.Transaction.RollbackAsync();
            }
            var page=await reading;Assert.Equal(f.Products.Select(x=>x.Id),page.Items.Select(x=>x.Id));Assert.Equal(f.Products.Select(x=>x.Version),page.Items.Select(x=>x.Version));Assert.All(page.Items,x=>Assert.Equal(10,x.Prices.Single().Amount.Value));
        }
        finally{foreach(var holder in holders){await holder.Transaction.DisposeAsync();await holder.Connection.DisposeAsync();}}
    }
}
