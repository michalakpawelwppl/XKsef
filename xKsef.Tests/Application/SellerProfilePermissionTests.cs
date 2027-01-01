using xKsef.Application.Tenants;
using xKsef.Domain.Tenants;

namespace xKsef.Tests.Application;

public sealed class SellerProfilePermissionTests
{
    [Theory]
    [InlineData("Admin", "Inherit", true)] [InlineData("Admin", "Deny", false)] [InlineData("Admin", "Allow", true)]
    [InlineData("User", "Inherit", false)] [InlineData("User", "Deny", false)] [InlineData("User", "Allow", true)]
    [InlineData("Unknown", "Allow", false)]
    public void ManageIsIndependentOfInvoiceAndProductRead(string role, string value, bool expected)
    {
        var overrides = new Dictionary<string, TenantPermissionOverrideValue>
        {
            [TenantPermissions.SellerProfileManage] = Enum.Parse<TenantPermissionOverrideValue>(value),
            [TenantPermissions.SalesInvoicesRead] = TenantPermissionOverrideValue.Deny,
            [TenantPermissions.ProductsRead] = TenantPermissionOverrideValue.Deny,
            [TenantPermissions.SalesInvoicesEditDraft] = TenantPermissionOverrideValue.Allow
        };
        Assert.Equal(expected, TenantPermissionPolicy.Allows([role], overrides, TenantPermissions.SellerProfileManage));
        Assert.False(TenantPermissionPolicy.Allows([role], overrides, TenantPermissions.SalesInvoicesEditDraft));
        Assert.False(TenantPermissionPolicy.Allows([role], overrides, TenantPermissions.ProductsWrite));
        Assert.Equal(role == "Admin", TenantPermissionPolicy.Allows([role], overrides, TenantPermissions.PermissionsManage));
        Assert.False(TenantPermissionPolicy.Allows([], overrides, TenantPermissions.SellerProfileManage));
    }
}
