using System.Runtime.CompilerServices;
using System.Data.Common;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using xKsef.Domain.SalesInvoices;
using xKsef.Infrastructure.ReferenceData;

namespace xKsef.Infrastructure.Persistence;

// Optional declaration for callers retaining earlier parent work. Normal invoice writes acquire these before their first DML.
public static class SalesInvoiceSourceLocks
{
    private sealed class State { public bool Initialized; public HashSet<Guid> Products { get; }=[]; public string LastProduct=""; }
    private static readonly ConditionalWeakTable<DbTransaction,State> States=new();
    public static async Task AcquireAsync(AppDbContext db, Guid tenant, Guid invoice, IReadOnlyCollection<Guid> products, CancellationToken ct=default)
    {
        await TenantAuthorizationTransactions.VerifySourceDocumentAsync(db,tenant,invoice,ct);
        var tx=db.Database.CurrentTransaction!.GetDbTransaction();var state=States.GetOrCreateValue(tx);
        var ordered=TenantAuthorizationTransactions.OrderIds(products).ToArray();var added=ordered.Where(id=>!state.Products.Contains(id)).ToArray();
        TenantAuthorizationTransactions.RecordSourceProductLocks(db,tenant,ordered,false);
        if (TenantAuthorizationTransactions.SourceDmlStarted(db) && (!state.Initialized || added.Length!=0)) throw new InvalidOperationException("Declare all invoice source resources before parent DML.");
        if (added.Length>0 && string.CompareOrdinal(added[0].ToString("N"),state.LastProduct)<0) throw new InvalidOperationException("Acquire product sources in global ID order.");
        if (state.Initialized)
        {
            await TenantAuthorizationTransactions.VerifyAsync(db,$"xKsef:vat-settings:{tenant:N}","Shared",ct);
            await TenantAuthorizationTransactions.VerifyAsync(db,ReferenceCatalogTransactions.Resource,"Shared",ct);
            foreach(var batch in ordered.Where(state.Products.Contains).Chunk(100))
            {
                await using var verify=db.Database.GetDbConnection().CreateCommand();verify.Transaction=tx;
                verify.CommandText="SELECT COUNT(*) FROM OPENJSON(@ids) WHERE APPLOCK_MODE('public',@prefix+[value],'Transaction')<>'Shared'";
                var ids=verify.CreateParameter();ids.ParameterName="@ids";ids.Value=JsonSerializer.Serialize(batch.Select(id=>id.ToString("N")));verify.Parameters.Add(ids);
                var prefix=verify.CreateParameter();prefix.ParameterName="@prefix";prefix.Value=$"xKsef:product:{tenant:N}:";verify.Parameters.Add(prefix);
                if(Convert.ToInt32(await verify.ExecuteScalarAsync(ct))!=0){await SalesInvoicePersistenceScope.AbortAsync(db,db.Database.CurrentTransaction!,db.Database.GetDbConnection());throw new InvalidOperationException("Product source protection was lost.");}
            }
        }
        else
        {
            if(!await SqlTransactionLocks.AcquireSharedAsync(db,$"xKsef:vat-settings:{tenant:N}",10000,ct))throw new SalesInvoiceConflictException();
            await ReferenceCatalogTransactions.LockAsync(db,"Shared",ct);state.Initialized=true;
        }
        if(added.Length>0)System.Diagnostics.Activity.Current?.AddEvent(new("before-product-locks"));
        foreach(var batch in added.Chunk(100))
        {
            await ProductWriteGuard.LockReadAsync(db,tenant,batch,ct);
            TenantAuthorizationTransactions.RecordSourceProductLocks(db,tenant,batch,true);
            foreach(var id in batch)state.Products.Add(id);state.LastProduct=batch[^1].ToString("N");
            System.Diagnostics.Activity.Current?.AddEvent(new("product-lock-batch-acquired",tags:new(){{"count",batch.Length}}));
        }
    }
}
