using xKsef.Domain.SalesInvoices;
using xKsef.Domain.SalesInvoices.Operations;

namespace xKsef.Application.SalesInvoices.Operations;

public sealed record SalesInvoiceOperationCommand(Guid TenantId, Guid OperationId, Guid InvoiceId, string InitiatorId, SalesInvoiceOperationKind Kind, byte[]? ExpectedVersion, object Parameters);
public sealed record SalesInvoiceOperationEffect(string Code, Guid? ReservationId = null, bool Complete = true);
public sealed record SalesInvoiceOperationOutcome(Guid OperationId, SalesInvoiceOperationStatus Status, string Code, Guid? InvoiceId, int? Revision, string? Version,
    DocumentStatus? DocumentStatus, KsefStatus? KsefStatus, InvoiceIssueMode? IssueMode, string? InvoiceNumber, string? KsefNumber, Guid? ReservationId);
public sealed record SalesInvoiceOperationResult(bool Replayed, bool InProgress, SalesInvoiceOperationOutcome? Original, SalesInvoice? Current, IReadOnlyList<InvoiceValidationIssue>? ValidationIssues = null);

public interface ISalesInvoiceOperationExecutor
{
    // Local database work only. Callers must not perform HTTP or other external effects in action.
    Task<SalesInvoiceOperationResult> ExecuteAsync(SalesInvoiceOperationCommand command, Func<CancellationToken, Task> authorize,
        Func<CancellationToken, Task<SalesInvoiceOperationEffect>> action, CancellationToken cancellationToken = default);
}

public sealed class SalesInvoiceOperationConflictException(string code, Exception? innerException = null) : Exception("Konflikt operacji faktury: " + code, innerException)
{
    public string Code { get; } = code;
}
