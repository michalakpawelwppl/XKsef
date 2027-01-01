using System.Data.Common;
using System.Diagnostics;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using xKsef.Application.SalesInvoices;
using xKsef.Application.SalesInvoices.Snapshots;
using xKsef.Application.Tenants;
using xKsef.Contracts.SalesInvoices;
using xKsef.Domain.InvoiceNumberSeries;
using xKsef.Domain.Products;
using xKsef.Domain.SalesInvoices;
using xKsef.Domain.SalesInvoices.Calculation;
using xKsef.Domain.Tenants;
using xKsef.Infrastructure.Persistence;
using xKsef.Infrastructure.Persistence.Repositories;
using xKsef.Infrastructure.Products;
using xKsef.Infrastructure.ReferenceData;
using xKsef.Infrastructure.Tenants;

namespace xKsef.Tests.Integration;

[Collection(LocalDbIntegrationCollection.Name)]
public sealed class ProductSourceSqlTests
{
    private sealed class Database(SqlServerTestDatabase owned) : IAsyncDisposable
    {
        private bool Mars { get; init; }
        private string Name=>owned.Name;
        public Guid Tenant { get; }=Guid.NewGuid();public Guid Series { get; private set; }public string Actor { get; }="source-actor";
        public string Connection=>new SqlConnectionStringBuilder(owned.InstanceConnectionString){MultipleActiveResultSets=Mars}.ConnectionString;
        public AppDbContext Context(params IInterceptor[] interceptors)=>new(new DbContextOptionsBuilder<AppDbContext>().UseSqlServer(Connection).AddInterceptors(interceptors).Options);
        public ITenantPermissionService Rights(AppDbContext db)=>new TenantPermissionService(new TenantAccessService(db),new TenantPermissionOverrideReader(db),db);
        public SalesInvoiceProductSources Sources(AppDbContext db)=>new(db,Rights(db));
        public static async Task<Database> Create(int products=1,bool mars=false,bool rcsi=false)
        {
            var f=new Database(await SqlServerTestDatabase.CreateEmptyAsync()){Mars=mars};
            try
            {
                await using(var master=new SqlConnection(new SqlConnectionStringBuilder(f.Connection){InitialCatalog="master"}.ConnectionString)){await master.OpenAsync();await using var mode=new SqlCommand($"ALTER DATABASE [{f.Name}] SET READ_COMMITTED_SNAPSHOT {(rcsi?"ON":"OFF")} WITH ROLLBACK IMMEDIATE;",master);await mode.ExecuteNonQueryAsync();}
                await using var db=f.Context();await db.Database.MigrateAsync();db.Users.Add(new(){Id=f.Actor,UserName=f.Actor});
                db.Tenants.Add(new(){Id=f.Tenant,Name="Synthetic",TaxEntity=new(){Name="Synthetic",Nip="8567346215"}});db.UserTenants.Add(new(){TenantId=f.Tenant,UserId=f.Actor,Role="Admin"});await db.SaveChangesAsync();db.ChangeTracker.Clear();
                var series=xKsef.Domain.InvoiceNumberSeries.InvoiceNumberSeries.Create(f.Tenant,new("Sources","FV","{prefix}/{number}",1,NumberSeriesResetMode.None),f.Actor,DateTimeOffset.UtcNow);db.Add(series);await db.SaveChangesAsync();f.Series=series.Id;db.ChangeTracker.Clear();
                await new ReferenceCatalogPublisher(db).PublishAsync(BundledReferenceCatalog.Read());
                var catalog=BundledReferenceCatalog.Read();var vat=catalog.VatRates.Single(v=>v.Code=="23");var data=JsonSerializer.Serialize(new ProductData{Name="Synthetic",Unit="szt.",DefaultTaxCode="23",VatReference=new(catalog.Sequence,catalog.Version,vat.Id,JsonSerializer.Serialize(vat),"Catalog")});
                await using var sql=new SqlConnection(f.Connection);await sql.OpenAsync();await using var command=sql.CreateCommand();command.CommandTimeout=120;
                command.CommandText="SET QUOTED_IDENTIFIER ON; SET ANSI_NULLS ON; SET ANSI_PADDING ON; SET ANSI_WARNINGS ON; SET ARITHABORT ON; SET CONCAT_NULL_YIELDS_NULL ON; SET NUMERIC_ROUNDABORT OFF; WITH n AS(SELECT TOP(@count) ROW_NUMBER() OVER(ORDER BY (SELECT NULL)) n FROM sys.all_objects a CROSS JOIN sys.all_objects b) INSERT Products(Id,TenantId,Data,Name,Kind,IsActive,CreatedBy,UpdatedBy,CreatedAt,UpdatedAt,CreationHashVersion,CreationPayloadHash) SELECT NEWID(),@tenant,N'{\"Name\":\"Synthetic\",\"Kind\":\"Product\",\"Unit\":\"szt.\",\"DefaultTaxCode\":\"23\"}',N'Synthetic','Product',1,@actor,@actor,SYSDATETIMEOFFSET(),SYSDATETIMEOFFSET(),'product-create/v1',CONVERT(binary(32),0) FROM n; INSERT ProductPrices(TenantId,ProductId,Currency,Amount,PriceBasis) SELECT TenantId,Id,'PLN',12.34567890,0 FROM Products WHERE TenantId=@tenant;";
                command.CommandText=command.CommandText.Replace("N'{\"Name\":\"Synthetic\",\"Kind\":\"Product\",\"Unit\":\"szt.\",\"DefaultTaxCode\":\"23\"}'","@data",StringComparison.Ordinal);
                command.Parameters.AddWithValue("@data",data);command.Parameters.AddWithValue("@count",products);command.Parameters.AddWithValue("@tenant",f.Tenant);command.Parameters.AddWithValue("@actor",f.Actor);await command.ExecuteNonQueryAsync();return f;
            }
            catch{await f.DisposeAsync();throw;}
        }
        public ValueTask DisposeAsync()=>new(owned.DisposeAsync());
        public async Task<SalesInvoiceDraft> Select(AppDbContext db,int count,bool distinct=false)
        {
            var products=await db.Set<Product>().AsNoTracking().OrderBy(p=>p.Id).Take(distinct?count:1).ToArrayAsync();var lines=new List<SalesInvoiceLineInput>();var contexts=new List<ProductSelectionContext>();
            foreach(var batch in Enumerable.Range(0,count).Chunk(200))
            {
                var request=new ResolveProductSelectionsRequest(null,null,"PLN",batch.Select(i=>{var p=products[distinct?i:0];var line=new SalesInvoiceLineDto{Id=Guid.NewGuid(),Quantity=new(1),UnitPrice=new(12.34567890m),Description=new string('A',80),Unit="szt.",ProductCode="SYNTHETIC-INDEX",Gtin="00000000000001",Pkwiu="01.11",Cn="0101",Pkob="111",Gtu="GTU_01"};return new ResolveProductSelectionItem(line.Id,p.Id,Convert.ToBase64String(p.RowVersion),"Select",["Name","Identity","Vat","Exemption","Annex15","Price"],line);}).ToArray());
                var result=await Sources(db).ResolveAsync(Tenant,Actor,request,default);contexts.Add(SalesInvoiceContractMapper.Context(result.Context));
                // Legal later manual names/classifications demonstrate the same previously representable document.
                foreach(var (item,i) in result.Items.Select((r,i)=>(r,i))) lines.Add(SalesInvoiceContractMapper.ToDomain(new(){Lines=[request.Items[i].Line with {SourceSelection=[item.Selection]}]}).Lines[0]);
            }
            return new(){ModelVersion=2,NumberSeriesId=Series,PlannedIssueDate=new(2026,12,18),SaleDateMode=SaleDateMode.SameAsIssueDate,Fa3=new(){Qualifications=SalesInvoiceSnapshotTestData.ConfirmedQualifications()},Seller=new(){Name="Synthetic",Identifier="8567346215",Address=new("PL","Synthetic address")},Buyer=new(){Name="Synthetic buyer",IdentifierKind=TaxIdentifierKind.None},Lines=lines,ProductSelectionContexts=contexts};
        }
    }
    private static string Artifacts
    {
        get => xKsef.Tests.Infrastructure.TestEvidenceDirectory.For("stage6b-implementation");
    }
    private sealed record ReactTransport(int RequestBytes,string Sha256,long NodeMaxRssBytes);
    private static async Task<ReactTransport> ReactBytes(object request,string profile)
    {
        var stem=Path.Combine(Artifacts,$"r05-react-{profile}-{Guid.NewGuid():N}");var input=stem+".input.json";var output=stem+".result.json";
        await File.WriteAllBytesAsync(input,JsonSerializer.SerializeToUtf8Bytes(request,new JsonSerializerOptions(JsonSerializerDefaults.Web)));
        var start=new ProcessStartInfo("node"){RedirectStandardOutput=true,RedirectStandardError=true};foreach(var arg in new[]{"--experimental-strip-types",Path.Combine(xKsef.Tests.Infrastructure.TestEvidenceDirectory.RepositoryRoot,"xKsef.Tests","Infrastructure","measure-react-transport.mjs"),input,output})start.ArgumentList.Add(arg);
        using var process=Process.Start(start)!;var stdout=process.StandardOutput.ReadToEndAsync();var stderr=process.StandardError.ReadToEndAsync();await process.WaitForExitAsync();await File.WriteAllTextAsync(stem+".node.log",await stdout+Environment.NewLine+await stderr);Assert.Equal(0,process.ExitCode);
        return JsonSerializer.Deserialize<ReactTransport>(await File.ReadAllTextAsync(output),new JsonSerializerOptions(JsonSerializerDefaults.Web))!;
    }
    private sealed class CommitGate : DbTransactionInterceptor
    {
        public TaskCompletionSource Arrived { get; }=new(TaskCreationOptions.RunContinuationsAsynchronously);public TaskCompletionSource Release { get; }=new(TaskCreationOptions.RunContinuationsAsynchronously);
        public override async ValueTask<InterceptionResult> TransactionCommittingAsync(DbTransaction tx,TransactionEventData data,InterceptionResult result,CancellationToken ct=default){Arrived.TrySetResult();await Release.Task.WaitAsync(ct);return result;}
    }
    private sealed class CommitTimer : DbTransactionInterceptor
    {
        public DateTimeOffset CommittedAt { get; private set; }
        public override Task TransactionCommittedAsync(DbTransaction transaction,TransactionEndEventData data,CancellationToken ct=default){CommittedAt=DateTimeOffset.UtcNow;return Task.CompletedTask;}
    }
    private sealed class Budget : DbCommandInterceptor
    {
        public int MaxParameters { get; private set; }public int ProductQueries { get; private set; }public int PriceQueries { get; private set; }public int CatalogLoads { get; private set; }
        public void Reset(){MaxParameters=0;ProductQueries=0;PriceQueries=0;CatalogLoads=0;}
        private void Observe(DbCommand command){MaxParameters=Math.Max(MaxParameters,command.Parameters.Count);if(command.CommandText.Contains("xKsef:ProductSources:Products"))ProductQueries++;if(command.CommandText.Contains("xKsef:ProductSources:Prices"))PriceQueries++;if(command.CommandText.Contains("FROM [ReferenceCatalogHead]"))CatalogLoads++;}
        public override ValueTask<InterceptionResult<DbDataReader>> ReaderExecutingAsync(DbCommand command,CommandEventData data,InterceptionResult<DbDataReader> result,CancellationToken ct=default){Observe(command);return ValueTask.FromResult(result);}
        public override ValueTask<InterceptionResult<int>> NonQueryExecutingAsync(DbCommand command,CommandEventData data,InterceptionResult<int> result,CancellationToken ct=default){Observe(command);return ValueTask.FromResult(result);}
    }
    private static Task<SalesInvoice> Write(Database f,AppDbContext db,SalesInvoiceDraft draft,Guid id,CancellationToken ct=default)
        =>new SalesInvoiceRepository(db).WriteDraftAsync(f.Tenant,id,null,async(_,token)=>SalesInvoice.Create(f.Tenant,await f.Sources(db).PrepareAsync(f.Tenant,f.Actor,id,null,draft,null,token),f.Actor,DateTimeOffset.UtcNow,new(),invoiceId:id),ct,async token=>{if(!await f.Rights(db).HasPermissionAsync(f.Actor,f.Tenant,TenantPermissions.SalesInvoicesEditDraft,token))throw new TenantPermissionDeniedException(TenantPermissions.SalesInvoicesEditDraft);});
    private static async Task WaitForLock(Database f,int session)
    {
        using var timeout=new CancellationTokenSource(TimeSpan.FromSeconds(15));await using var sql=new SqlConnection(f.Connection);await sql.OpenAsync(timeout.Token);await using var command=new SqlCommand("SELECT COUNT(*) FROM sys.dm_exec_requests WHERE session_id=@id AND database_id=DB_ID() AND wait_type LIKE 'LCK[_]M[_]%'",sql);command.Parameters.AddWithValue("@id",session);
        while(Convert.ToInt32(await command.ExecuteScalarAsync(timeout.Token))==0)await Task.Delay(20,timeout.Token);
    }
    [Theory]
    [InlineData(false,false,"Product")] [InlineData(false,true,"Product")] [InlineData(true,false,"Product")] [InlineData(true,true,"Product")]
    [InlineData(false,false,"Active")] [InlineData(false,false,"Rights")] [InlineData(false,false,"Membership")] [InlineData(false,false,"Tenant")]
    [InlineData(false,false,"Settings")] [InlineData(false,false,"Publication")] [InlineData(false,false,"OtherProduct")]
    public async Task ProductSources6BRealCommitProtectionAndIndependentProducts(bool mars,bool rcsi,string resource)
    {
        await using var f=await Database.Create(2,mars,rcsi);SalesInvoiceDraft draft;
        await using(var prepare=f.Context())draft=await f.Select(prepare,1);
        var productId=draft.Lines[0].SourceSelection![0].ProductId;
        var gate=new CommitGate();await using var writing=f.Context(gate);await using var mutation=f.Context();
        var productRepository=new ProductRepository(mutation,f.Rights(mutation),TimeProvider.System);
        var target=resource=="OtherProduct"?await mutation.Set<Product>().AsNoTracking().Where(p=>p.Id!=productId).Select(p=>p.Id).SingleAsync():productId;
        var product=await productRepository.GetAsync(f.Tenant,f.Actor,target,default);
        await mutation.Database.OpenConnectionAsync();var session=((SqlConnection)mutation.Database.GetDbConnection()).ServerProcessId;
        var save=Write(f,writing,draft,Guid.NewGuid());
        try
        {
            await gate.Arrived.Task.WaitAsync(TimeSpan.FromSeconds(20));
            Task change=resource switch
            {
                "Product" or "OtherProduct"=>productRepository.WriteAsync(f.Tenant,f.Actor,new(product.Id,product.Data with {Name="Concurrent"},product.Prices,product.Version),false,default),
                "Active"=>productRepository.ActiveAsync(f.Tenant,f.Actor,product.Id,new(false,product.Version),default),
                "Rights"=>new TenantPermissionAdministrationService(mutation,f.Rights(mutation),new TenantAccessService(mutation),TimeProvider.System).SetAsync(f.Tenant,f.Actor,f.Actor,TenantPermissions.ProductsRead,new("Deny")),
                "Membership"=>TestAuthorizationWrites.DeleteAsync(mutation,mutation.UserTenants.Where(u=>u.TenantId==f.Tenant&&u.UserId==f.Actor)),
                "Tenant"=>TestAuthorizationWrites.UpdateAsync(mutation,mutation.Tenants.Where(t=>t.Id==f.Tenant),t=>t.IsActive=false),
                "Settings"=>new VatSettingsService(mutation,f.Rights(mutation)).WriteAsync(f.Tenant,f.Actor,false,new(new(DefaultCode:"8"),null),default),
                "Publication"=>new ReferenceCatalogPublisher(mutation).PublishAsync(BundledReferenceCatalog.Read() with {Sequence=3,Version="source-concurrency-3"}),
                _=>throw new ArgumentException()
            };
            if(resource=="OtherProduct")await change.WaitAsync(TimeSpan.FromSeconds(15));else{await WaitForLock(f,session);Assert.False(change.IsCompleted);}
            Assert.False(save.IsCompleted);gate.Release.TrySetResult();var saved=await save;await change;
            Assert.Equal("Synthetic",saved.ToDraft().Lines[0].ProductSourceSnapshot!.Name.Value);
            await using var check=f.Context();Assert.Single(await check.SalesInvoices.AsNoTracking().ToArrayAsync());
            if(resource is "Rights" or "Membership" or "Tenant")await Assert.ThrowsAsync<TenantPermissionDeniedException>(()=>Write(f,check,draft,Guid.NewGuid()));
            else if(resource!="OtherProduct")await Assert.ThrowsAsync<ProductException>(()=>Write(f,check,draft,Guid.NewGuid()));
        }
        finally{gate.Release.TrySetResult();try{await save;}catch{/* Preserve the original test failure; owned database disposal follows. */}}
    }
    [Theory] [InlineData(false,false)] [InlineData(false,true)] [InlineData(true,false)] [InlineData(true,true)]
    public async Task ProductSources6BCancelledCommitRollsBackSourcesHistoryAndAllowsNextCommand(bool mars,bool rcsi)
    {
        await using var f=await Database.Create(mars:mars,rcsi:rcsi);SalesInvoiceDraft draft;await using(var prepare=f.Context())draft=await f.Select(prepare,1);
        var gate=new CommitGate();await using var db=f.Context(gate);using var cancelled=new CancellationTokenSource();var id=Guid.NewGuid();var pending=Write(f,db,draft,id,cancelled.Token);
        await gate.Arrived.Task.WaitAsync(TimeSpan.FromSeconds(20));cancelled.Cancel();await Assert.ThrowsAnyAsync<OperationCanceledException>(()=>pending);
        Assert.False(await db.SalesInvoices.AsNoTracking().AnyAsync());Assert.False(await db.Set<xKsef.Domain.SalesInvoices.History.SalesInvoiceHistorySnapshot>().AnyAsync());gate.Release.TrySetResult();
        var next=await Write(f,db,draft,id);Assert.Equal(id,next.Id);Assert.Single(next.Lines);
    }
    [Theory] [InlineData(1,false)] [InlineData(100,false)] [InlineData(1000,false)] [InlineData(10000,false)] [InlineData(1,true)] [InlineData(100,true)] [InlineData(1000,true)] [InlineData(10000,true)]
    public async Task ProductSources6BR05ActualSqlSizeSerializationMemoryAndRoundtripBudget(int count,bool distinct)
    {
        await using var f=await Database.Create(distinct?count:1);var timer=new CommitTimer();var budget=new Budget();await using var db=f.Context(timer,budget);var draft=await f.Select(db,count,distinct);var invoiceId=Guid.NewGuid();Activity? preparation=null;
        using var listener=new ActivityListener{ShouldListenTo=s=>s.Name=="xKsef.ProductSources",Sample=(ref ActivityCreationOptions<ActivityContext> _)=>ActivitySamplingResult.AllDataAndRecorded,ActivityStopped=a=>{if(a.GetTagItem("invoice.id")?.ToString()==invoiceId.ToString())preparation=a;}};ActivitySource.AddActivityListener(listener);
        await db.Database.OpenConnectionAsync();var connection=(SqlConnection)db.Database.GetDbConnection();connection.StatisticsEnabled=true;connection.ResetStatistics();
        var plainDraft=draft with {ProductSelectionContexts=null,Lines=draft.Lines.Select(l=>l with {Id=Guid.NewGuid(),SourceSelection=null}).ToArray()};
        var beforeAllocated=GC.GetTotalAllocatedBytes(true);var beforeWatch=Stopwatch.StartNew();var beforeInvoice=await Write(f,db,plainDraft,Guid.NewGuid());beforeWatch.Stop();beforeAllocated=GC.GetTotalAllocatedBytes(true)-beforeAllocated;var beforeRoundtrips=connection.RetrieveStatistics()["ServerRoundtrips"];db.ChangeTracker.Clear();connection.ResetStatistics();budget.Reset();
        var allocated=GC.GetTotalAllocatedBytes(true);var watch=Stopwatch.StartNew();
        var invoice=await new SalesInvoiceRepository(db).WriteDraftAsync(f.Tenant,invoiceId,null,async(_,ct)=>SalesInvoice.Create(f.Tenant,await f.Sources(db).PrepareAsync(f.Tenant,f.Actor,invoiceId,null,draft,null,ct),f.Actor,DateTimeOffset.UtcNow,new(),invoiceId:invoiceId),default,async ct=>{if(!await f.Rights(db).HasPermissionAsync(f.Actor,f.Tenant,TenantPermissions.SalesInvoicesEditDraft,ct))throw new TenantPermissionDeniedException(TenantPermissions.SalesInvoicesEditDraft);});
        watch.Stop();var sourceCommittedAt=timer.CommittedAt;allocated=GC.GetTotalAllocatedBytes(true)-allocated;var statistics=connection.RetrieveStatistics();var maxParameters=budget.MaxParameters;var productQueries=budget.ProductQueries;var priceQueries=budget.PriceQueries;var catalogLoads=budget.CatalogLoads;
        var options=new JsonSerializerOptions(JsonSerializerDefaults.Web){DefaultIgnoreCondition=JsonIgnoreCondition.WhenWritingNull};var plain=SalesInvoiceContractMapper.ToDataDto(draft with {ProductSelectionContexts=null,Lines=draft.Lines.Select(l=>l with {SourceSelection=null}).ToArray()});
        var input=plain with {ProductSelectionContexts=draft.ProductSelectionContexts!.Select(SalesInvoiceContractMapper.Context).ToArray(),Lines=plain.Lines.Select((l,i)=>l with {SourceSelection=draft.Lines[i].SourceSelection!.Select(SalesInvoiceContractMapper.Selection).ToArray()}).ToArray()};
        int Bytes(object value)=>JsonSerializer.SerializeToUtf8Bytes(value,options).Length;
        var requestBefore=Bytes(new{invoiceId,operationId=Guid.Empty,data=plain});var requestAfter=Bytes(new{invoiceId,operationId=Guid.Empty,data=input});
        var linkTransport=input with {Lines=input.Lines.Select(l=>l with {SourceSelection=l.SourceSelection!.Select(s=>s with {Kind="LinkCreated",CreationIdentity=Convert.ToBase64String(new byte[32])}).ToArray()}).ToArray()};
        var linkCreatedTransportBytes=Bytes(new{invoiceId,operationId=Guid.Empty,data=linkTransport});Assert.True(linkCreatedTransportBytes<=8_000_000);
        var reactSelect=await ReactBytes(new{invoiceId,operationId=Guid.Empty,data=input},$"select-{count}-{distinct}");var reactLink=await ReactBytes(new{invoiceId,operationId=Guid.Empty,data=linkTransport},$"link-{count}-{distinct}");Assert.True(reactSelect.RequestBytes<=8_000_000);Assert.True(reactLink.RequestBytes<=8_000_000);
        var longestCode=BundledReferenceCatalog.Read().VatRates.OrderByDescending(v=>v.Code.Length).First().Code;var explicitLink=linkTransport with {Lines=linkTransport.Lines.Select(l=>l with {SourceSelection=l.SourceSelection!.Select(s=>s with {ExplicitTaxCode=longestCode}).ToArray()}).ToArray()};
        var reactExplicitLink=await ReactBytes(new{invoiceId,operationId=Guid.Empty,data=explicitLink},$"link-explicit-{count}-{distinct}");Assert.True(reactExplicitLink.RequestBytes<=8_000_000);Assert.True(reactExplicitLink.RequestBytes-requestBefore<=4_000_000);
        var apiOptions=new JsonSerializerOptions(JsonSerializerDefaults.Web);int ApiBytes(object value)=>JsonSerializer.SerializeToUtf8Bytes(value,apiOptions).Length;
        var reads=new SalesInvoiceReadService(null!,new SalesInvoiceReadRepository(db),null!,f.Rights(db),new(new()),new InvoiceNumberSeriesRepository(db));
        var fullDto=await reads.ToDtoAsync(invoice,f.Actor);var envelope=new SalesInvoiceOperationResponseDto(Guid.Empty,false,false,new(Guid.Empty,"Succeeded","Created",invoiceId,invoice.Revision,Convert.ToBase64String(invoice.RowVersion),"Draft",null,null,null,null,null),fullDto);
        var serializeAllocated=GC.GetTotalAllocatedBytes(true);var serialization=Stopwatch.StartNew();var responseBytes=ApiBytes(envelope);serialization.Stop();serializeAllocated=GC.GetTotalAllocatedBytes(true)-serializeAllocated;
        var approvalId=Guid.NewGuid();var approvedAt=DateTimeOffset.UtcNow;var approval=new SalesInvoiceApprovalSnapshotWriter().Write(invoice,approvalId,f.Actor,approvedAt);Assert.Contains("fa3-model-v3",approval);
        invoice.Approve(invoice.Revision,f.Actor,approvedAt,approval,approvalId);await new SalesInvoiceRepository(db).SaveAsync(invoice,invoice.RowVersion,default);
        var snapshotBytes=await db.Database.SqlQuery<long>($"SELECT COALESCE(SUM(CONVERT(bigint,DATALENGTH(ProductSourceSnapshot))),0) AS Value FROM SalesInvoiceLines WHERE SalesInvoiceId={invoiceId}").SingleAsync();
        var historyBytes=await db.Database.SqlQuery<long>($"SELECT COALESCE(SUM(CONVERT(bigint,DATALENGTH(Json))),0) AS Value FROM SalesInvoiceHistorySnapshots WHERE InvoiceId={invoiceId}").SingleAsync();
        var snapshotUtf8Bytes=await db.Database.SqlQuery<long>($"SELECT COALESCE(SUM(CONVERT(bigint,DATALENGTH(CONVERT(varchar(max),ProductSourceSnapshot COLLATE Latin1_General_100_BIN2_UTF8)))),0) AS Value FROM SalesInvoiceLines WHERE SalesInvoiceId={invoiceId}").SingleAsync();
        var historyUtf8Bytes=await db.Database.SqlQuery<long>($"SELECT COALESCE(SUM(CONVERT(bigint,DATALENGTH(CONVERT(varchar(max),Json COLLATE Latin1_General_100_BIN2_UTF8)))),0) AS Value FROM SalesInvoiceHistorySnapshots WHERE InvoiceId={invoiceId}").SingleAsync();
        Assert.NotNull(preparation);var lockStart=preparation.Events.First(e=>e.Name=="before-product-locks").Timestamp;var firstBatch=preparation.Events.First(e=>e.Name=="product-lock-batch-acquired").Timestamp;
        var result=new{count,distinct,database=new SqlConnectionStringBuilder(f.Connection).InitialCatalog,requestBefore,requestAfter,linkCreatedTransportBytes,linkProfile="transport-only identity envelope; actual LinkCreated writes covered by API/SQL cases",limitBefore=4_000_000,ownerApprovedLimit=8_000_000,responseBytes,snapshotSqlUtf16Bytes=snapshotBytes,historySqlUtf16Bytes=historyBytes,approvalUtf8Bytes=Encoding.UTF8.GetByteCount(approval),serializationMilliseconds=serialization.Elapsed.TotalMilliseconds,serializationAllocatedBytes=serializeAllocated,writeMilliseconds=watch.Elapsed.TotalMilliseconds,writeAllocatedBytes=allocated,baselineWriteMilliseconds=beforeWatch.Elapsed.TotalMilliseconds,baselineWriteAllocatedBytes=beforeAllocated,baselineSqlRoundtrips=beforeRoundtrips,processPeakWorkingSetBytes=Process.GetCurrentProcess().PeakWorkingSet64,sqlServerRoundtrips=statistics["ServerRoundtrips"],sqlBuffersSent=statistics["BuffersSent"],distinctProductLockResources=distinct?count:1,productReadLockBatches=preparation.Events.Count(e=>e.Name=="product-lock-batch-acquired"),productQueries,priceQueries,catalogLoads,maxParameters,nativeProductLockCommandParameters=2,productLockHoldLowerBoundMs=(sourceCommittedAt-firstBatch).TotalMilliseconds,productLockHoldUpperBoundMs=(sourceCommittedAt-lockStart).TotalMilliseconds};
        await File.WriteAllTextAsync(Path.Combine(Artifacts,$"r05-sql-{count}-{distinct}-{Guid.NewGuid():N}.json"),JsonSerializer.Serialize(new{metricsVersion=2,processId=Environment.ProcessId,result,reactSelect,reactLink,reactExplicitLink,snapshotUtf8Bytes,historyUtf8Bytes},new JsonSerializerOptions{WriteIndented=true}));
        Assert.Equal(1,catalogLoads);Assert.Equal((distinct?count+1999:2000)/2000,productQueries);Assert.Equal(productQueries,priceQueries);Assert.True(maxParameters<=2100);Assert.True(requestBefore<=4_000_000);Assert.True(requestAfter<=8_000_000);Assert.Equal(count,invoice.Lines.Count);Assert.False(db.ChangeTracker.Entries<Product>().Any());Assert.False(db.ChangeTracker.Entries<ProductPrice>().Any());
        var before=new SalesInvoiceCalculator().Calculate(draft);Assert.Equal(before.Gross,invoice.GrossAmount);Assert.Equal("sales-v4",invoice.CalculationVersion);
        // A persisted baseline plus a Name-only refresh exercises the partial-group transport and write path.
        var repository=new SalesInvoiceRepository(db);var editable=await repository.UnapproveAsync(f.Tenant,invoiceId,invoice.RowVersion,invoice.Revision,f.Actor,DateTimeOffset.UtcNow,default);
        var partialLines=new List<SalesInvoiceLineInput>();var partialContexts=new List<ProductSelectionContext>();
        foreach(var batch in editable.ToDraft().Lines.Chunk(200))
        {
            var request=new ResolveProductSelectionsRequest(invoiceId,Convert.ToBase64String(editable.RowVersion),"PLN",batch.Select(l=>new ResolveProductSelectionItem(l.Id,l.SourceProductId!.Value,l.ProductSourceSnapshot!.Name.SourceVersion,"Refresh",["Name"],SalesInvoiceContractMapper.ToDataDto(new(){Lines=[l]}).Lines[0])).ToArray());
            var response=await f.Sources(db).ResolveAsync(f.Tenant,f.Actor,request,default);partialContexts.Add(SalesInvoiceContractMapper.Context(response.Context));
            partialLines.AddRange(response.Items.Select(i=>SalesInvoiceContractMapper.ToDomain(new(){Lines=[i.Proposal with {Description=batch.Single(l=>l.Id==i.Proposal.Id).Description,SourceSelection=[i.Selection]}]}).Lines[0]));
        }
        var partialDraft=editable.ToDraft() with {Lines=partialLines,ProductSelectionContexts=partialContexts};
        var partialDto=SalesInvoiceContractMapper.ToDataDto(partialDraft);partialDto=partialDto with {ProductSelectionContexts=partialContexts.Select(SalesInvoiceContractMapper.Context).ToArray(),Lines=partialDto.Lines.Select((l,i)=>l with {SourceProductId=null,ProductSourceSnapshot=null,VatReference=null,ExemptionReference=null,SourceSelection=partialLines[i].SourceSelection!.Select(SalesInvoiceContractMapper.Selection).ToArray()}).ToArray()};
        var partialRequestBytes=Bytes(new{version=Convert.ToBase64String(editable.RowVersion),draft=partialDto});
        var reactPartial=await ReactBytes(new{version=Convert.ToBase64String(editable.RowVersion),draft=partialDto},$"partial-{count}-{distinct}");Assert.True(reactPartial.RequestBytes<=8_000_000);
        connection.ResetStatistics();budget.Reset();preparation=null;var partialAllocated=GC.GetTotalAllocatedBytes(true);var partialWatch=Stopwatch.StartNew();
        var updated=await repository.WriteDraftAsync(f.Tenant,invoiceId,editable.RowVersion,async(old,ct)=>{var canonical=await f.Sources(db).PrepareAsync(f.Tenant,f.Actor,invoiceId,old!.RowVersion,partialDraft,old.ToDraft(),ct);old.UpdateDraft(canonical,f.Actor,DateTimeOffset.UtcNow,new());return old;},default,async ct=>{if(!await f.Rights(db).HasPermissionAsync(f.Actor,f.Tenant,TenantPermissions.SalesInvoicesEditDraft,ct))throw new TenantPermissionDeniedException(TenantPermissions.SalesInvoicesEditDraft);});
        partialWatch.Stop();var partialCommitted=timer.CommittedAt;partialAllocated=GC.GetTotalAllocatedBytes(true)-partialAllocated;var partialStatistics=connection.RetrieveStatistics();
        var partialResponse=await reads.ToDtoAsync(updated,f.Actor);var partialSerializeAllocated=GC.GetTotalAllocatedBytes(true);var partialSerialization=Stopwatch.StartNew();var partialResponseBytes=ApiBytes(partialResponse);partialSerialization.Stop();partialSerializeAllocated=GC.GetTotalAllocatedBytes(true)-partialSerializeAllocated;
        var partialSnapshotBytes=await db.Database.SqlQuery<long>($"SELECT COALESCE(SUM(CONVERT(bigint,DATALENGTH(ProductSourceSnapshot))),0) AS Value FROM SalesInvoiceLines WHERE SalesInvoiceId={invoiceId}").SingleAsync();
        var partialHistoryBytes=await db.Database.SqlQuery<long>($"SELECT COALESCE(SUM(CONVERT(bigint,DATALENGTH(Json))),0) AS Value FROM SalesInvoiceHistorySnapshots WHERE InvoiceId={invoiceId}").SingleAsync();
        var partialValidation=new SalesInvoiceIssuanceValidator(new()).Validate(updated);Assert.True(partialValidation.IsReadyForIssuance,JsonSerializer.Serialize(partialValidation.Errors));
        var partialApproval=new SalesInvoiceApprovalSnapshotWriter().Write(updated,Guid.NewGuid(),f.Actor,DateTimeOffset.UtcNow);
        Assert.NotNull(preparation);var partialLockStart=preparation.Events.First(e=>e.Name=="before-product-locks").Timestamp;var partialFirstLock=preparation.Events.First(e=>e.Name=="product-lock-batch-acquired").Timestamp;
        var partialResult=new{count,distinct,profile="Name-only Refresh",database=new SqlConnectionStringBuilder(f.Connection).InitialCatalog,requestBytes=partialRequestBytes,responseBytes=partialResponseBytes,snapshotSqlUtf16Bytes=partialSnapshotBytes,historySqlUtf16Bytes=partialHistoryBytes,approvalUtf8Bytes=Encoding.UTF8.GetByteCount(partialApproval),serializationMilliseconds=partialSerialization.Elapsed.TotalMilliseconds,serializationAllocatedBytes=partialSerializeAllocated,writeMilliseconds=partialWatch.Elapsed.TotalMilliseconds,writeAllocatedBytes=partialAllocated,processPeakWorkingSetBytes=Process.GetCurrentProcess().PeakWorkingSet64,sqlServerRoundtrips=partialStatistics["ServerRoundtrips"],productQueries=budget.ProductQueries,priceQueries=budget.PriceQueries,catalogLoads=budget.CatalogLoads,maxParameters=budget.MaxParameters,productLockHoldLowerBoundMs=(partialCommitted-partialFirstLock).TotalMilliseconds,productLockHoldUpperBoundMs=(partialCommitted-partialLockStart).TotalMilliseconds};
        await File.WriteAllTextAsync(Path.Combine(Artifacts,$"r05-partial-{count}-{distinct}-{Guid.NewGuid():N}.json"),JsonSerializer.Serialize(new{metricsVersion=2,processId=Environment.ProcessId,result=partialResult,reactPartial},new JsonSerializerOptions{WriteIndented=true}));
        Assert.True(partialRequestBytes<=8_000_000);Assert.Equal(1,budget.CatalogLoads);Assert.Equal(productQueries,budget.ProductQueries);Assert.True(budget.MaxParameters<=2100);Assert.Equal(before.Gross,updated.GrossAmount);
    }
    [Fact] public async Task ProductSources6BMigrationUpDownUpRetainsOldDataAndRefusesHistoricalDataLoss()
    {
        await using var owned=await SqlServerTestDatabase.CreateEmptyAsync();await using var db=owned.CreateContext();var migrator=db.GetService<IMigrator>();
        const string stage5="20261213100000_AddVatPreferencesAndReferenceSnapshots";const string stage6a="20261215190830_AddTenantProductCatalog";
        await migrator.MigrateAsync(stage5);var tenant=new Tenant{Name="Preserved",TaxEntity=new(){Name="Preserved",Nip="8567346215"}};db.Add(tenant);await db.SaveChangesAsync();db.ChangeTracker.Clear();
        await migrator.MigrateAsync(stage6a);var invoice=Guid.NewGuid();var line=Guid.NewGuid();
        await db.Database.ExecuteSqlInterpolatedAsync($"INSERT SalesInvoiceIdentities(TenantId,InvoiceId) VALUES({tenant.Id},{invoice}); INSERT SalesInvoices(Id,TenantId,DocumentStatus,Kind,Currency,VatMethod,GlobalDiscountBasis,PdfLanguage,CreatedAt,UpdatedAt,CreatedBy,UpdatedBy,Revision,CalculationVersion,CalculationComplete,GlobalDiscountAmount,IsKsefRequired,HasUncertainOutcome,ResultsBeforeGlobalDiscount) VALUES({invoice},{tenant.Id},0,0,'PLN',0,0,0,SYSDATETIMEOFFSET(),SYSDATETIMEOFFSET(),'actor','actor',1,'sales-v4',0,0,1,0,0); INSERT SalesInvoiceLines(Id,TenantId,SalesInvoiceId,Ordinal,Description,Unit,Quantity,UnitPrice,PriceBasis,TaxCode,GlobalDiscountAllocation,VatRoundingAdjustment) VALUES({line},{tenant.Id},{invoice},1,N'Historical','szt.',1.125,12.12345678,0,'23',0,0);");
        const string projection="SELECT i.Id,i.RowVersion,i.Revision,i.Currency,i.CalculationVersion,l.Id LineId,l.Description,l.Quantity,l.UnitPrice FROM SalesInvoices i JOIN SalesInvoiceLines l ON i.TenantId=l.TenantId AND i.Id=l.SalesInvoiceId FOR JSON PATH,INCLUDE_NULL_VALUES";
        async Task<string> Hash(){await using var sql=new SqlConnection(owned.InstanceConnectionString);await sql.OpenAsync();await using var command=new SqlCommand(projection,sql);return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes((string)(await command.ExecuteScalarAsync())!)));}
        var before=await Hash();await migrator.MigrateAsync();Assert.Equal(before,await Hash());Assert.Equal(26,(await db.Database.GetAppliedMigrationsAsync()).Count());
        await migrator.MigrateAsync(stage6a);Assert.Equal(before,await Hash());await migrator.MigrateAsync();Assert.False(db.Database.HasPendingModelChanges());
        // The guarded registry's public coordinator creates v4 operations in API tests; raw isolated SQL probes Down independently of live lines.
        await using(var sql=new SqlConnection(owned.InstanceConnectionString)){await sql.OpenAsync();await using var command=new SqlCommand("INSERT SalesInvoiceOperations(TenantId,OperationId,InvoiceId,Kind,InitiatorId,InitiatorName,CreatedAt,HashVersion,InputHash,Status,ResultCode) VALUES(@tenant,NEWID(),@invoice,0,'actor','actor',SYSDATETIMEOFFSET(),'sales-invoice/v4',CONVERT(binary(32),0),0,'Pending'); DELETE FROM SalesInvoices WHERE Id=@invoice;",sql);command.Parameters.AddWithValue("@tenant",tenant.Id);command.Parameters.AddWithValue("@invoice",invoice);await command.ExecuteNonQueryAsync();}
        var error=await Assert.ThrowsAsync<SqlException>(()=>migrator.MigrateAsync(stage6a));Assert.Equal(51161,error.Number);Assert.Equal(25,(await db.Database.GetAppliedMigrationsAsync()).Count());
        // EF commits each successful Down separately: empty M7-A was removed before the older 6B guard refused.
        Assert.Equal(1,await db.Database.SqlQuery<int>($"SELECT COUNT(*) AS Value FROM SalesInvoiceOperations WHERE TenantId={tenant.Id}").SingleAsync());
        await migrator.MigrateAsync();Assert.Equal(26,(await db.Database.GetAppliedMigrationsAsync()).Count());
        Assert.Equal(1,await db.Database.SqlQuery<int>($"SELECT COUNT(*) AS Value FROM SalesInvoiceOperations WHERE TenantId={tenant.Id}").SingleAsync());
    }
    [Fact] public async Task ProductSources6BMetadataGuardCompositeFkIsJsonAndDeletedDraftDownProtection()
    {
        await using var f=await Database.Create();await using var db=f.Context();var draft=await f.Select(db,1);var id=Guid.NewGuid();var saved=await Write(f,db,draft,id);var line=saved.ToDraft().Lines[0];
        await Assert.ThrowsAsync<InvalidOperationException>(()=>db.Set<SalesInvoiceLine>().Where(l=>l.Id==line.Id).ExecuteUpdateAsync(s=>s.SetProperty(l=>l.SourceProductId,(Guid?)null)));
        saved.UpdateDraft(saved.ToDraft() with {Lines=[line with {ProductSourceSnapshot=line.ProductSourceSnapshot! with {Name=new("AAAAAAAAAAE=","Forged")}}]},f.Actor,DateTimeOffset.UtcNow,new());
        await Assert.ThrowsAsync<InvalidOperationException>(()=>new SalesInvoiceRepository(db).SaveAsync(saved,saved.RowVersion,default));
        await using var sql=new SqlConnection(f.Connection);await sql.OpenAsync();
        await using(var invalid=new SqlCommand("UPDATE SalesInvoiceLines SET ProductSourceSnapshot='not-json' WHERE Id=@line",sql)){invalid.Parameters.AddWithValue("@line",line.Id);var error=await Assert.ThrowsAsync<SqlException>(()=>invalid.ExecuteNonQueryAsync());Assert.Equal(547,error.Number);}
        await using(var invalid=new SqlCommand("UPDATE SalesInvoiceLines SET SourceProductId=NEWID() WHERE Id=@line",sql)){invalid.Parameters.AddWithValue("@line",line.Id);var error=await Assert.ThrowsAsync<SqlException>(()=>invalid.ExecuteNonQueryAsync());Assert.Equal(547,error.Number);}
        var restored=await new SalesInvoiceRepository(db).GetAsync(f.Tenant,id,true,default)??throw new InvalidOperationException();var approvalId=Guid.NewGuid();var approvedAt=DateTimeOffset.UtcNow;var snapshot=new SalesInvoiceApprovalSnapshotWriter().Write(restored,approvalId,f.Actor,approvedAt);restored.Approve(restored.Revision,f.Actor,approvedAt,snapshot,approvalId);await new SalesInvoiceRepository(db).SaveAsync(restored,restored.RowVersion,default);await new SalesInvoiceRepository(db).UnapproveAsync(f.Tenant,id,restored.RowVersion,restored.Revision,f.Actor,DateTimeOffset.UtcNow,default);
        await using(var delete=new SqlCommand("DELETE SalesInvoices WHERE Id=@id",sql)){delete.Parameters.AddWithValue("@id",id);await delete.ExecuteNonQueryAsync();}
        db.ChangeTracker.Clear();var down=await Assert.ThrowsAsync<SqlException>(()=>db.GetService<IMigrator>().MigrateAsync("20261215190830_AddTenantProductCatalog"));Assert.Equal(51161,down.Number);Assert.True(await db.Set<xKsef.Domain.SalesInvoices.History.SalesInvoiceHistorySnapshot>().AnyAsync(s=>s.InvoiceId==id&&s.FormatVersion==2));
    }
    [Theory]
    [InlineData(false,"C627BEF512A6D80A519FAC3917F954DB99B848CB7BFFB57027AA6A42880645D3")]
    [InlineData(true,"DBA5CC02FC2F4EB1A65332DCF56DAFCF8BDBC4D6DB6EE60E79D26CAE811627E7")]
    public async Task ProductSources6BProductCreateFrozenV1AndV2Identity(bool contextual,string expected)
    {
        await using var f=await Database.Create();await using var db=f.Context();var repository=new ProductRepository(db,f.Rights(db),TimeProvider.System);
        var request=new xKsef.Contracts.Products.ProductWriteRequest(Guid.NewGuid(),new("Frozen"),[],CreateSource:contextual?new("LocalLine",null,Guid.Parse("60000000-0000-0000-0000-000000000003"),null):null);
        var first=await repository.WriteAsync(f.Tenant,f.Actor,request,true,default);var stored=await db.Set<Product>().AsNoTracking().SingleAsync(p=>p.Id==request.ProductId);Assert.Equal(expected,Convert.ToHexString(stored.CreationPayloadHash));Assert.Equal(contextual?"product-create/v2":"product-create/v1",stored.CreationHashVersion);Assert.Equal(stored.CreatedAt,stored.UpdatedAt);
        var replay=await repository.WriteAsync(f.Tenant,f.Actor,request,true,default);Assert.True(replay.Replayed);Assert.Equal(first.CreationIdentity,replay.CreationIdentity);
        if(contextual)await Assert.ThrowsAsync<ProductException>(()=>repository.WriteAsync(f.Tenant,f.Actor,request with {CreateSource=request.CreateSource! with {LineId=Guid.NewGuid()}},true,default));
    }
    [Theory] [InlineData(1205)] [InlineData(1222)] [InlineData(0)]
    public async Task ProductSources6BActualSourceSqlFailureRollsBackAndNextUnitCanRetry(int number)
    {
        await using var f=await Database.Create();SalesInvoiceDraft draft;await using(var prepare=f.Context())draft=await f.Select(prepare,1);var product=draft.Lines[0].SourceSelection![0].ProductId;var invoice=Guid.NewGuid();
        await using var blocker=new SqlConnection(f.Connection);await blocker.OpenAsync();await using var transaction=(SqlTransaction)await blocker.BeginTransactionAsync();
        var resource=$"xKsef:product:{f.Tenant:N}:{product:N}";
        async Task LockProduct(){await using var command=new SqlCommand("DECLARE @r int;EXEC @r=sys.sp_getapplock @Resource=@resource,@LockMode='Exclusive',@LockOwner='Transaction',@LockTimeout=15000;IF @r<0 THROW 51099,'Synthetic source blocker timeout',1;",blocker,transaction);command.Parameters.AddWithValue("@resource",resource);await command.ExecuteNonQueryAsync();}
        if(number==0)await LockProduct();else{await using var command=new SqlCommand("SELECT Id FROM Products WITH(XLOCK,ROWLOCK) WHERE TenantId=@tenant AND Id=@id",blocker,transaction);command.Parameters.AddWithValue("@tenant",f.Tenant);command.Parameters.AddWithValue("@id",product);await command.ExecuteScalarAsync();}
        await using var worker=f.Context();await worker.Database.OpenConnectionAsync();await worker.Database.ExecuteSqlRawAsync(number==1222?"SET LOCK_TIMEOUT 300":"SET DEADLOCK_PRIORITY LOW");
        var write=Write(f,worker,draft,invoice);Task? competing=null;
        if(number==1205){await WaitForLock(f,((SqlConnection)worker.Database.GetDbConnection()).ServerProcessId);competing=LockProduct();}
        var error=await Record.ExceptionAsync(()=>write.WaitAsync(TimeSpan.FromSeconds(25)));Assert.NotNull(error);
        static IEnumerable<Exception> Causes(Exception e){yield return e;if(e is AggregateException aggregate){foreach(var child in aggregate.InnerExceptions)foreach(var cause in Causes(child))yield return cause;}else if(e.InnerException is {} inner)foreach(var cause in Causes(inner))yield return cause;}
        if(number==0)Assert.Contains(Causes(error),e=>e is ProductException {Conflict:true});else Assert.Contains(Causes(error),e=>e is SqlException sql&&sql.Number==number);
        if(competing is not null)await competing.WaitAsync(TimeSpan.FromSeconds(10));await transaction.RollbackAsync();
        await using var fresh=f.Context();Assert.False(await fresh.SalesInvoices.AnyAsync(i=>i.Id==invoice));Assert.False(await fresh.Set<xKsef.Domain.SalesInvoices.History.SalesInvoiceHistorySnapshot>().AnyAsync(s=>s.InvoiceId==invoice));
        var retry=await Write(f,fresh,draft,invoice);Assert.Equal(product,retry.Lines[0].SourceProductId);Assert.Equal(12.34567890m,retry.Lines[0].UnitPrice);
    }
}
