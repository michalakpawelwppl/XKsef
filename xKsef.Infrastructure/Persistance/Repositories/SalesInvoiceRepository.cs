using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;
using xKsef.Application.SalesInvoices;
using xKsef.Domain.SalesInvoices;

namespace xKsef.Infrastructure.Persistence.Repositories;

public sealed class SalesInvoiceRepository(AppDbContext context) : ISalesInvoiceRepository
{
    public async Task<SalesInvoice?> GetAsync(Guid tenantId, Guid id, bool tracking, CancellationToken cancellationToken)
    {
        Guard(tenantId);
        if (tracking)
        {
            var local = context.SalesInvoices.Local.SingleOrDefault(x => x.TenantId == tenantId && x.Id == id);
            if (local is not null) return local;
        }
        await using var readTransaction = context.Database.IsSqlServer() && context.Database.CurrentTransaction is null ? await context.Database.BeginTransactionAsync(cancellationToken) : null;
        if (context.Database.IsSqlServer())
        {
            // A split SELECT can hold child S locks while a writer holds its header U/X lock.
            // Share the document resource across the entire read to prevent that inversion.
            if (readTransaction is not null)
            {
                if (!await SqlTransactionLocks.AcquireSharedAsync(context, $"xKsef:invoice:{tenantId:N}:{id:N}", 10000, cancellationToken))
                    throw new xKsef.Application.SalesInvoices.Operations.SalesInvoiceOperationConflictException("InvoiceOperationInProgress");
            }
            else
                // An ambient transaction may subsequently write. Acquire X immediately, never upgrade S to X.
                await SalesInvoiceWriteLocks.AcquireAsync(context, tenantId, id, cancellationToken);
        }
        var query = context.SalesInvoices.AsNoTracking().Where(x => x.TenantId == tenantId && x.Id == id);
        for (var attempt = 0; attempt < 3; attempt++)
        {
            var invoice = await query.Include(x => x.Lines).Include(x => x.Parties).Include(x => x.TaxSummaries).Include(x => x.Details)
                .Include(x => x.ExchangeRates).Include(x => x.References).Include(x => x.Approvals).Include(x => x.Participants).AsSplitQuery().SingleOrDefaultAsync(cancellationToken);
            if (invoice is null) return null;
            // Split queries must not combine a header from one revision with children from another.
            var version = await query.Select(x => x.RowVersion).SingleOrDefaultAsync(cancellationToken);
            if (version is null) return null;
            if (!invoice.RowVersion.SequenceEqual(version)) continue;
            if (tracking) context.Attach(invoice);
            if (readTransaction is not null) await readTransaction.CommitAsync(cancellationToken);
            return invoice;
        }
        throw new SalesInvoiceConflictException();
    }

    public async Task<bool> HasForeignIdsAsync(Guid tenantId, Guid? invoiceId, IReadOnlyCollection<Guid> lines, IReadOnlyCollection<Guid> participants, CancellationToken cancellationToken)
        => (lines.Count != 0 && await context.Set<SalesInvoiceLine>().AnyAsync(x => x.TenantId == tenantId && x.SalesInvoiceId != invoiceId && lines.Contains(x.Id), cancellationToken))
            || (participants.Count != 0 && await context.Set<SalesInvoiceParticipant>().AnyAsync(x => x.TenantId == tenantId && x.SalesInvoiceId != invoiceId && participants.Contains(x.Id), cancellationToken));

    public async Task DeleteAsync(Guid tenantId, Guid id, byte[] expectedVersion, CancellationToken cancellationToken, Func<CancellationToken, Task>? authorize = null)
    {
        Guard(tenantId);
        await SalesInvoicePersistenceScope.ExecuteAsync(context, tenantId, id, async () =>
        {
            if (authorize is not null) await authorize(cancellationToken);
            var invoice = await GetAsync(tenantId, id, true, cancellationToken) ?? throw new KeyNotFoundException();
            if (expectedVersion is not { Length: 8 } || !invoice.RowVersion.SequenceEqual(expectedVersion) || !invoice.CanEditDraft || invoice.ActiveOperationId is not null
                || await context.Set<xKsef.Domain.InvoiceNumberSeries.InvoiceNumberReservation>().AnyAsync(x => x.TenantId == tenantId && x.InvoiceId == id && x.HoldsNumber, cancellationToken)) throw new SalesInvoiceConflictException();
            context.Remove(invoice);
            try { await context.SaveChangesAsync(cancellationToken); if (authorize is not null) await authorize(cancellationToken); }
            catch (DbUpdateConcurrencyException) { throw new SalesInvoiceConflictException(); }
        }, cancellationToken, authorize);
    }

