using xKsef.Application.Tenants;
using xKsef.Domain.SalesInvoices;
using xKsef.Domain.SalesInvoices.Operations;

namespace xKsef.Application.SalesInvoices.Operations;

public interface ISalesInvoiceOperations
{
    Task<SalesInvoiceOperationResult> CreateAsync(Guid tenant, string actor, Guid invoice, Guid operation, SalesInvoiceDraft draft, CancellationToken cancellationToken = default);
    Task<SalesInvoiceOperationResult> ApproveAsync(Guid tenant, string actor, Guid invoice, Guid operation, byte[] version, int revision, CancellationToken cancellationToken = default);
    Task<SalesInvoiceOperationResult> SaveAndApproveAsync(Guid tenant, string actor, Guid invoice, Guid operation, SalesInvoiceDraft draft, byte[]? version, int revision, CancellationToken cancellationToken = default);
    Task<SalesInvoiceOperationResult> UnapproveAsync(Guid tenant, string actor, Guid invoice, Guid operation, byte[] version, int revision, CancellationToken cancellationToken = default);
}

/// <summary>Authorized application commands using the shared durable operation coordinator.</summary>
public sealed class SalesInvoiceOperations(ISalesInvoiceService invoices, ISalesInvoiceOperationExecutor executor, ITenantAccessService access, ITenantPermissionService permissions) : ISalesInvoiceOperations
{
    public Task<SalesInvoiceOperationResult> CreateAsync(Guid tenant, string actor, Guid invoice, Guid operation, SalesInvoiceDraft draft, CancellationToken cancellationToken = default)
        => executor.ExecuteAsync(new(tenant, operation, invoice, actor, SalesInvoiceOperationKind.Create, null, draft), ct => Authorize(tenant, actor, TenantPermissions.SalesInvoicesEditDraft, ct), async ct =>
        {
            if (await invoices.GetAsync(tenant, invoice, actor, ct) is not null) throw new SalesInvoiceConflictException();
            await invoices.CreateAsync(tenant, actor, draft, ct, invoice); return new("Created");
        }, cancellationToken);

    public Task<SalesInvoiceOperationResult> ApproveAsync(Guid tenant, string actor, Guid invoice, Guid operation, byte[] version, int revision, CancellationToken cancellationToken = default)
        => executor.ExecuteAsync(new(tenant, operation, invoice, actor, SalesInvoiceOperationKind.Approve, version, new SalesInvoiceRevisionInput(revision)), ct => Authorize(tenant, actor, TenantPermissions.SalesInvoicesApprove, ct), async ct =>
        {
            await invoices.ApproveAsync(tenant, invoice, actor, version, revision, ct); return new("Approved");
        }, cancellationToken);

    public Task<SalesInvoiceOperationResult> UnapproveAsync(Guid tenant, string actor, Guid invoice, Guid operation, byte[] version, int revision, CancellationToken cancellationToken = default)
        => executor.ExecuteAsync(new(tenant, operation, invoice, actor, SalesInvoiceOperationKind.Unapprove, version, new SalesInvoiceRevisionInput(revision)), ct => Authorize(tenant, actor, TenantPermissions.SalesInvoicesUnapprove, ct), async ct =>
        {
            await invoices.UnapproveAsync(tenant, invoice, actor, version, revision, ct); return new("Unapproved");
        }, cancellationToken);

    public Task<SalesInvoiceOperationResult> SaveAndApproveAsync(Guid tenant, string actor, Guid invoice, Guid operation, SalesInvoiceDraft draft, byte[]? version, int revision, CancellationToken cancellationToken = default)
        => executor.ExecuteAsync(new(tenant, operation, invoice, actor, version is null ? SalesInvoiceOperationKind.CreateAndApprove : SalesInvoiceOperationKind.UpdateAndApprove, version, new SalesInvoiceSaveApproveInput(draft, revision)), async ct =>
        {
            await Authorize(tenant, actor, TenantPermissions.SalesInvoicesEditDraft, ct);
            await Authorize(tenant, actor, TenantPermissions.SalesInvoicesApprove, ct);
        }, async ct =>
        {
            if (version is null && revision != 0) throw new SalesInvoiceValidationException([new("revision", "InvalidRevision", "New document revision must be zero.")]);
            var saved = version is null ? await invoices.CreateAsync(tenant, actor, draft, ct, invoice) : await invoices.UpdateAsync(tenant, invoice, actor, version, draft, ct);
            if (version is not null && saved.Revision != revision + 1) throw new SalesInvoiceConflictException();
            await invoices.ApproveAsync(tenant, invoice, actor, saved.RowVersion, saved.Revision, ct); return new("Approved");
        }, cancellationToken);

    private async Task Authorize(Guid tenant, string actor, string? permission, CancellationToken cancellationToken)
    {
        // Re-evaluate current membership and granular rights, including during replay.
        if (!await access.HasAccessAsync(actor, tenant, cancellationToken)) throw new TenantPermissionDeniedException("TenantAccess");
        if (!await permissions.HasPermissionAsync(actor, tenant, TenantPermissions.SalesInvoicesRead, cancellationToken)) throw new TenantPermissionDeniedException(TenantPermissions.SalesInvoicesRead);
        if (permission is not null && !await permissions.HasPermissionAsync(actor, tenant, permission, cancellationToken)) throw new TenantPermissionDeniedException(permission);
    }
}
