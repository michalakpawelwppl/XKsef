using xKsef.Contracts.SalesInvoices;
using xKsef.Domain.SalesInvoices;

namespace xKsef.Application.SalesInvoices;

public interface ISalesInvoiceProductSources
{
    Task<CompareProductSourcesResponse> CompareAsync(Guid tenant, string actor, CompareProductSourcesRequest request, CancellationToken ct);
    Task<SalesInvoiceDraft> PrepareAsync(Guid tenant, string actor, Guid invoice, byte[]? version, SalesInvoiceDraft draft, SalesInvoiceDraft? previous, CancellationToken ct);
    Task<ResolveProductSelectionsResponse> ResolveAsync(Guid tenant, string actor, ResolveProductSelectionsRequest request, CancellationToken ct);
}
