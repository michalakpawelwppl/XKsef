using xKsef.Domain.SalesInvoices;

namespace xKsef.Application.SalesInvoices;

public sealed record SalesInvoiceListQuery(int Page = 1, int PageSize = 50, DocumentStatus? Status = null, string? Currency = null, string Sort = "updatedAt", bool Descending = true);
public sealed record SalesInvoiceListPage(IReadOnlyList<SalesInvoiceListItem> Items, int TotalCount, int Page, int PageSize);
public sealed record SalesInvoiceListItem(Guid Id, DocumentStatus DocumentStatus, DateOnly? PlannedIssueDate, string Currency, decimal? NetAmount, decimal? VatAmount, decimal? GrossAmount, DateTimeOffset UpdatedAt, int Revision);

public interface ISalesInvoiceRepository
{
    async Task<SalesInvoice> WriteDraftAsync(Guid tenant, Guid id, byte[]? version, Func<SalesInvoice?, CancellationToken, Task<SalesInvoice>> prepare, CancellationToken ct, Func<CancellationToken, Task> authorize)
    {
        var old = version is null ? null : await GetAsync(tenant, id, true, ct) ?? throw new KeyNotFoundException();
        var invoice = await prepare(old, ct);
        if (version is null) await AddAsync(invoice, ct, authorize); else await SaveAsync(invoice, version, ct, authorize);
        return invoice;
    }
    Task<SalesInvoice?> GetAsync(Guid tenantId, Guid id, bool tracking, CancellationToken cancellationToken);
    Task<bool> HasForeignIdsAsync(Guid tenantId, Guid? invoiceId, IReadOnlyCollection<Guid> lines, IReadOnlyCollection<Guid> participants, CancellationToken cancellationToken);
    Task<SalesInvoiceListPage> ListAsync(Guid tenantId, SalesInvoiceListQuery query, CancellationToken cancellationToken);
    Task DeleteAsync(Guid tenantId, Guid id, byte[] expectedVersion, CancellationToken cancellationToken, Func<CancellationToken, Task>? authorize = null);
    Task AddAsync(SalesInvoice invoice, CancellationToken cancellationToken, Func<CancellationToken, Task>? authorize = null);
    Task SaveAsync(SalesInvoice invoice, byte[] expectedVersion, CancellationToken cancellationToken, Func<CancellationToken, Task>? authorize = null);
    Task<SalesInvoice> UnapproveAsync(Guid tenantId, Guid id, byte[] expectedVersion, int expectedRevision, string actor, DateTimeOffset now, CancellationToken cancellationToken, Func<CancellationToken, Task>? authorize = null);
    Task<SalesInvoiceListPage> ListDraftsAsync(Guid tenantId, int page, int pageSize, CancellationToken cancellationToken);
}

public interface ISalesInvoiceService
{
    Task<xKsef.Domain.SalesInvoices.Calculation.InvoiceCalculationResult> PreviewAsync(Guid tenantId, string userId, SalesInvoiceDraft draft, CancellationToken cancellationToken);
    Task<xKsef.Contracts.SalesInvoices.SalesInvoiceFormOptionsDto> FormOptionsAsync(Guid tenantId, string userId, CancellationToken cancellationToken);
    Task<xKsef.Domain.SalesInvoices.Calculation.PriceConversionResult> ConvertPriceAsync(Guid tenantId, string userId, SalesInvoiceDraft draft, Guid lineId, PriceBasis target, CancellationToken cancellationToken = default);
    Task<SalesInvoiceListPage> ListAsync(Guid tenantId, string userId, SalesInvoiceListQuery query, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid tenantId, Guid id, string userId, byte[] expectedVersion, CancellationToken cancellationToken = default);
    Task<SalesInvoice> CreateAsync(Guid tenantId, string userId, SalesInvoiceDraft draft, CancellationToken cancellationToken = default, Guid? invoiceId = null);
    Task<SalesInvoice?> GetAsync(Guid tenantId, Guid id, string userId, CancellationToken cancellationToken = default);
    Task<SalesInvoiceIssuanceValidationResult> ValidateIssuanceAsync(Guid tenantId, Guid id, string userId, CancellationToken cancellationToken = default);
    Task<SalesInvoice> ApproveAsync(Guid tenantId, Guid id, string userId, byte[] expectedVersion, int expectedRevision, CancellationToken cancellationToken = default);
    Task<SalesInvoice> UnapproveAsync(Guid tenantId, Guid id, string userId, byte[] expectedVersion, int expectedRevision, CancellationToken cancellationToken = default);
    Task<SalesInvoice> UpdateAsync(Guid tenantId, Guid id, string userId, byte[] expectedVersion, SalesInvoiceDraft draft, CancellationToken cancellationToken = default);
    Task<SalesInvoice> RecalculateAsync(Guid tenantId, Guid id, string userId, byte[] expectedVersion, CancellationToken cancellationToken = default);
    Task<SalesInvoiceListPage> ListDraftsAsync(Guid tenantId, string userId, int page, int pageSize, CancellationToken cancellationToken = default);
}
