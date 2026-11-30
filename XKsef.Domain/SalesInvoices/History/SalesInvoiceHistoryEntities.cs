namespace xKsef.Domain.SalesInvoices.History;

/// <summary>Tenant-scoped document identity survives deletion of the editable Draft.</summary>
public sealed class SalesInvoiceIdentity
{
    private SalesInvoiceIdentity() { }
    public SalesInvoiceIdentity(Guid tenantId, Guid invoiceId)
    {
        if (tenantId == Guid.Empty || invoiceId == Guid.Empty) throw new ArgumentException("Nieprawidłowa tożsamość dokumentu.");
        TenantId = tenantId; InvoiceId = invoiceId;
    }
    public Guid TenantId { get; private set; }
    public Guid InvoiceId { get; private set; }
}

public sealed record SalesInvoiceHistoryActor(string? UserId, string DisplayName, bool IsSystem = false, bool NameIsIdentifier = false)
{
    public void Validate()
    {
        if (string.IsNullOrWhiteSpace(DisplayName) || DisplayName.Length > 450 || IsSystem && UserId is not null || !IsSystem && string.IsNullOrWhiteSpace(UserId) || UserId?.Length > 450) throw new ArgumentException("Nieprawidłowy wykonawca historii.");
    }
}

public sealed class SalesInvoiceHistorySnapshot
{
    private SalesInvoiceHistorySnapshot() { }
    public SalesInvoiceHistorySnapshot(Guid tenantId, Guid invoiceId, string json)
    {
        var image = SalesInvoiceHistoryJson.Read(json);
        if (image.TenantId != tenantId || image.InvoiceId != invoiceId) throw new ArgumentException("Snapshot innego dokumentu lub tenanta.");
        Id = Guid.NewGuid(); TenantId = tenantId; InvoiceId = invoiceId; FormatVersion = image.Version; Json = json;
    }
    public Guid Id { get; private set; }
    public Guid TenantId { get; private set; }
    public Guid InvoiceId { get; private set; }
    public int FormatVersion { get; private set; }
    public string Json { get; private set; } = "";
}

public sealed class SalesInvoiceBusinessEvent
{
    private SalesInvoiceBusinessEvent() { }
    public SalesInvoiceBusinessEvent(Guid tenantId, Guid invoiceId, PendingSalesInvoiceEvent fact, SalesInvoiceHistoryActor actor, SalesInvoiceHistoryActor? initiator, Guid? beforeId, Guid? afterId)
    {
        actor.Validate(); initiator?.Validate();
        if (tenantId == Guid.Empty || invoiceId == Guid.Empty || fact.Id == Guid.Empty || fact.At == default || !Enum.IsDefined(fact.Kind)) throw new ArgumentException("Nieprawidłowe zdarzenie.");
        Id = fact.Id; TenantId = tenantId; InvoiceId = invoiceId; Kind = fact.Kind; Revision = fact.Revision; OccurredAt = fact.At.ToUniversalTime();
        ActorUserId = actor.UserId; ActorDisplayName = actor.DisplayName; ActorIsSystem = actor.IsSystem; ActorNameIsIdentifier = actor.NameIsIdentifier;
        InitiatorUserId = initiator?.UserId; InitiatorDisplayName = initiator?.DisplayName; InitiatorIsSystem = initiator?.IsSystem;
        OperationId = fact.OperationId; BeforeSnapshotId = beforeId; AfterSnapshotId = afterId;
    }
    public Guid Id { get; private set; }
    public Guid TenantId { get; private set; }
    public Guid InvoiceId { get; private set; }
    public SalesInvoiceEventKind Kind { get; private set; }
    public int Revision { get; private set; }
    public DateTimeOffset OccurredAt { get; private set; }
    public string? ActorUserId { get; private set; }
    public string ActorDisplayName { get; private set; } = "";
    public bool ActorIsSystem { get; private set; }
    public bool ActorNameIsIdentifier { get; private set; }
    public string? InitiatorUserId { get; private set; }
    public string? InitiatorDisplayName { get; private set; }
    public bool? InitiatorIsSystem { get; private set; }
    public Guid? OperationId { get; private set; }
    public Guid? BeforeSnapshotId { get; private set; }
    public Guid? AfterSnapshotId { get; private set; }
}
