namespace xKsef.Application.Tenants;

public static class TenantPermissions
{
    public const string SellerProfileManage = "SellerProfile.Manage";
    public const string ProductsRead = "Products.Read";
    public const string ProductsWrite = "Products.Write";
    public const string ProductsChangeActiveStatus = "Products.ChangeActiveStatus";
    public const string SalesInvoicesRead = "SalesInvoices.Read";
    public const string SalesInvoicesEditDraft = "SalesInvoices.EditDraft";
    public const string SalesInvoicesDeleteDraft = "SalesInvoices.DeleteDraft";
    public const string SalesInvoicesApprove = "SalesInvoices.Approve";
    public const string SalesInvoicesEditOutsideKsef = "SalesInvoices.EditOutsideKsef";
    public const string SalesInvoicesCancel = "SalesInvoices.Cancel";
    public const string SalesInvoicesMarginSettlement = "SalesInvoices.MarginSettlement";
    public const string SalesInvoicesDiagnostics = "SalesInvoices.Diagnostics";
    public const string PermissionsManage = "Tenant.PermissionsManage";
    public static readonly IReadOnlyList<string> Business = Array.AsReadOnly(new[] { SellerProfileManage, ProductsRead, ProductsWrite, ProductsChangeActiveStatus, SalesInvoicesRead, SalesInvoicesEditDraft, SalesInvoicesDeleteDraft, SalesInvoicesApprove, SalesInvoicesUnapprove,
        SalesInvoicesIssue, SalesInvoicesEditOutsideKsef, SalesInvoicesCancel, SalesInvoicesMarginSettlement, SalesInvoicesDiagnostics, InvoiceNumberSeriesManage });
    public const string SalesInvoicesIssue = "SalesInvoices.Issue";
    public const string InvoiceNumberSeriesManage = "InvoiceNumberSeries.Manage";
    public const string SalesInvoicesUnapprove = "SalesInvoices.Unapprove";
}

public interface ITenantPermissionService
{
    async Task<IReadOnlyDictionary<string, bool>> GetPermissionsAsync(string userId, Guid tenantId, CancellationToken cancellationToken = default)
    {
        var result = new Dictionary<string, bool>();
        foreach (var permission in TenantPermissions.Business) result[permission] = await HasPermissionAsync(userId, tenantId, permission, cancellationToken);
        return result;
    }
    Task<bool> HasPermissionAsync(string userId, Guid tenantId, string permission, CancellationToken cancellationToken = default);
}

public sealed class TenantPermissionDeniedException(string permission) : Exception("Brak wymaganego uprawnienia: " + permission)
{
    public string Permission { get; } = permission;
}
