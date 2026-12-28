using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;
using xKsef.Application.SalesInvoices;
using xKsef.Domain.SalesInvoices;
using Microsoft.EntityFrameworkCore.Metadata;

namespace xKsef.Infrastructure.Persistence.Repositories;

public sealed class SalesInvoiceRepository(AppDbContext context) : ISalesInvoiceRepository
{
    public Task<SalesInvoice> WriteDraftAsync(Guid tenant, Guid id, byte[]? version, Func<SalesInvoice?, CancellationToken, Task<SalesInvoice>> prepare, CancellationToken ct, Func<CancellationToken, Task> authorize)
        => SalesInvoicePersistenceScope.ExecuteAsync(context, tenant, id, async () =>
        {
            var old = await GetAsync(tenant, id, true, ct);
            if (version is not null && old is null) throw new KeyNotFoundException();
            if (version is null ? old is not null : old is null || version.Length != 8 || !old.RowVersion.SequenceEqual(version) || !old.CanEditDraft) throw new SalesInvoiceConflictException();
            // Source preparation runs under the actual document/header locks, before aggregate mutation or SQL staging.
            var invoice = await prepare(old, ct);
            if (version is null) await AddAsync(invoice, ct, authorize); else await SaveAsync(invoice, version, ct, authorize);
            return invoice;
        }, ct, authorize);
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
            var aggregateQuery = query.Include(x => x.Details)
                .Include(x => x.ExchangeRates).Include(x => x.References).Include(x => x.Approvals);
            var invoice = context.Database.IsSqlServer()
                ? await aggregateQuery.AsSplitQuery().SingleOrDefaultAsync(cancellationToken)
                : await aggregateQuery.Include(x => x.Parties).Include(x => x.Lines).Include(x => x.Participants).Include(x => x.TaxSummaries).AsSplitQuery().SingleOrDefaultAsync(cancellationToken);
            if (invoice is null) return null;
            if (context.Database.IsSqlServer())
            {
                // A split collection join can scan another document's uncommitted parties
                // after our own insert. Two independent creates then form an S/X cycle.
                // This JSON-converted entity has no table-split owned values: materialize
                // it directly through the existing tenant/document index, under the same
                // document transaction and final header-version check as the other children.
                var parties = await context.Set<SalesInvoicePartySnapshot>().FromSqlInterpolated($"SELECT * FROM SalesInvoiceParties WITH(FORCESEEK(IX_SalesInvoiceParties_TenantId_SalesInvoiceId_Role(TenantId,SalesInvoiceId)),ROWLOCK) WHERE TenantId={tenantId} AND SalesInvoiceId={id}").AsNoTracking().ToListAsync(cancellationToken);
                var lines = await context.Set<SalesInvoiceLine>().TagWith("xKsef:OPT1:SalesInvoiceLines").Where(x => x.TenantId == tenantId && x.SalesInvoiceId == id).AsNoTracking().ToListAsync(cancellationToken);
                var participants = await context.Set<SalesInvoiceParticipant>().TagWith("xKsef:OPT1:SalesInvoiceParticipants").Where(x => x.TenantId == tenantId && x.SalesInvoiceId == id).AsNoTracking().ToListAsync(cancellationToken);
                // RCSI OFF diagnostics showed the old split-query join scanning another document's tax rows.
                var taxes = await context.Set<SalesInvoiceTaxSummary>().TagWith("xKsef:OPT1:SalesInvoiceTaxSummaries").Where(x => x.TenantId == tenantId && x.SalesInvoiceId == id).AsNoTracking().ToListAsync(cancellationToken);
                var metadata = context.Model.FindEntityType(typeof(SalesInvoice))!;
                foreach (var party in parties) metadata.FindNavigation(nameof(SalesInvoice.Parties))!.GetCollectionAccessor()!.Add(invoice, party, true);
                foreach (var line in lines) metadata.FindNavigation(nameof(SalesInvoice.Lines))!.GetCollectionAccessor()!.Add(invoice, line, true);
                foreach (var participant in participants) metadata.FindNavigation(nameof(SalesInvoice.Participants))!.GetCollectionAccessor()!.Add(invoice, participant, true);
                foreach (var tax in taxes) metadata.FindNavigation(nameof(SalesInvoice.TaxSummaries))!.GetCollectionAccessor()!.Add(invoice, tax, true);
            }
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
                SalesInvoiceOrdinals.Snapshot? snapshot = invoice.DocumentStatus == DocumentStatus.Draft && context.Database.IsSqlServer() ? await SalesInvoiceOrdinals.ReadAsync(context, invoice.TenantId, invoice.Id, cancellationToken) : null;
                var persistedVersion = snapshot is not null ? snapshot.Version : await context.SalesInvoices.AsNoTracking().Where(x => x.TenantId == invoice.TenantId && x.Id == invoice.Id).Select(x => x.RowVersion).SingleOrDefaultAsync(cancellationToken);
                if (expectedVersion is not { Length: 8 } || persistedVersion is null || !persistedVersion.SequenceEqual(expectedVersion)) throw new SalesInvoiceConflictException();
                using var preparation = snapshot is not null ? await SalesInvoiceOrdinals.PrepareAsync(context, invoice, snapshot, cancellationToken) : null;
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