    public async Task AddAsync(SalesInvoice invoice, CancellationToken cancellationToken, Func<CancellationToken, Task>? authorize = null)
    {
        Guard(invoice.TenantId);
        await SalesInvoicePersistenceScope.ExecuteAsync(context, invoice.TenantId, invoice.Id, async () =>
        {
            if (authorize is not null) await authorize(cancellationToken);
            context.SalesInvoices.Add(invoice);
            try { await context.SaveChangesAsync(cancellationToken); }
            catch (DbUpdateException exception) when (IsInputIdentifierCollision(exception)) { throw InvalidIdentifiers(); }
            if (authorize is not null) await authorize(cancellationToken);
        }, cancellationToken, authorize);
    }

    public async Task<SalesInvoice> UnapproveAsync(Guid tenantId, Guid id, byte[] expectedVersion, int expectedRevision, string actor, DateTimeOffset now, CancellationToken cancellationToken, Func<CancellationToken, Task>? authorize = null)
    {
        Guard(tenantId);
        return await SalesInvoicePersistenceScope.ExecuteAsync(context, tenantId, id, async () =>
        {
            // Same invoice lock as numbering: reservation and unapproval cannot pass each other.
            var tenant = await context.Tenants.AsNoTracking().SingleOrDefaultAsync(x => x.Id == tenantId, cancellationToken);
            if (tenant is null || !tenant.IsActive) throw new KeyNotFoundException();
            if (authorize is not null) await authorize(cancellationToken);
            var invoice = await GetAsync(tenantId, id, true, cancellationToken) ?? throw new KeyNotFoundException();
            if (expectedVersion is null || expectedVersion.Length != 8 || !invoice.RowVersion.SequenceEqual(expectedVersion)
                || await context.Set<xKsef.Domain.InvoiceNumberSeries.InvoiceNumberReservation>().AnyAsync(x => x.TenantId == tenantId && x.InvoiceId == id && x.HoldsNumber, cancellationToken))
                throw new SalesInvoiceConflictException();
            invoice.Unapprove(expectedRevision, actor, now);
            context.Entry(invoice).Property(x => x.RowVersion).OriginalValue = expectedVersion;
            try { await context.SaveChangesAsync(cancellationToken); if (authorize is not null) await authorize(cancellationToken); }
            catch (DbUpdateConcurrencyException) { throw new SalesInvoiceConflictException(); }
            return invoice;
        }, cancellationToken, authorize);
    }

