using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using xKsef.Application.Products;
using xKsef.Application.Tenants;
using xKsef.Application.ReferenceData;
using xKsef.Contracts.Products;
using xKsef.Contracts.SalesInvoices;
using xKsef.Domain.Products;
using xKsef.Domain.ReferenceData;
using xKsef.Domain.SalesInvoices;
using xKsef.Infrastructure.Persistence;
using xKsef.Infrastructure.ReferenceData;
namespace xKsef.Infrastructure.Products;

public sealed class ProductRepository(AppDbContext db, ITenantPermissionService permissions, TimeProvider clock) : IProductRepository
{
    private async Task Authorize(Guid tenant, string user, string permission, CancellationToken ct)
    { if (!await permissions.HasPermissionAsync(user,tenant,permission,ct)) throw new TenantPermissionDeniedException(permission); }
    private IQueryable<Product> Query(Guid tenant) => db.Set<Product>().Where(x => x.TenantId == tenant);
    private static IOrderedQueryable<Product> Sort(IQueryable<Product> rows,ProductQuery q,string? term)
    {
        if(string.IsNullOrEmpty(term))return (q.Sort switch { "code"=>q.Descending?rows.OrderByDescending(x=>x.Code):rows.OrderBy(x=>x.Code), "kind"=>q.Descending?rows.OrderByDescending(x=>x.Kind):rows.OrderBy(x=>x.Kind), _=>q.Descending?rows.OrderByDescending(x=>x.Name):rows.OrderBy(x=>x.Name) }).ThenBy(x=>x.Id);
        var ranked=rows.OrderBy(x=>x.Code==term || x.Gtin==term?0:x.Name.StartsWith(term) || x.Code!=null && x.Code.StartsWith(term) || x.Gtin!=null && x.Gtin.StartsWith(term)?1:2);
        return (q.Sort switch { "code"=>q.Descending?ranked.ThenByDescending(x=>x.Code):ranked.ThenBy(x=>x.Code), "kind"=>q.Descending?ranked.ThenByDescending(x=>x.Kind):ranked.ThenBy(x=>x.Kind), _=>q.Descending?ranked.ThenByDescending(x=>x.Name):ranked.ThenBy(x=>x.Name) }).ThenBy(x=>x.Id);
    }
    private static ProductData Input(ProductDataDto d) => new ProductData { Name=d.Name, Kind=d.Kind, Code=d.Code, Unit=d.Unit, Description=d.Description, Gtin=d.Gtin, Pkwiu=d.Pkwiu, Cn=d.Cn, Pkob=d.Pkob, Gtu=d.Gtu, Procedure=(InvoiceProcedureCode?)d.Procedure, Annex15=(QualificationValue)d.Annex15, DefaultTaxCode=d.DefaultTaxCode, ExemptionMode=d.ExemptionMode, ExemptionId=d.ExemptionId, Exemption=d.Exemption is null ? null : new() { Version=d.Exemption.Version, Kind=(ExemptionBasisKind?)d.Exemption.Kind, Text=d.Exemption.Text } }.Normalize();
    private static ProductDto Dto(Product p)
    {
        var d=p.Data;
        return new(p.Id,new(d.Name,d.Kind,d.Code,d.Unit,d.Description,d.Gtin,d.Pkwiu,d.Cn,d.Pkob,d.Gtu,(int?)d.Procedure,(int)d.Annex15,d.DefaultTaxCode,d.ExemptionMode,d.ExemptionId,d.Exemption is null ? null : new(Kind:(int?)d.Exemption.Kind,Text:d.Exemption.Text)),p.Prices.OrderBy(x=>x.Currency).Select(x=>new ProductPriceDto(x.Currency,new ExactDecimal(x.Amount),x.PriceBasis.ToString())).ToArray(),p.IsActive,Convert.ToBase64String(p.RowVersion));
    }
    public async Task<ProductPage> ListAsync(Guid tenant,string user,ProductQuery q,CancellationToken ct)
    {
        await using var tx=await TenantAuthorizationTransactions.BeginBusinessAsync(db,tenant,[],cancellationToken:ct);
        await Authorize(tenant,user,TenantPermissions.ProductsRead,ct);
        if(q.Page<1 || q.Page>1000000 || q.PageSize is <1 or >100 || q.Q?.Length>200 || q.Active is not ("active" or "inactive" or "all") || q.Kind is not (null or "Product" or "Service") || q.Sort is not ("name" or "code" or "kind")) throw new ProductException("InvalidQuery");
        var rows=Query(tenant).AsNoTracking(); if(q.Active!="all") rows=rows.Where(x=>x.IsActive==(q.Active=="active")); if(q.Kind is not null) rows=rows.Where(x=>x.Kind==q.Kind);
        var term=q.Q?.Trim(); if(!string.IsNullOrEmpty(term)) rows=rows.Where(x=>x.Name.Contains(term) || x.Code!=null && x.Code.Contains(term) || x.Gtin!=null && x.Gtin.Contains(term));
        var total=await rows.CountAsync(ct);
        var ids=await Sort(rows,q,term).Skip((q.Page-1)*q.PageSize).Take(q.PageSize).Select(x=>x.Id).ToArrayAsync(ct);
        await ProductWriteGuard.LockReadAsync(db,tenant,ids,ct);
        // Bound shared locks to one page, then reread the entire aggregate under the writer's resource protocol.
        var selected=rows.Where(x=>ids.Contains(x.Id));
        var page=await Sort(selected,q,term).Include(x=>x.Prices).AsSingleQuery().ToArrayAsync(ct);
        await Authorize(tenant,user,TenantPermissions.ProductsRead,ct);
        var result=new ProductPage(page.Select(Dto).ToArray(),total,q.Page,q.PageSize,await permissions.HasPermissionAsync(user,tenant,TenantPermissions.ProductsWrite,ct),await permissions.HasPermissionAsync(user,tenant,TenantPermissions.ProductsChangeActiveStatus,ct));
        await tx.CommitAsync(ct); return result;
    }
    public async Task<ProductDto> GetAsync(Guid tenant,string user,Guid id,CancellationToken ct)
    {
        await using var tx=await TenantAuthorizationTransactions.BeginBusinessAsync(db,tenant,[],cancellationToken:ct); await Authorize(tenant,user,TenantPermissions.ProductsRead,ct);
        await ProductWriteGuard.LockReadAsync(db,tenant,id,ct);
        var p=await Query(tenant).AsNoTracking().Include(x=>x.Prices).SingleOrDefaultAsync(x=>x.Id==id,ct) ?? throw new KeyNotFoundException();
        await Authorize(tenant,user,TenantPermissions.ProductsRead,ct); await tx.CommitAsync(ct); return Dto(p);
    }
    public async Task<xKsef.Contracts.ReferenceData.ReferenceCatalogDto> OptionsAsync(Guid tenant,string user,CancellationToken ct)
    {
        await using var tx=await TenantAuthorizationTransactions.BeginBusinessAsync(db,tenant,[],cancellationToken:ct); await Authorize(tenant,user,TenantPermissions.ProductsRead,ct);
        var catalog=await new SqlReferenceCatalog(db).ReadAsync(ct) ?? throw new ReferenceCatalogException("ReferenceCatalogNotPublished");
        await Authorize(tenant,user,TenantPermissions.ProductsRead,ct); await tx.CommitAsync(ct); return ReferenceCatalogReadService.ToDto(catalog);
    }
    public async Task<ProductResult> WriteAsync(Guid tenant,string user,ProductWriteRequest r,bool create,CancellationToken ct)
    {
        if(r.ProductId==Guid.Empty || create && r.Version is not null || r.CopySourceId is null && r.CopySourceVersion is not null || r.Data is null || r.Prices is null || r.Prices.Count>1000 || !create && r.CopySourceId is not null) throw new ProductException("InvalidProduct");
        if (r.CreateSource is { } sourceInput && (!create || r.CopySourceId is not null || sourceInput.LineId == Guid.Empty || sourceInput.Kind is not ("SavedInvoiceLine" or "LocalLine") || sourceInput.Kind == "SavedInvoiceLine" && (sourceInput.InvoiceId is null || sourceInput.InvoiceId == Guid.Empty || sourceInput.InvoiceVersion is null) || sourceInput.Kind == "LocalLine" && (sourceInput.InvoiceId is not null || sourceInput.InvoiceVersion is not null))) throw new ProductException("InvalidCreateSource");
        if (r.CreateSource?.InvoiceVersion is { } sourceVersion)
        {
            try { ProductSourceSnapshot.ValidateVersion(sourceVersion); }
            catch (ArgumentException) { throw new ProductException("InvalidCreateSource", "createSource"); }
        }
        var data=Input(r.Data); var prices=r.Prices.Select(x=> x is null ? throw new ProductException("InvalidPrice") : x with { Currency=(x.Currency??"").Trim().ToUpperInvariant() }).OrderBy(x=>x.Currency,StringComparer.Ordinal).ToArray();
        if(prices.Select(x=>x.Currency).Distinct().Count()!=prices.Length) throw new ProductException("DuplicateCurrency","prices");
        foreach(var price in prices) { if(price.Currency.Length!=3 || price.PriceBasis is not ("Net" or "Gross")) throw new ProductException("InvalidPrice","prices"); ProductPrice.Validate(price.Amount.Value,Enum.Parse<PriceBasis>(price.PriceBasis)); }
        var v1Hash=SHA256.HashData(Encoding.UTF8.GetBytes(JsonSerializer.Serialize(new { Version="product-create/v1", Data=data, Prices=prices.Select(x=>new { x.Currency, Amount=x.Amount.Value.ToString("G29",System.Globalization.CultureInfo.InvariantCulture), x.PriceBasis }), r.CopySourceId, r.CopySourceVersion })));
        var hashVersion = r.CreateSource is null ? "product-create/v1" : "product-create/v2";
        var hash = r.CreateSource is null ? v1Hash : SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(new { Version = "product-create/v2", Previous = Convert.ToHexString(v1Hash), r.CreateSource }));
        var savedSourceId = r.CreateSource?.InvoiceId;
        await using var tx=await TenantAuthorizationTransactions.BeginBusinessAsync(db,tenant,savedSourceId is { } sourceInvoiceId ? [sourceInvoiceId] : [],cancellationToken:ct);
        try
        {
            await Authorize(tenant,user,TenantPermissions.ProductsWrite,ct);
            SalesInvoice? sourceInvoice = null; SalesInvoiceLineInput? sourceLine = null;
            if (savedSourceId is { } invoiceId)
            {
                await Authorize(tenant,user,TenantPermissions.SalesInvoicesRead,ct);
                await Authorize(tenant,user,TenantPermissions.SalesInvoicesEditDraft,ct);
                sourceInvoice = await new xKsef.Infrastructure.Persistence.Repositories.SalesInvoiceRepository(db).GetAsync(tenant,invoiceId,false,ct) ?? throw new KeyNotFoundException();
                sourceLine = sourceInvoice.ToDraft().Lines.SingleOrDefault(l => l.Id == r.CreateSource!.LineId) ?? throw new KeyNotFoundException();
            }
            // Catalog shared lock precedes per-product locks; publication never takes product locks.
            var catalog=await new SqlReferenceCatalog(db).ReadAsync(ct) ?? throw new ReferenceCatalogException("ReferenceCatalogNotPublished");
            foreach(var id in TenantAuthorizationTransactions.OrderIds(new[]{r.ProductId}.Concat(r.CopySourceId is {} source ? new[]{source}:[]))) await ProductWriteGuard.LockAsync(db,tenant,id,ct);
            var p=await Query(tenant).Include(x=>x.Prices).SingleOrDefaultAsync(x=>x.Id==r.ProductId,ct);
            if(create && p is not null)
            {
                if(p.CreatedBy!=user || p.CreationHashVersion!=hashVersion || !p.CreationPayloadHash.SequenceEqual(hash)) throw new ProductException("OperationPayloadConflict",conflict:true);
                await Authorize(tenant,user,TenantPermissions.ProductsWrite,ct); await tx.CommitAsync(ct); return new(Dto(p),true,SalesInvoiceProductSources.CreationIdentity(p));
            }
            if (sourceInvoice is not null && (!sourceInvoice.CanEditDraft || Convert.ToBase64String(sourceInvoice.RowVersion) != r.CreateSource!.InvoiceVersion)) throw new ProductException("ProductSourceConflict",conflict:true);
            Product? copy=null;
            if(r.CopySourceId is {} copyId) { copy=await Query(tenant).AsNoTracking().Include(x=>x.Prices).SingleOrDefaultAsync(x=>x.Id==copyId,ct) ?? throw new KeyNotFoundException(); Version(copy.RowVersion,r.CopySourceVersion); }
            if(!create) { if(p is null) throw new KeyNotFoundException(); Version(p.RowVersion,r.Version); }
            var previous=p?.Data ?? copy?.Data ?? (sourceLine is null ? null : new ProductData { DefaultTaxCode = sourceLine.TaxCode, VatReference = sourceLine.VatReference, ExemptionMode = sourceLine.ExemptionBasis == data.Exemption && sourceLine.ExemptionReferenceId == data.ExemptionId ? data.ExemptionMode : sourceLine.ExemptionMode ?? "Inherit", ExemptionId = sourceLine.ExemptionReferenceId, Exemption = sourceLine.ExemptionBasis, ExemptionReference = sourceLine.ExemptionReference });
            if(data.DefaultTaxCode is {} tax)
            {
                var vat=catalog.VatRates.SingleOrDefault(x=>x.Code==tax) ?? throw new ProductException("InvalidVatCode","defaultTaxCode");
                data=data with { VatReference=previous?.DefaultTaxCode==tax ? previous.VatReference : new(catalog.Sequence,catalog.Version,vat.Id,JsonSerializer.Serialize(vat),"Catalog") };
            }
            if(data.ExemptionId is {} eid)
            {
                if(previous?.ExemptionId==eid) data=data with { Exemption=previous.Exemption, ExemptionReference=previous.ExemptionReference };
                else { var basis=catalog.Exemptions.SingleOrDefault(x=>x.Id==eid) ?? throw new ProductException("InvalidExemptionReference","exemptionId"); data=data with { Exemption=new(){Kind=basis.Kind,Text=basis.Text}, ExemptionReference=new(catalog.Sequence,catalog.Version,basis.Id,JsonSerializer.Serialize(basis),"Catalog") }; }
            }
            else if(data.Exemption is not null) data=data with { ExemptionReference=previous?.ExemptionId is null && previous?.Exemption==data.Exemption && previous?.ExemptionMode==data.ExemptionMode ? previous.ExemptionReference : new(catalog.Sequence,catalog.Version,"custom",JsonSerializer.Serialize(data.Exemption),"Explicit") };
            if(data.Code is {} code && await Query(tenant).AnyAsync(x=>x.Id!=r.ProductId && x.Code==code,ct)) throw new ProductException("CodeAlreadyExists","code",true);
            if(p is null) { p=new(){Id=r.ProductId,TenantId=tenant,CreatedBy=user,CreatedAt=clock.GetUtcNow(),CreationPayloadHash=hash,CreationHashVersion=hashVersion,CreationSource=r.CreateSource is { } createSource ? new(createSource.Kind,createSource.InvoiceId,createSource.LineId,createSource.InvoiceVersion) : null}; db.Add(p); }
            p.Data=data; p.Name=data.Name; p.Code=data.Code; p.Kind=data.Kind; p.Gtin=data.Gtin; p.UpdatedBy=user; p.UpdatedAt=clock.GetUtcNow();
            foreach(var old in p.Prices.Where(x=>!prices.Any(n=>n.Currency==x.Currency)).ToArray()) { p.Prices.Remove(old); db.Remove(old); }
            foreach(var price in prices)
            {
                var old=p.Prices.SingleOrDefault(x=>x.Currency==price.Currency); var inherited=old ?? copy?.Prices.SingleOrDefault(x=>x.Currency==price.Currency) ?? (sourceLine?.UnitPrice is { } sourceAmount && sourceInvoice!.Currency == price.Currency ? new ProductPrice { Currency=price.Currency, Amount=sourceAmount, PriceBasis=sourceLine.PriceBasis, CurrencyReference=sourceInvoice.CurrencyReference } : null);
                var currency=catalog.Currencies.SingleOrDefault(x=>x.Code==price.Currency);
                if(inherited is null && (currency is null || !currency.IsActive || currency.MinorUnits!=2 || !Fa3ReferenceVocabulary.AllowsCurrency(price.Currency) || !xKsef.Domain.SalesInvoices.Calculation.SalesInvoiceCurrencies.Supports(price.Currency))) throw new ProductException("UnsupportedCurrencySelection","prices");
                if(old is null) { old=new(){TenantId=tenant,ProductId=p.Id,Currency=price.Currency,CurrencyReference=inherited?.CurrencyReference ?? new(catalog.Sequence,catalog.Version,price.Currency,JsonSerializer.Serialize(currency),"Catalog")}; p.Prices.Add(old); }
                old.Amount=price.Amount.Value; old.PriceBasis=Enum.Parse<PriceBasis>(price.PriceBasis);
            }
            await db.SaveChangesAsync(ct); await Authorize(tenant,user,TenantPermissions.ProductsWrite,ct); await tx.CommitAsync(ct); return new(Dto(p),false,SalesInvoiceProductSources.CreationIdentity(p));
        }
        catch(DbUpdateConcurrencyException) { db.ChangeTracker.Clear(); throw new ProductException("ProductVersionConflict",conflict:true); }
        catch(DbUpdateException e) when(e.InnerException is SqlException { Number:2601 or 2627 } sql && sql.Message.Contains("IX_Products_TenantId_Code",StringComparison.Ordinal)) { db.ChangeTracker.Clear(); throw new ProductException("CodeAlreadyExists","code",true); }
        catch(DbUpdateException e) when(e.InnerException is SqlException { Number:2601 or 2627 }) { db.ChangeTracker.Clear(); throw new ProductException("ProductIdentifierConflict",conflict:true); }
        catch { db.ChangeTracker.Clear(); throw; }
    }
    public async Task<ProductDto> ActiveAsync(Guid tenant,string user,Guid id,ProductActiveRequest r,CancellationToken ct)
    {
        await using var tx=await TenantAuthorizationTransactions.BeginBusinessAsync(db,tenant,[],cancellationToken:ct);
        try { await Authorize(tenant,user,TenantPermissions.ProductsChangeActiveStatus,ct); await ProductWriteGuard.LockAsync(db,tenant,id,ct);
            var p=await Query(tenant).Include(x=>x.Prices).SingleOrDefaultAsync(x=>x.Id==id,ct) ?? throw new KeyNotFoundException(); Version(p.RowVersion,r.Version); p.IsActive=r.IsActive; p.UpdatedAt=clock.GetUtcNow(); p.UpdatedBy=user;
            await db.SaveChangesAsync(ct); await Authorize(tenant,user,TenantPermissions.ProductsChangeActiveStatus,ct); await tx.CommitAsync(ct); return Dto(p);
        } catch { db.ChangeTracker.Clear(); throw; }
    }
    private static void Version(byte[] version,string? expected) { Span<byte> decoded=stackalloc byte[8]; if(expected is null || !Convert.TryFromBase64String(expected,decoded,out var count) || count!=8) throw new ProductException("InvalidVersion","version"); if(!version.AsSpan().SequenceEqual(decoded)) throw new ProductException("ProductVersionConflict",conflict:true); }
}
