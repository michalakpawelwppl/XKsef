using Microsoft.EntityFrameworkCore;
using xKsef.Application.SalesInvoices.History;
using xKsef.Domain.SalesInvoices.History;

namespace xKsef.Infrastructure.Persistence.Repositories;

public sealed class SalesInvoiceHistoryReader(AppDbContext db) : ISalesInvoiceHistoryReader
{
    public async Task<IReadOnlyList<SalesInvoiceHistoryEntry>> ListAsync(Guid tenantId, Guid invoiceId, int skip = 0, int take = 50, CancellationToken cancellationToken = default)
    {
        Guard(tenantId, invoiceId);
        if (skip < 0 || take is < 1 or > 100) throw new ArgumentException("Nieprawidłowe stronicowanie historii.");
        // No snapshot/attachment payload is fetched for the event list.
        return await db.Set<SalesInvoiceBusinessEvent>().AsNoTracking().Where(x => x.TenantId == tenantId && x.InvoiceId == invoiceId)
            .OrderBy(x => x.OccurredAt).ThenBy(x => x.Revision).ThenBy(x => x.Id).Skip(skip).Take(take)
            .Select(x => new SalesInvoiceHistoryEntry(x.Id, x.Kind, x.Revision, x.OccurredAt, x.ActorUserId, x.ActorDisplayName, x.ActorIsSystem, x.ActorNameIsIdentifier,
                x.InitiatorUserId, x.InitiatorDisplayName, x.OperationId, x.BeforeSnapshotId, x.AfterSnapshotId)).ToArrayAsync(cancellationToken);
    }
    public async Task<SalesInvoiceHistoryImage?> ReadSnapshotAsync(Guid tenantId, Guid invoiceId, Guid snapshotId, CancellationToken cancellationToken = default)
    {
        Guard(tenantId, invoiceId);
        var json = await ReadSnapshotJsonAsync(tenantId, invoiceId, snapshotId, cancellationToken);
        if (json is null) return null;
        var snapshot = SalesInvoiceHistoryJson.Read(json);
        if (snapshot.TenantId != tenantId || snapshot.InvoiceId != invoiceId) throw new System.Text.Json.JsonException("Niezgodna tożsamość snapshotu.");
        return snapshot;
    }
    public Task<string?> ReadSnapshotJsonAsync(Guid tenantId, Guid invoiceId, Guid snapshotId, CancellationToken cancellationToken = default)
    {
        Guard(tenantId, invoiceId);
        return db.Set<SalesInvoiceHistorySnapshot>().AsNoTracking().Where(x => x.TenantId == tenantId && x.InvoiceId == invoiceId && x.Id == snapshotId).Select(x => x.Json).SingleOrDefaultAsync(cancellationToken);
    }
    private static void Guard(Guid tenantId, Guid invoiceId) { if (tenantId == Guid.Empty || invoiceId == Guid.Empty) throw new ArgumentException("Wymagany tenant i dokument."); }
}
