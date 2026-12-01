using Microsoft.EntityFrameworkCore;
using xKsef.Application.SalesInvoices;
using xKsef.Application.SalesInvoices.Operations;
using xKsef.Domain.InvoiceNumberSeries;
using xKsef.Domain.SalesInvoices.History;
using xKsef.Domain.SalesInvoices.Operations;

namespace xKsef.Infrastructure.Persistence.Repositories;

public sealed class SalesInvoiceReadRepository(AppDbContext db) : ISalesInvoiceReadRepository
{
    public async Task<xKsef.Contracts.SalesInvoices.SalesInvoiceStatusDto?> ReadStatusAsync(Guid tenant, Guid invoice, CancellationToken cancellationToken)
    {
        var row = await db.SalesInvoices.AsNoTracking().Where(x => x.TenantId == tenant && x.Id == invoice).Select(x => new
        { x.Id, x.DocumentStatus, x.KsefStatus, x.InvoiceIssueMode, x.InvoiceNumber, x.KsefNumber, x.RowVersion, x.ActiveOperationId, x.ActionReasons }).SingleOrDefaultAsync(cancellationToken);
        return row is null ? null : new(row.Id, row.DocumentStatus.ToString(), row.KsefStatus?.ToString(), row.InvoiceIssueMode?.ToString(), row.InvoiceNumber, row.KsefNumber,
            Convert.ToBase64String(row.RowVersion), row.ActiveOperationId, row.ActionReasons.Where(x => x.ResolvedAt is null)
                .Select(x => new xKsef.Contracts.SalesInvoices.SalesInvoiceActionReasonDto(x.Code, x.Parameters, x.DetectedAt, x.ResolvedAt, x.ResumePolicy.ToString())).ToArray());
    }
    public Task<bool> IdentityExistsAsync(Guid tenant, Guid invoice, CancellationToken cancellationToken)
        => db.Set<SalesInvoiceIdentity>().AnyAsync(x => x.TenantId == tenant && x.InvoiceId == invoice, cancellationToken);
    public Task<bool> HoldsNumberAsync(Guid tenant, Guid invoice, CancellationToken cancellationToken)
        => db.Set<InvoiceNumberReservation>().AnyAsync(x => x.TenantId == tenant && x.InvoiceId == invoice && x.HoldsNumber, cancellationToken);
    public async Task<SalesInvoiceOperationResult?> ReadOperationAsync(Guid tenant, Guid invoice, Guid operation, CancellationToken cancellationToken)
    {
        var row = await db.Set<SalesInvoiceOperation>().AsNoTracking().SingleOrDefaultAsync(x => x.TenantId == tenant && x.InvoiceId == invoice && x.OperationId == operation, cancellationToken);
        if (row is null) return null;
        var outcome = new SalesInvoiceOperationOutcome(row.OperationId, row.Status, row.ResultCode, row.ResultInvoiceId, row.ResultRevision,
            row.ResultVersion is null ? null : Convert.ToBase64String(row.ResultVersion), row.ResultDocumentStatus, row.ResultKsefStatus, row.ResultIssueMode,
            row.ResultInvoiceNumber, row.ResultKsefNumber, row.ReservationId);
        return new(false, row.Status == SalesInvoiceOperationStatus.InProgress, outcome, null);
    }
}
