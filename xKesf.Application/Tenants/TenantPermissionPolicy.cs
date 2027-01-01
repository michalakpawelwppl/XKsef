using xKsef.Domain.Tenants;

namespace xKsef.Application.Tenants;

public interface ITenantPermissionOverrideReader
{
    Task<IReadOnlyDictionary<string, TenantPermissionOverrideValue>> ReadAsync(string userId, Guid tenantId, CancellationToken cancellationToken);
}

public static class TenantPermissionPolicy
{
    public static bool Allows(IReadOnlyList<string> roles, IReadOnlyDictionary<string, TenantPermissionOverrideValue> overrides, string permission)
    {
        var admin = roles.Contains("Admin", StringComparer.Ordinal);
        if (permission == TenantPermissions.PermissionsManage) return admin;
        if (!TenantPermissions.Business.Contains(permission, StringComparer.Ordinal) || !roles.Any(x => x is "Admin" or "User")) return false;
        bool Effective(string name) => overrides.GetValueOrDefault(name) switch
        {
            TenantPermissionOverrideValue.Allow => true,
            TenantPermissionOverrideValue.Deny => false,
            _ => admin || name is TenantPermissions.ProductsRead or TenantPermissions.SalesInvoicesRead or TenantPermissions.SalesInvoicesEditDraft or TenantPermissions.SalesInvoicesDeleteDraft
        };
        if (permission == TenantPermissions.SellerProfileManage) return Effective(permission);
        if (permission is TenantPermissions.ProductsRead or TenantPermissions.ProductsWrite or TenantPermissions.ProductsChangeActiveStatus) return Effective(permission) && Effective(TenantPermissions.ProductsRead);
        return Effective(permission) && (permission == TenantPermissions.InvoiceNumberSeriesManage || Effective(TenantPermissions.SalesInvoicesRead));
    }
}
