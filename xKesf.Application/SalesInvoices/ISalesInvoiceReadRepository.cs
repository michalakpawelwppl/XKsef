using xKsef.Application.SalesInvoices.Operations;

namespace xKsef.Application.SalesInvoices;

public interface ISalesInvoiceReadRepository
{
    Task<xKsef.Contracts.SalesInvoices.SalesInvoiceStatusDto?> ReadStatusAsync(Guid tenant, Guid invoice, CancellationToken cancellationToken);
    Task<bool> IdentityExistsAsync(Guid tenant, Guid invoice, CancellationToken cancellationToken);
    Task<bool> HoldsNumberAsync(Guid tenant, Guid invoice, CancellationToken cancellationToken);
    Task<SalesInvoiceOperationResult?> ReadOperationAsync(Guid tenant, Guid invoice, Guid operation, CancellationToken cancellationToken);
}
