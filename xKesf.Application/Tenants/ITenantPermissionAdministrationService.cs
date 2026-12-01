using xKsef.Contracts.Tenants;

namespace xKsef.Application.Tenants;

public interface ITenantPermissionAdministrationService
{
    Task<IReadOnlyList<TenantPermissionDto>> GetAsync(Guid tenant, string actor, string user, CancellationToken cancellationToken = default);
    Task<TenantPermissionDto> SetAsync(Guid tenant, string actor, string user, string permission, SetTenantPermissionRequest request, CancellationToken cancellationToken = default);
}
