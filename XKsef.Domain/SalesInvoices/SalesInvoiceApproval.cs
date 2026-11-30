namespace xKsef.Domain.SalesInvoices;

/// <summary>Immutable approval history; SalesInvoice.CurrentApprovalId identifies the active approval.</summary>
public sealed class SalesInvoiceApproval
{
    private SalesInvoiceApproval() { }
    internal SalesInvoiceApproval(Guid tenantId, Guid invoiceId, string actor, DateTimeOffset now, int sourceRevision, int approvedRevision, string snapshotJson, Guid approvalId)
    {
        Id = approvalId; TenantId = tenantId; SalesInvoiceId = invoiceId; LiveTenantId = tenantId; LiveSalesInvoiceId = invoiceId; ApprovedBy = actor; ApprovedAt = now;
        SourceRevision = sourceRevision; ApprovedRevision = approvedRevision; SnapshotJson = snapshotJson;
    }
    public Guid Id { get; private set; }
    public Guid TenantId { get; private set; }
    public Guid SalesInvoiceId { get; private set; }
    public Guid? LiveTenantId { get; private set; }
    public Guid? LiveSalesInvoiceId { get; private set; }
    public string ApprovedBy { get; private set; } = "";
    public DateTimeOffset ApprovedAt { get; private set; }
    public int SourceRevision { get; private set; }
    public int ApprovedRevision { get; private set; }
    // Current JSON snapshot independent of API DTOs.
    public string SnapshotJson { get; private set; } = "";
}
