using xKsef.Domain.SalesInvoices.History;

namespace xKsef.Application.SalesInvoices.History;

public sealed record SalesInvoiceHistoryEntry(Guid Id, SalesInvoiceEventKind Kind, int Revision, DateTimeOffset At, string? ActorUserId, string ActorDisplayName,
    bool ActorIsSystem, bool ActorNameIsIdentifier, string? InitiatorUserId, string? InitiatorDisplayName, Guid? OperationId, Guid? BeforeSnapshotId, Guid? AfterSnapshotId);

public interface ISalesInvoiceHistoryReader
{
    Task<IReadOnlyList<SalesInvoiceHistoryEntry>> ListAsync(Guid tenantId, Guid invoiceId, int skip = 0, int take = 50, CancellationToken cancellationToken = default);
    Task<string?> ReadSnapshotJsonAsync(Guid tenantId, Guid invoiceId, Guid snapshotId, CancellationToken cancellationToken = default);
    Task<SalesInvoiceHistoryImage?> ReadSnapshotAsync(Guid tenantId, Guid invoiceId, Guid snapshotId, CancellationToken cancellationToken = default);
}
