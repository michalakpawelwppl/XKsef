using xKsef.Application.Tenants;

namespace xKsef.Infrastructure.Tenants;

public sealed class TenantPermissionService(ITenantAccessService access, ITenantPermissionOverrideReader overrides) : ITenantPermissionService
{
    public async Task<IReadOnlyDictionary<string, bool>> GetPermissionsAsync(string userId, Guid tenantId, CancellationToken cancellationToken = default)
    {
        var roles = await access.GetRolesAsync(userId, tenantId, cancellationToken);
        var values = roles.Count == 0 ? new Dictionary<string, xKsef.Domain.Tenants.TenantPermissionOverrideValue>() : await overrides.ReadAsync(userId, tenantId, cancellationToken);
        return TenantPermissions.Business.ToDictionary(x => x, x => TenantPermissionPolicy.Allows(roles, values, x));
    }
    public async Task<bool> HasPermissionAsync(string userId, Guid tenantId, string permission, CancellationToken cancellationToken = default)
    {
        if (tenantId == Guid.Empty || string.IsNullOrWhiteSpace(userId)) return false;
        var roles = await access.GetRolesAsync(userId, tenantId, cancellationToken);
        if (roles.Count == 0) return false;
        return TenantPermissionPolicy.Allows(roles, await overrides.ReadAsync(userId, tenantId, cancellationToken), permission);
    }
}
