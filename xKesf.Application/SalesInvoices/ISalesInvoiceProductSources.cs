using xKsef.Contracts.SalesInvoices;
using xKsef.Domain.SalesInvoices;

namespace xKsef.Application.SalesInvoices;

public interface ISalesInvoiceProductSources
{
    Task<SalesInvoiceDraft> PrepareAsync(Guid tenant, string actor, Guid invoice, byte[]? version, SalesInvoiceDraft draft, SalesInvoiceDraft? previous, CancellationToken ct);
    Task<ResolveProductSelectionsResponse> ResolveAsync(Guid tenant, string actor, ResolveProductSelectionsRequest request, CancellationToken ct);
}
