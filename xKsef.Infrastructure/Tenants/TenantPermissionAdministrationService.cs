using Microsoft.EntityFrameworkCore;
using xKsef.Application.Tenants;
using xKsef.Contracts.Tenants;
using xKsef.Domain.SalesInvoices;
using xKsef.Domain.Tenants;
using xKsef.Infrastructure.Persistence;

namespace xKsef.Infrastructure.Tenants;

public sealed class TenantPermissionAdministrationService(AppDbContext db, ITenantPermissionService permissions, ITenantAccessService access, TimeProvider clock) : ITenantPermissionAdministrationService
{
    private async Task Authorize(Guid tenant, string actor, CancellationToken ct)
    {
        if (!await permissions.HasPermissionAsync(actor, tenant, TenantPermissions.PermissionsManage, ct)) throw new TenantPermissionDeniedException(TenantPermissions.PermissionsManage);
    }
    public async Task<IReadOnlyList<TenantPermissionDto>> GetAsync(Guid tenant, string actor, string user, CancellationToken cancellationToken = default)
        => await TenantAuthorizationTransactions.ReadFactsAsync(db, tenant, () => ReadAsync(tenant, actor, user, cancellationToken), cancellationToken);

    private async Task<IReadOnlyList<TenantPermissionDto>> ReadAsync(Guid tenant, string actor, string user, CancellationToken cancellationToken)
    {
        await Authorize(tenant, actor, cancellationToken);
        var roles = await access.GetRolesAsync(user, tenant, cancellationToken); if (roles.Count == 0) throw new KeyNotFoundException();
        var rows = await db.Set<TenantPermissionOverride>().AsNoTracking().Where(x => x.TenantId == tenant && x.UserId == user).ToArrayAsync(cancellationToken);
        var values = rows.ToDictionary(x => x.Permission, x => x.Value);
        return TenantPermissions.Business.Select(permission => new TenantPermissionDto(permission, rows.SingleOrDefault(x => x.Permission == permission)?.Value.ToString() ?? "Inherit",
            TenantPermissionPolicy.Allows(roles, values, permission), rows.SingleOrDefault(x => x.Permission == permission) is { } row ? Convert.ToBase64String(row.RowVersion) : null)).ToArray();
    }
    public async Task<TenantPermissionDto> SetAsync(Guid tenant, string actor, string user, string permission, SetTenantPermissionRequest request, CancellationToken cancellationToken = default)
    {
        await Authorize(tenant, actor, cancellationToken);
        if (!TenantPermissions.Business.Contains(permission, StringComparer.Ordinal) || !Enum.TryParse<TenantPermissionOverrideValue>(request.Value, out var value) || Enum.GetName(value) != request.Value)
            throw new SalesInvoiceValidationException([new("permission", "InvalidPermission", "Niepoprawne uprawnienie lub nadpisanie.")]);
        await using var transaction = await TenantAuthorizationTransactions.BeginAuthorizationChangeAsync(db, tenant, cancellationToken);
        await db.Tenants.FromSqlInterpolated($"SELECT * FROM Tenants WITH(UPDLOCK,HOLDLOCK) WHERE Id={tenant}").AsNoTracking().SingleOrDefaultAsync(cancellationToken);
        await Authorize(tenant, actor, cancellationToken);
        if (!await db.UserTenants.AnyAsync(x => x.TenantId == tenant && x.UserId == user, cancellationToken)) throw new KeyNotFoundException();
        var row = await db.Set<TenantPermissionOverride>().SingleOrDefaultAsync(x => x.TenantId == tenant && x.UserId == user && x.Permission == permission, cancellationToken);
        if (row is null)
        {
            if (request.Version is not null) throw new SalesInvoiceConflictException();
            row = new() { TenantId = tenant, UserId = user, Permission = permission }; db.Add(row);
        }
        else if (request.Version != Convert.ToBase64String(row.RowVersion)) throw new SalesInvoiceConflictException();
        row.Value = value; row.UpdatedBy = actor; row.UpdatedAt = clock.GetUtcNow(); await db.SaveChangesAsync(cancellationToken);
        var result = (await GetAsync(tenant, actor, user, cancellationToken)).Single(x => x.Permission == permission);
        await transaction.CommitAsync(cancellationToken);
        return result;
    }
}
