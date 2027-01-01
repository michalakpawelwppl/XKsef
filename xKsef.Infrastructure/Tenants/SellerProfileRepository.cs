using Microsoft.EntityFrameworkCore;
using xKsef.Application.Tenants;
using xKsef.Contracts.Tenants;
using xKsef.Domain.Tenants;
using xKsef.Infrastructure.Persistence;

namespace xKsef.Infrastructure.Tenants;

public sealed class SellerProfileRepository(AppDbContext db, ITenantPermissionService permissions, TimeProvider clock)
{
    public async Task<SellerProfileDto> ReadAsync(Guid tenant, string actor, CancellationToken ct = default)
    {
        if (db.Database.CurrentTransaction is not null)
        {
            // Only a scope explicitly prepared on the actual transaction may be reused by a source reader.
            await SellerProfileTransactions.VerifyAsync(db, tenant, actor, false, ct);
            return await ResultAsync(tenant, actor, ct);
        }
        await using var tx = await SellerProfileTransactions.BeginAsync(db, permissions, tenant, actor, false, ct);
        var result = await ResultAsync(tenant, actor, ct);
        await SellerProfileTransactions.VerifyAsync(db, tenant, actor, false, ct); await tx.CommitAsync(ct); return result;
    }
    private async Task<SellerProfileDto> ResultAsync(Guid tenant, string actor, CancellationToken ct)
    {
        var identity = SellerProfileTransactions.Identity(db, tenant);
        var row = await db.TenantSellerProfiles.AsNoTracking().SingleOrDefaultAsync(x => x.TenantId == tenant, ct);
        return new(row is null ? "Missing" : "Present", row is null ? null : SellerProfileMapping.Dto(row.Data), row is null ? null : Convert.ToBase64String(row.RowVersion), identity.Nip,
            await permissions.HasPermissionAsync(actor, tenant, TenantPermissions.SellerProfileManage, ct), SuggestedName: row is null ? identity.Name : null);
    }
    public async Task<SellerProfileDto> WriteAsync(Guid tenant, string actor, SellerProfileWriteRequest request, CancellationToken ct = default)
    {
        if (request.Data is null) throw new SellerProfileValidationException([new("data", "InvalidRequest", "Brak danych profilu.")]);
        if (request.ExpectedVersion is { } version)
        {
            byte[] bytes;
            try { bytes = Convert.FromBase64String(version); } catch (FormatException) { throw InvalidVersion(); }
            if (bytes.Length != 8 || Convert.ToBase64String(bytes) != version) throw InvalidVersion();
        }
        await using var tx = await SellerProfileTransactions.BeginAsync(db, permissions, tenant, actor, true, ct);
        try
        {
            // Context may have been used for an earlier successful read/write. Never use a stale tracked root.
            foreach (var tracked in db.ChangeTracker.Entries<TenantSellerProfile>().ToArray()) tracked.State = EntityState.Detached;
            var row = await db.TenantSellerProfiles.SingleOrDefaultAsync(x => x.TenantId == tenant, ct);
            if (row is not null && request.ExpectedVersion is null) throw new SellerProfileConflictException("SellerProfileAlreadyExists");
            if (request.ExpectedVersion != (row is null ? null : Convert.ToBase64String(row.RowVersion))) throw new SellerProfileConflictException("SellerProfileVersionConflict");
            var data = SellerProfileMapping.Merge(row?.Data ?? new(), request.Data);
            if (row is null) { row = TenantSellerProfile.Create(tenant, actor, clock.GetUtcNow(), data); db.Add(row); }
            else row.Update(data, actor, clock.GetUtcNow(), request.Data.Contacts.IsPresent);
            await db.SaveChangesAsync(ct);
            await SellerProfileTransactions.VerifyAsync(db, tenant, actor, true, ct);
            var result = await ResultAsync(tenant, actor, ct);
            await SellerProfileTransactions.VerifyAsync(db, tenant, actor, true, ct);
            await tx.CommitAsync(ct); return result;
        }
        catch (Exception original)
        {
            try { await tx.RollbackAsync(CancellationToken.None); }
            catch { await SalesInvoicePersistenceScope.AbortAsync(db, tx, db.Database.GetDbConnection()); }
            if (!db.InvoiceTransactionDiscarded)
                foreach (var tracked in db.ChangeTracker.Entries<TenantSellerProfile>().ToArray()) tracked.State = EntityState.Detached;
            if (original is DbUpdateConcurrencyException) throw new SellerProfileConflictException("SellerProfileVersionConflict");
            throw;
        }
    }
    private static SellerProfileValidationException InvalidVersion() => new([new("expectedVersion", "InvalidSellerProfileVersion", "Niepoprawna wersja profilu.")]);
}
