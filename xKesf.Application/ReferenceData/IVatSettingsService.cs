using xKsef.Contracts.ReferenceData;
using xKsef.Domain.SalesInvoices;

namespace xKsef.Application.ReferenceData;

public interface IVatSettingsService
{
    Task<VatSettingsDto> ReadAsync(Guid tenant, string user, CancellationToken ct);
    Task<VatSettingsDto> WriteAsync(Guid tenant, string user, bool company, VatSettingsWriteRequest request, CancellationToken ct);
    Task<SalesInvoiceDraft> ResolveAsync(Guid tenant, string user, SalesInvoiceDraft draft, SalesInvoiceDraft? previous, CancellationToken ct);
    Task VerifyWriteAsync(Guid tenant, string user, SalesInvoiceDraft draft, SalesInvoiceDraft? previous, CancellationToken ct);
}