    public async Task SaveAsync(SalesInvoice invoice, byte[] expectedVersion, CancellationToken cancellationToken, Func<CancellationToken, Task>? authorize = null)
    {
        Guard(invoice.TenantId);
        context.Entry(invoice).Property(x => x.RowVersion).OriginalValue = expectedVersion;
        await SalesInvoicePersistenceScope.ExecuteAsync(context, invoice.TenantId, invoice.Id, async () =>
        {
            try
            {
                if (authorize is not null) await authorize(cancellationToken);
                // Reject stale input while holding the header lock, before staging or dependent writes.
                // Otherwise a constraint on a child/history row may fail before EF checks the header version.
                var persistedVersion = await context.SalesInvoices.AsNoTracking().Where(x => x.TenantId == invoice.TenantId && x.Id == invoice.Id).Select(x => x.RowVersion).SingleOrDefaultAsync(cancellationToken);
                if (expectedVersion is not { Length: 8 } || persistedVersion is null || !persistedVersion.SequenceEqual(expectedVersion)) throw new SalesInvoiceConflictException();
                context.ChangeTracker.DetectChanges();
                // Move persisted ordinals out of the final range before swapping/inserting rows.
                // Both this staging update and the aggregate's optimistic version check roll back together.
                if (invoice.DocumentStatus == DocumentStatus.Draft)
                {
                    await context.Set<SalesInvoiceParticipant>().Where(x => x.TenantId == invoice.TenantId && x.SalesInvoiceId == invoice.Id)
                        .ExecuteUpdateAsync(setters => setters.SetProperty(x => x.Ordinal, x => x.Ordinal + 100), cancellationToken);
                    foreach (var entry in context.ChangeTracker.Entries<SalesInvoiceParticipant>().Where(x => x.Entity.TenantId == invoice.TenantId && x.Entity.SalesInvoiceId == invoice.Id && x.State != EntityState.Added))
                    {
                        var ordinal = entry.Property(x => x.Ordinal); ordinal.OriginalValue += 100;
                        if (entry.State != EntityState.Deleted) ordinal.IsModified = true;
                    }
                    await context.Set<SalesInvoiceLine>().Where(x => x.TenantId == invoice.TenantId && x.SalesInvoiceId == invoice.Id)
                        .ExecuteUpdateAsync(setters => setters.SetProperty(x => x.Ordinal, x => x.Ordinal + 10000), cancellationToken);
                    foreach (var entry in context.ChangeTracker.Entries<SalesInvoiceLine>().Where(x => x.Entity.TenantId == invoice.TenantId && x.Entity.SalesInvoiceId == invoice.Id && x.State != EntityState.Added))
                    {
                        var ordinal = entry.Property(x => x.Ordinal);
                        ordinal.OriginalValue += 10000;
                        if (entry.State != EntityState.Deleted) ordinal.IsModified = true;
                    }
                }
                await context.SaveChangesAsync(cancellationToken);
                if (authorize is not null) await authorize(cancellationToken);
            }
            catch (DbUpdateConcurrencyException) { throw new SalesInvoiceConflictException(); }
            catch (DbUpdateException exception) when (invoice.DocumentStatus == DocumentStatus.Approved
                && exception.InnerException is SqlException { Number: 2601 or 2627 } sql
                && sql.Message.Contains("IX_SalesInvoiceApprovals_TenantId_SalesInvoiceId", StringComparison.Ordinal))
            {
                // EF may insert the dependent history row before checking the header version.
                // A competing approval of the same revision is the same domain conflict in either order.
                throw new SalesInvoiceConflictException();
            }
            catch (DbUpdateException exception) when (IsInputIdentifierCollision(exception)) { throw InvalidIdentifiers(); }
        }, cancellationToken, authorize);
    }

    public Task<SalesInvoiceListPage> ListDraftsAsync(Guid tenantId, int page, int pageSize, CancellationToken cancellationToken)
        => ListAsync(tenantId, new(page, pageSize, DocumentStatus.Draft), cancellationToken);
    public async Task<SalesInvoiceListPage> ListAsync(Guid tenantId, SalesInvoiceListQuery request, CancellationToken cancellationToken)
    {
        Guard(tenantId);
        var query = context.SalesInvoices.AsNoTracking().Where(x => x.TenantId == tenantId);
        if (request.Status is { } status) query = query.Where(x => x.DocumentStatus == status);
        if (request.Currency is { } currency) query = query.Where(x => x.Currency == currency);
        var count = await query.CountAsync(cancellationToken);
        IOrderedQueryable<SalesInvoice> ordered = (request.Sort, request.Descending) switch
        {
            ("plannedIssueDate", true) => query.OrderByDescending(x => x.PlannedIssueDate), ("plannedIssueDate", false) => query.OrderBy(x => x.PlannedIssueDate),
            ("revision", true) => query.OrderByDescending(x => x.Revision), ("revision", false) => query.OrderBy(x => x.Revision),
            (_, false) => query.OrderBy(x => x.UpdatedAt), _ => query.OrderByDescending(x => x.UpdatedAt)
        };
        var items = await ordered.ThenBy(x => x.Id).Skip(checked((request.Page - 1) * request.PageSize)).Take(request.PageSize)
            .Select(x => new SalesInvoiceListItem(x.Id, x.DocumentStatus, x.PlannedIssueDate, x.Currency, x.NetAmount, x.VatAmount, x.GrossAmount, x.UpdatedAt, x.Revision)).ToListAsync(cancellationToken);
        return new(items, count, request.Page, request.PageSize);
    }
    private static bool IsInputIdentifierCollision(DbUpdateException exception) => exception.InnerException is SqlException { Number: 2601 or 2627 } sql
        && new[] { "PK_SalesInvoiceLines", "PK_SalesInvoiceParticipants", "PK_SalesInvoices" }.Any(name => sql.Message.Contains(name, StringComparison.Ordinal));
    private static SalesInvoiceValidationException InvalidIdentifiers() => new([new("identifiers", "InvalidIdentifier", "Invalid document identifiers.")]);
    private static void Guard(Guid tenantId) { if (tenantId == Guid.Empty) throw new ArgumentException("Nieprawidłowy tenant."); }
}
