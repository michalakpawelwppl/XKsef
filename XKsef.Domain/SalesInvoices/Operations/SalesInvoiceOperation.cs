namespace xKsef.Domain.SalesInvoices.Operations;

public enum SalesInvoiceOperationKind { Create = 0, Approve = 1, Unapprove = 2, OnlineIssuance = 3, CreateAndApprove = 4, UpdateAndApprove = 5 }
public enum SalesInvoiceOperationStatus { InProgress = 0, Succeeded = 1, Failed = 2 }

/// <summary>Business operation metadata and compact outcome; never a request/response archive.</summary>
public sealed class SalesInvoiceOperation
{
    public Guid TenantId { get; private set; }
    public Guid OperationId { get; private set; }
    public Guid InvoiceId { get; private set; }
    public SalesInvoiceOperationKind Kind { get; private set; }
    public string InitiatorId { get; private set; } = null!;
    public string InitiatorName { get; private set; } = null!;
    public string HashVersion { get; private set; } = null!;
    public byte[] InputHash { get; private set; } = null!;
    public SalesInvoiceOperationStatus Status { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset? CompletedAt { get; private set; }
    public string ResultCode { get; private set; } = null!;
    public Guid? ResultInvoiceId { get; private set; }
    public Guid? ReservationId { get; private set; }
    public int? ResultRevision { get; private set; }
    public byte[]? ResultVersion { get; private set; }
    public DocumentStatus? ResultDocumentStatus { get; private set; }
    public KsefStatus? ResultKsefStatus { get; private set; }
    public InvoiceIssueMode? ResultIssueMode { get; private set; }
    public string? ResultInvoiceNumber { get; private set; }
    public string? ResultKsefNumber { get; private set; }
    public byte[] RowVersion { get; private set; } = [];
    private SalesInvoiceOperation() { }

    public SalesInvoiceOperation(Guid tenantId, Guid operationId, Guid invoiceId, SalesInvoiceOperationKind kind, string initiatorId, string initiatorName, string hashVersion, byte[] inputHash, DateTimeOffset now)
    {
        if (tenantId == Guid.Empty || operationId == Guid.Empty || invoiceId == Guid.Empty || !Enum.IsDefined(kind)
            || string.IsNullOrWhiteSpace(initiatorId) || initiatorId.Length > 450 || string.IsNullOrWhiteSpace(initiatorName) || initiatorName.Length > 450
            || string.IsNullOrWhiteSpace(hashVersion) || hashVersion.Length > 40 || inputHash.Length != 32) throw new ArgumentException("Nieprawidłowe metadane operacji.");
        TenantId = tenantId; OperationId = operationId; InvoiceId = invoiceId; Kind = kind; InitiatorId = initiatorId; InitiatorName = initiatorName;
        HashVersion = hashVersion; InputHash = inputHash.ToArray(); CreatedAt = now.ToUniversalTime(); ResultCode = "InProgress";
    }

    public void Record(SalesInvoice? invoice, Guid? reservationId, bool complete, string code, DateTimeOffset now, bool failed = false)
    {
        if (Status != SalesInvoiceOperationStatus.InProgress || string.IsNullOrWhiteSpace(code) || code.Length > 80 || failed && !complete) throw new InvalidOperationException("Niedopuszczalne zakończenie operacji.");
        if (invoice is not null && (invoice.TenantId != TenantId || invoice.Id != InvoiceId)) throw new InvalidOperationException("Niezgodna tożsamość wyniku.");
        ResultInvoiceId = invoice?.Id; ResultRevision = invoice?.Revision; ResultVersion = invoice?.RowVersion.ToArray();
        ResultDocumentStatus = invoice?.DocumentStatus; ResultKsefStatus = invoice?.KsefStatus; ResultIssueMode = invoice?.InvoiceIssueMode;
        ResultInvoiceNumber = invoice?.InvoiceNumber; ResultKsefNumber = invoice?.KsefNumber; ReservationId = reservationId; ResultCode = code;
        Status = failed ? SalesInvoiceOperationStatus.Failed : complete ? SalesInvoiceOperationStatus.Succeeded : SalesInvoiceOperationStatus.InProgress;
        CompletedAt = complete ? now.ToUniversalTime() : null;
    }
}
