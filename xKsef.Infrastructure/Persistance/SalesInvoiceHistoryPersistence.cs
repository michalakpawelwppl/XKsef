using Microsoft.EntityFrameworkCore;
using xKsef.Domain.SalesInvoices;
using xKsef.Domain.SalesInvoices.History;

namespace xKsef.Infrastructure.Persistence;

public sealed partial class AppDbContext
{
    // Explicit backend context for future system operations; never inferred from a fabricated user identifier.
    public SalesInvoiceHistoryActor? SalesInvoiceActor { get; set; }
    public SalesInvoiceHistoryActor? SalesInvoiceInitiator { get; set; }

    private async Task PrepareSalesInvoiceHistoryAsync(CancellationToken cancellationToken)
    {
        ChangeTracker.DetectChanges();
        foreach (var entry in ChangeTracker.Entries<SalesInvoice>().ToArray())
        {
            var invoice = entry.Entity;
            if (entry.State == EntityState.Deleted && (invoice.DocumentStatus != DocumentStatus.Draft || invoice.ActiveOperationId is not null)) throw new SalesInvoiceConflictException();
            if (entry.State == EntityState.Added && !Set<SalesInvoiceIdentity>().Local.Any(x => x.TenantId == invoice.TenantId && x.InvoiceId == invoice.Id))
                Set<SalesInvoiceIdentity>().Add(new(invoice.TenantId, invoice.Id));
            foreach (var fact in invoice.PendingHistory)
            {
                if (Set<SalesInvoiceBusinessEvent>().Local.Any(x => x.Id == fact.Id)) continue;
                var actor = SalesInvoiceActor ?? await ResolveHistoryActorAsync(fact.ActorId, cancellationToken);
                actor.Validate();
                if (!actor.IsSystem && actor.UserId != fact.ActorId) throw new InvalidOperationException("Wykonawca nie odpowiada operacji dokumentu.");
                var initiator = SalesInvoiceInitiator ?? (actor.IsSystem ? null : actor);
                var before = await PersistSnapshotAsync(invoice, fact.Before, cancellationToken);
                var after = await PersistSnapshotAsync(invoice, fact.After, cancellationToken);
                var recorded = LocalSalesInvoiceOperation is { } operation && operation.Tenant == invoice.TenantId && operation.Invoice == invoice.Id && fact.OperationId is null
                    ? fact with { OperationId = operation.Operation } : fact;
                Set<SalesInvoiceBusinessEvent>().Add(new(invoice.TenantId, invoice.Id, recorded, actor, initiator, before, after));
            }
        }
    }

    private async Task<SalesInvoiceHistoryActor> ResolveHistoryActorAsync(string id, CancellationToken cancellationToken)
    {
        var name = await Users.AsNoTracking().Where(x => x.Id == id).Select(x => x.UserName).SingleOrDefaultAsync(cancellationToken);
        return new(id, name ?? id, NameIsIdentifier: name is null);
    }

    private async Task<Guid?> PersistSnapshotAsync(SalesInvoice invoice, string? json, CancellationToken cancellationToken)
    {
        if (json is null) return null;
        var local = Set<SalesInvoiceHistorySnapshot>().Local.SingleOrDefault(x => x.TenantId == invoice.TenantId && x.InvoiceId == invoice.Id && x.Json == json);
        if (local is not null) return local.Id;
        var id = await Set<SalesInvoiceHistorySnapshot>().Where(x => x.TenantId == invoice.TenantId && x.InvoiceId == invoice.Id && EF.Functions.Collate(x.Json, "Latin1_General_100_BIN2") == json).Select(x => (Guid?)x.Id).FirstOrDefaultAsync(cancellationToken);
        if (id is not null) return id;
        var snapshot = new SalesInvoiceHistorySnapshot(invoice.TenantId, invoice.Id, json);
        Set<SalesInvoiceHistorySnapshot>().Add(snapshot); return snapshot.Id;
    }

    private void AcknowledgeSalesInvoiceHistory()
    {
        foreach (var entry in ChangeTracker.Entries<SalesInvoice>())
            entry.Entity.AcknowledgeHistory(Set<SalesInvoiceBusinessEvent>().Local.Where(x => x.TenantId == entry.Entity.TenantId && x.InvoiceId == entry.Entity.Id).Select(x => x.Id).ToArray());
    }

    private void GuardBusinessHistory()
    {
        ChangeTracker.DetectChanges();
        if (ChangeTracker.Entries().Any(x => x.Entity is SalesInvoiceBusinessEvent or SalesInvoiceHistorySnapshot or SalesInvoiceIdentity && x.State is EntityState.Modified or EntityState.Deleted))
            throw new InvalidOperationException("Historia i snapshoty są niezmienne.");
        foreach (var approval in ChangeTracker.Entries<SalesInvoiceApproval>().Where(x => x.State is EntityState.Modified or EntityState.Deleted))
        {
            var unlink = approval.State == EntityState.Modified && approval.Entity.LiveTenantId is null && approval.Entity.LiveSalesInvoiceId is null
                && approval.Properties.Where(x => x.IsModified).All(x => x.Metadata.Name is nameof(SalesInvoiceApproval.LiveTenantId) or nameof(SalesInvoiceApproval.LiveSalesInvoiceId))
                && ChangeTracker.Entries<SalesInvoice>().Any(x => x.State == EntityState.Deleted && x.Entity.Id == approval.Entity.SalesInvoiceId && x.Entity.TenantId == approval.Entity.TenantId);
            if (!unlink) throw new InvalidOperationException("Historia zatwierdzeń jest niezmienna.");
        }
    }
}
