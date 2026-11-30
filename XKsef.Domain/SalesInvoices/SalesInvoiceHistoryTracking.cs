using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using xKsef.Domain.SalesInvoices.History;

namespace xKsef.Domain.SalesInvoices;

public sealed partial class SalesInvoice
{
    private readonly List<PendingSalesInvoiceEvent> _pendingHistory = [];
    [NotMapped, JsonIgnore]
    public IReadOnlyList<PendingSalesInvoiceEvent> PendingHistory => _pendingHistory.AsReadOnly();
    public void AcknowledgeHistory(IReadOnlyCollection<Guid> persistedIds) => _pendingHistory.RemoveAll(x => persistedIds.Contains(x.Id));
    private void RecordHistory(SalesInvoiceEventKind kind, string actor, DateTimeOffset now, bool snapshot = false, string? before = null, Guid? operationId = null)
        => _pendingHistory.Add(new(Guid.NewGuid(), kind, Revision, now.ToUniversalTime(), actor, operationId, before, snapshot ? SalesInvoiceHistoryJson.Capture(this) : null));
}
