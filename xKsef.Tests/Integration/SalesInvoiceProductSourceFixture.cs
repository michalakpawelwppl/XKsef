using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.DependencyInjection;
using xKsef.Application.SalesInvoices;
using xKsef.Infrastructure.Persistence;
using xKsef.Infrastructure.Persistence.Repositories;
using xKsef.Infrastructure.Products;
using xKsef.Infrastructure.ReferenceData;

namespace xKsef.Tests.Integration;

public sealed partial class BrowserAuthenticationTests
{
    private static SalesInvoiceService InvoiceServiceForContext(IServiceProvider provider, AppDbContext db, ISalesInvoiceRepository? repository=null, params object[] additional)
    {
        var rights=C1Permissions(db);
        return ActivatorUtilities.CreateInstance<SalesInvoiceService>(provider,new object[]{repository??new SalesInvoiceRepository(db),rights,new VatSettingsService(db,rights),new SalesInvoiceProductSources(db,rights)}.Concat(additional).ToArray());
    }
    private static async Task<IDbContextTransaction> BeginInvoiceParentAsync(AppDbContext db, Guid tenant, Guid invoice)
    {
        var transaction=await TenantAuthorizationTransactions.BeginBusinessAsync(db,tenant,[invoice]);
        try{await SalesInvoiceSourceLocks.AcquireAsync(db,tenant,invoice,[]);return transaction;}
        catch{await transaction.DisposeAsync();throw;}
    }
}
