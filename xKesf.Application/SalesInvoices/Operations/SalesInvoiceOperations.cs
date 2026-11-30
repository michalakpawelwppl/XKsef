using xKsef.Application.Tenants;
using xKsef.Domain.SalesInvoices;
using xKsef.Domain.SalesInvoices.Operations;

namespace xKsef.Application.SalesInvoices.Operations;

public interface ISalesInvoiceOperations
{
    Task<SalesInvoiceOperationResult> CreateAsync(Guid tenant, string actor, Guid invoice, Guid operation, SalesInvoiceDraft draft, CancellationToken cancellationToken = default);
    Task<SalesInvoiceOperationResult> ApproveAsync(Guid tenant, string actor, Guid invoice, Guid operation, byte[] version, int revision, CancellationToken cancellationToken = default);
    Task<SalesInvoiceOperationResult> UnapproveAsync(Guid tenant, string actor, Guid invoice, Guid operation, byte[] version, int revision, CancellationToken cancellationToken = default);
}

/// <summary>Idempotent application commands. Full HTTP contracts and granular permission overrides belong to 3E.</summary>
public sealed class SalesInvoiceOperations(ISalesInvoiceService invoices, ISalesInvoiceOperationExecutor executor, ITenantAccessService access, ITenantPermissionService permissions) : ISalesInvoiceOperations
{
    public Task<SalesInvoiceOperationResult> CreateAsync(Guid tenant, string actor, Guid invoice, Guid operation, SalesInvoiceDraft draft, CancellationToken cancellationToken = default)
        => executor.ExecuteAsync(new(tenant, operation, invoice, actor, SalesInvoiceOperationKind.Create, null, draft), ct => Authorize(tenant, actor, null, ct), async ct =>
        {
            if (await invoices.GetAsync(tenant, invoice, ct) is not null) throw new SalesInvoiceConflictException();
            await invoices.CreateAsync(tenant, actor, draft, ct, invoice); return new("Created");
        }, cancellationToken);

    public Task<SalesInvoiceOperationResult> ApproveAsync(Guid tenant, string actor, Guid invoice, Guid operation, byte[] version, int revision, CancellationToken cancellationToken = default)
        => executor.ExecuteAsync(new(tenant, operation, invoice, actor, SalesInvoiceOperationKind.Approve, version, new SalesInvoiceRevisionInput(revision)), ct => Authorize(tenant, actor, TenantPermissions.SalesInvoicesIssue, ct), async ct =>
        {
            await invoices.ApproveAsync(tenant, invoice, actor, version, revision, ct); return new("Approved");
        }, cancellationToken);

    public Task<SalesInvoiceOperationResult> UnapproveAsync(Guid tenant, string actor, Guid invoice, Guid operation, byte[] version, int revision, CancellationToken cancellationToken = default)
        => executor.ExecuteAsync(new(tenant, operation, invoice, actor, SalesInvoiceOperationKind.Unapprove, version, new SalesInvoiceRevisionInput(revision)), ct => Authorize(tenant, actor, TenantPermissions.SalesInvoicesUnapprove, ct), async ct =>
        {
            await invoices.UnapproveAsync(tenant, invoice, actor, version, revision, ct); return new("Unapproved");
        }, cancellationToken);

    private async Task Authorize(Guid tenant, string actor, string? permission, CancellationToken cancellationToken)
    {
        // The existing membership model grants invoice read/create to members. Granular rights arrive in 3E.
        if (!await access.HasAccessAsync(actor, tenant, cancellationToken)) throw new TenantPermissionDeniedException("TenantAccess");
        if (permission is not null && !await permissions.HasPermissionAsync(actor, tenant, permission, cancellationToken)) throw new TenantPermissionDeniedException(permission);
    }
}
