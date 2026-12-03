using Microsoft.EntityFrameworkCore;
using xKsef.Application.Tenants;
using xKsef.Domain.Tenants;
using xKsef.Infrastructure.Persistence;

namespace xKsef.Infrastructure.Tenants;

public sealed class TenantPermissionOverrideReader(AppDbContext db) : ITenantPermissionOverrideReader
{
    internal AppDbContext DatabaseContext => db;
    public async Task<IReadOnlyDictionary<string, TenantPermissionOverrideValue>> ReadAsync(string userId, Guid tenantId, CancellationToken cancellationToken)
        => await db.Set<TenantPermissionOverride>().AsNoTracking().Where(x => x.TenantId == tenantId && x.UserId == userId).ToDictionaryAsync(x => x.Permission, x => x.Value, cancellationToken);
}
