using System.Runtime.CompilerServices;
using System.Data.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using xKsef.Domain.SalesInvoices;

namespace xKsef.Infrastructure.Persistence;

internal static class ProductSourceWriteGuard
{
    private static readonly ConditionalWeakTable<DbTransaction, Dictionary<(Guid Tenant, Guid Invoice, Guid Line), ProductSourceSnapshot?>> Prepared = new();
    internal static void Authorize(AppDbContext db, Guid tenant, Guid invoice, IEnumerable<SalesInvoiceLineInput> lines)
    {
        var tx = db.Database.CurrentTransaction?.GetDbTransaction() ?? throw new InvalidOperationException("Product sources require a protected transaction.");
        var proof = Prepared.GetOrCreateValue(tx);
        foreach (var line in lines) proof[(tenant, invoice, line.Id)] = line.ProductSourceSnapshot;
    }
    internal static void Validate(AppDbContext db)
    {
        foreach (var entry in db.ChangeTracker.Entries<SalesInvoiceLine>().Where(e => e.State is EntityState.Added or EntityState.Modified))
        {
            var line = entry.Entity;
            if ((line.SourceProductId is null) != (line.ProductSourceSnapshot is null)) throw new InvalidOperationException("Product ID and source snapshot must be paired.");
            line.ProductSourceSnapshot?.Validate(line.SourceProductId);
            var changed = entry.State == EntityState.Added ? line.ProductSourceSnapshot is not null : entry.Property(x => x.SourceProductId).IsModified || entry.Property(x => x.ProductSourceSnapshot).IsModified;
            if (!changed) continue;
            var tx = db.Database.CurrentTransaction?.GetDbTransaction();
            if (tx is null || !Prepared.TryGetValue(tx, out var proof) || !proof.TryGetValue((line.TenantId, line.SalesInvoiceId, line.Id), out var expected) || expected != line.ProductSourceSnapshot)
                throw new InvalidOperationException("Unprepared product source metadata.");
        }
    }
}
