using System.Data.Common;
using System.Runtime.CompilerServices;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using xKsef.Application.Tenants;
using xKsef.Domain.Tenants;

namespace xKsef.Infrastructure.Persistence;

/// <summary>One protected profile read/write. Never adopts a foreign parent or updates invoices.</summary>
public static class SellerProfileTransactions
{
    private sealed record Scope(Guid Tenant, string Actor, bool Write, ITenantPermissionService Permissions, SellerProfileIdentity Identity);
    private static readonly ConditionalWeakTable<DbTransaction, Scope> Scopes = new();
    public static string Resource(Guid tenant) => tenant == Guid.Empty ? throw new ArgumentException("Tenant required.") : $"xKsef:seller-profile:{tenant:N}";
    public sealed record SellerProfileIdentity(Guid TaxEntityId, string Nip, string Name);
    public static async Task AuthorizeAsync(ITenantPermissionService permissions, Guid tenant, string actor, bool write, CancellationToken ct)
    {
        if (await permissions.HasPermissionAsync(actor, tenant, TenantPermissions.SellerProfileManage, ct)) return;
        if (!write && await permissions.HasPermissionAsync(actor, tenant, TenantPermissions.SalesInvoicesRead, ct)) return;
        throw new TenantPermissionDeniedException(TenantPermissions.SellerProfileManage);
    }
    public static async Task<IDbContextTransaction> BeginAsync(AppDbContext db, ITenantPermissionService permissions, Guid tenant, string actor, bool write, CancellationToken ct = default)
    {
        if (db.ChangeTracker.HasChanges()) throw new InvalidOperationException("Seller profile operations require a clean context.");
        var tx = await TenantAuthorizationTransactions.BeginOwnedBusinessAsync(db, tenant, ct);
        try
        {
            await AuthorizeAsync(permissions, tenant, actor, write, ct);
            var identity = await db.Database.SqlQuery<SellerProfileIdentity>($"SELECT e.Id AS TaxEntityId,e.Nip,e.Name FROM Tenants t WITH(HOLDLOCK) JOIN TaxEntities e WITH(HOLDLOCK) ON e.Id=t.TaxEntityId WHERE t.Id={tenant} AND t.IsActive=1").SingleOrDefaultAsync(ct)
                ?? throw new TenantPermissionDeniedException(TenantPermissions.SellerProfileManage);
            if (!(write ? await SqlTransactionLocks.AcquireAsync(db, Resource(tenant), 10000, ct) : await SqlTransactionLocks.AcquireSharedAsync(db, Resource(tenant), 10000, ct)))
                throw new SellerProfileConflictException("SellerProfileLockUnavailable");
            Scopes.Add(tx.GetDbTransaction(), new(tenant, actor, write, permissions, identity));
            await AuthorizeAsync(permissions, tenant, actor, write, ct);
            return tx;
        }
        catch { await tx.DisposeAsync(); throw; }
    }
    private static Scope Get(AppDbContext db, Guid tenant)
    {
        var tx = db.Database.CurrentTransaction?.GetDbTransaction() ?? throw new InvalidOperationException("Protected seller profile transaction required.");
        if (!ReferenceEquals(tx.Connection, db.Database.GetDbConnection()) || !Scopes.TryGetValue(tx, out var scope) || scope.Tenant != tenant)
            throw new InvalidOperationException("Seller profile scope is not declared for the actual transaction, connection and tenant.");
        return scope;
    }
    public static SellerProfileIdentity Identity(AppDbContext db, Guid tenant) => Get(db, tenant).Identity;
    public static async Task VerifyAsync(AppDbContext db, Guid tenant, string actor, bool write, CancellationToken ct = default)
    {
        var scope = Get(db, tenant);
        if (scope.Actor != actor || write && !scope.Write) throw new InvalidOperationException("Seller profile scope cannot change actor or convert to a write.");
        await TenantAuthorizationTransactions.EnsureAsync(db, tenant, false, ct);
        await TenantAuthorizationTransactions.VerifyAsync(db, Resource(tenant), scope.Write ? "Exclusive" : "Shared", ct);
        await AuthorizeAsync(scope.Permissions, tenant, actor, write, ct);
    }
    public static async Task GuardWriteAsync(AppDbContext db, CancellationToken ct)
    {
        // Avoid full detection on unrelated invoice/catalog operations.
        var automatic = db.ChangeTracker.AutoDetectChangesEnabled;
        bool exists;
        try { db.ChangeTracker.AutoDetectChangesEnabled = false; exists = db.ChangeTracker.Entries<TenantSellerProfile>().Any(); }
        finally { db.ChangeTracker.AutoDetectChangesEnabled = automatic; }
        if (!exists) return;
        db.ChangeTracker.DetectChanges();
        var profiles = db.ChangeTracker.Entries<TenantSellerProfile>().Where(e => e.State is EntityState.Added or EntityState.Modified or EntityState.Deleted).ToArray();
        if (profiles.Length == 0) return;
        if (profiles.Length != 1 || db.ChangeTracker.Entries().Any(e => e.Entity is not TenantSellerProfile && e.State is EntityState.Added or EntityState.Modified or EntityState.Deleted))
            throw new InvalidOperationException("Seller profile writes cannot mix with other units of work.");
        var entry = profiles[0]; var row = entry.Entity;
        if (entry.State == EntityState.Deleted) throw new NotSupportedException("Seller profiles cannot be deleted.");
        var scope = Get(db, row.TenantId);
        await VerifyAsync(db, row.TenantId, scope.Actor, true, ct);
        if (entry.State == EntityState.Modified && new[] { nameof(row.TenantId), nameof(row.CreatedAt), nameof(row.CreatedBy) }.Any(x => entry.Property(x).IsModified))
            throw new InvalidOperationException("Seller profile identity and creation audit are immutable.");
        if (row.UpdatedBy != scope.Actor || entry.State == EntityState.Added && row.CreatedBy != scope.Actor || row.CreatedBy.Length is 0 or > 450 || row.UpdatedAt < row.CreatedAt)
            throw new InvalidOperationException("Invalid seller profile audit.");
        var previous = entry.Property(x => x.Data).OriginalValue;
        row.Data.Validate(entry.State == EntityState.Added || !previous.Contacts.SequenceEqual(row.Data.Contacts));
    }
}
