using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Data.SqlClient;
using System.Text.Json;
using xKsef.Domain.Products;
namespace xKsef.Infrastructure.Persistence;
internal static class ProductWriteGuard
{
    private static string Key(Guid tenant,Guid id) => $"xKsef:product:{tenant:N}:{id:N}";
    public static async Task LockAsync(AppDbContext db,Guid tenant,Guid id,CancellationToken ct)
    {
        await TenantAuthorizationTransactions.EnsureAsync(db,tenant,false,ct);
        if(!await SqlTransactionLocks.AcquireAsync(db,Key(tenant,id),10000,ct)) throw new ProductException("ProductVersionConflict",conflict:true);
    }
    public static Task LockReadAsync(AppDbContext db,Guid tenant,Guid id,CancellationToken ct) => LockReadAsync(db,tenant,[id],ct);
    public static async Task LockReadAsync(AppDbContext db,Guid tenant,IReadOnlyCollection<Guid> ids,CancellationToken ct)
    {
        if(ids.Count>100) throw new ArgumentException("A product read lock batch must contain at most one page of IDs.");
        await TenantAuthorizationTransactions.EnsureAsync(db,tenant,false,ct);
        if(ids.Count==0)return;
        await using var command=db.Database.GetDbConnection().CreateCommand();command.Transaction=db.Database.CurrentTransaction!.GetDbTransaction();
        // Preserve the existing ten-second wait per resource when several waits share one command.
        command.CommandTimeout=30+10*ids.Count;
        command.CommandText="DECLARE @result int=0,@ordinal int=0,@count int,@resource nvarchar(255); DECLARE @ids TABLE([Ordinal] int PRIMARY KEY,[Id] nvarchar(32)); INSERT @ids SELECT CONVERT(int,[key]),[value] FROM OPENJSON(@products); SELECT @count=COUNT(*) FROM @ids; WHILE @ordinal<@count AND @result>=0 BEGIN SELECT @resource=@prefix+[Id] FROM @ids WHERE [Ordinal]=@ordinal; EXEC @result=sys.sp_getapplock @Resource=@resource,@LockMode='Shared',@LockOwner='Transaction',@LockTimeout=10000; SET @ordinal=@ordinal+1; END; SELECT @result;";
        command.Parameters.Add(new SqlParameter("@products",JsonSerializer.Serialize(TenantAuthorizationTransactions.OrderIds(ids).Select(x=>x.ToString("N")))));
        command.Parameters.Add(new SqlParameter("@prefix",$"xKsef:product:{tenant:N}:"));
        int result;
        try { result=Convert.ToInt32(await command.ExecuteScalarAsync(ct)); }
        catch(Exception e) when(ct.IsCancellationRequested && e is SqlException or InvalidOperationException) { throw new OperationCanceledException("Cancelled product read lock batch.",e,ct); }
        if(result==-1) throw new ProductException("ProductVersionConflict",conflict:true);
        if(result<0) {ct.ThrowIfCancellationRequested();throw new xKsef.Application.SalesInvoices.Operations.SalesInvoiceOperationConflictException("OperationLockUnavailable");}
    }
    public static async Task ValidateAsync(AppDbContext db,CancellationToken ct)
    {
        // Invoice-only scopes must not pay repeated full change detection for the catalog guard.
        var automatic = db.ChangeTracker.AutoDetectChangesEnabled;
        bool hasCatalogEntries;
        try { db.ChangeTracker.AutoDetectChangesEnabled = false; hasCatalogEntries = db.ChangeTracker.Entries().Any(x => x.Entity is Product or ProductPrice); }
        finally { db.ChangeTracker.AutoDetectChangesEnabled = automatic; }
        if (!hasCatalogEntries) return;
        db.ChangeTracker.DetectChanges();
        var prices=db.ChangeTracker.Entries<ProductPrice>().Where(x=>x.State is EntityState.Added or EntityState.Modified or EntityState.Deleted).ToArray();
        foreach(var price in prices)
        {
            var parent=db.ChangeTracker.Entries<Product>().SingleOrDefault(x=>x.Entity.TenantId==price.Entity.TenantId && x.Entity.Id==price.Entity.ProductId) ?? throw new InvalidOperationException("Product price writes require the tracked aggregate root.");
            if(parent.State!=EntityState.Added) parent.Property(x=>x.UpdatedAt).IsModified=true;
            if(price.State==EntityState.Modified && new[]{"TenantId","ProductId","Currency"}.Any(x=>price.Property(x).IsModified)) throw new InvalidOperationException("Product price identity is immutable.");
            if(price.State!=EntityState.Deleted) ProductPrice.Validate(price.Entity.Amount,price.Entity.PriceBasis);
        }
        foreach(var entry in db.ChangeTracker.Entries<Product>().Where(x=>x.State!=EntityState.Unchanged))
        {
            if(entry.State==EntityState.Deleted) throw new NotSupportedException("Products cannot be deleted.");
            if(entry.State==EntityState.Modified && new[]{"Id","TenantId","CreatedBy","CreatedAt","CreationHashVersion","CreationPayloadHash","CreationSource"}.Any(x=>entry.Property(x).IsModified)) throw new InvalidOperationException("Product identity and creation record are immutable.");
            var p=entry.Entity; var normalized=p.Data.Normalize();
            // Creation-state proof survives response loss. Every later mutation advances the audit instant, even with a fixed/adjusted clock.
            if (entry.State==EntityState.Added) p.UpdatedAt=p.CreatedAt;
            else if (p.UpdatedAt<=entry.Property(x=>x.UpdatedAt).OriginalValue) p.UpdatedAt=entry.Property(x=>x.UpdatedAt).OriginalValue.AddTicks(1);
            if(p.Id==Guid.Empty || p.TenantId==Guid.Empty || p.Data!=normalized || p.Name!=normalized.Name || p.Code!=normalized.Code || p.Gtin!=normalized.Gtin || p.Kind!=normalized.Kind || p.CreationPayloadHash.Length!=32) throw new InvalidOperationException("Invalid product aggregate.");
            await TenantAuthorizationTransactions.EnsureAsync(db,p.TenantId,false,ct);
            await TenantAuthorizationTransactions.VerifyAsync(db,Key(p.TenantId,p.Id),"Exclusive",ct);
        }
    }
}
