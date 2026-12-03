using xKsef.Application.Tenants;
using xKsef.Infrastructure.Persistence;

namespace xKsef.Infrastructure.Tenants;

public sealed class TenantPermissionService(ITenantAccessService access, ITenantPermissionOverrideReader overrides, AppDbContext? db = null) : ITenantPermissionService
{
    private readonly AppDbContext? factsContext = ResolveContext(access, overrides, db);
    private static AppDbContext? ResolveContext(ITenantAccessService access, ITenantPermissionOverrideReader overrides, AppDbContext? explicitContext)
    {
        var membershipContext = (access as TenantAccessService)?.DatabaseContext;
        var overrideContext = (overrides as TenantPermissionOverrideReader)?.DatabaseContext;
        var context = explicitContext ?? membershipContext ?? overrideContext;
        if (membershipContext is not null && !ReferenceEquals(membershipContext, context) || overrideContext is not null && !ReferenceEquals(overrideContext, context))
            throw new InvalidOperationException("Authorization facts and their protection must use the same database context and transaction.");
        return context;
    }
    public async Task<IReadOnlyDictionary<string, bool>> GetPermissionsAsync(string userId, Guid tenantId, CancellationToken cancellationToken = default)
    {
        async Task<IReadOnlyDictionary<string, bool>> Read()
        {
            var roles = await access.GetRolesAsync(userId, tenantId, cancellationToken);
            var values = roles.Count == 0 ? new Dictionary<string, xKsef.Domain.Tenants.TenantPermissionOverrideValue>() : await overrides.ReadAsync(userId, tenantId, cancellationToken);
            return TenantPermissions.Business.ToDictionary(x => x, x => TenantPermissionPolicy.Allows(roles, values, x));
        }
        if (tenantId == Guid.Empty || string.IsNullOrWhiteSpace(userId)) return TenantPermissions.Business.ToDictionary(x => x, _ => false);
        return factsContext is null ? await Read() : await TenantAuthorizationTransactions.ReadFactsAsync(factsContext, tenantId, Read, cancellationToken);
    }
    public async Task<bool> HasPermissionAsync(string userId, Guid tenantId, string permission, CancellationToken cancellationToken = default)
    {
        if (tenantId == Guid.Empty || string.IsNullOrWhiteSpace(userId)) return false;
        async Task<bool> Read()
        {
            var roles = await access.GetRolesAsync(userId, tenantId, cancellationToken);
            if (roles.Count == 0) return false;
            return TenantPermissionPolicy.Allows(roles, await overrides.ReadAsync(userId, tenantId, cancellationToken), permission);
        }
        return factsContext is null ? await Read() : await TenantAuthorizationTransactions.ReadFactsAsync(factsContext, tenantId, Read, cancellationToken);
    }
}
