using System.Text.Json;
using System.Transactions;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using xKsef.Application.ReferenceData;
using xKsef.Domain.ReferenceData;
using xKsef.Infrastructure.Persistence;

namespace xKsef.Infrastructure.ReferenceData;

public sealed class SqlReferenceCatalog(AppDbContext db) : IReferenceCatalogReader
{
    public async Task<ReferenceCatalogPackage?> ReadAsync(CancellationToken cancellationToken = default)
    {
        if (db.Database.CurrentTransaction is not null && !TenantAuthorizationTransactions.IsProtected(db)) throw new InvalidOperationException("A protected transaction is required.");
        await using var tx = db.Database.CurrentTransaction is null ? await db.Database.BeginTransactionAsync(cancellationToken) : null;
        await ReferenceCatalogTransactions.LockAsync(db, "Shared", cancellationToken);
        var sequence = await db.Set<ReferenceCatalogHead>().AsNoTracking().Where(x => x.Id == 1).Select(x => x.PublishedSequence).SingleAsync(cancellationToken);
        if (sequence is null) { if (tx is not null) await tx.CommitAsync(cancellationToken); return null; }
        var publication = await db.Set<ReferencePublication>().AsNoTracking().SingleAsync(x => x.Sequence == sequence, cancellationToken);
        var manifest = ReferenceCatalogPackage.Read(publication.ManifestJson);
        var vats = await db.Set<ReferenceVatRow>().AsNoTracking().Where(x => x.Publication == sequence).OrderBy(x => x.Id).Select(x => x.DefinitionJson).ToArrayAsync(cancellationToken);
        var exemptions = await db.Set<ReferenceExemptionRow>().AsNoTracking().Where(x => x.Publication == sequence).OrderBy(x => x.Id).Select(x => x.DefinitionJson).ToArrayAsync(cancellationToken);
        var currencies = await db.Set<ReferenceCurrencyRow>().AsNoTracking().Where(x => x.Publication == sequence).OrderBy(x => x.Id).Select(x => x.DefinitionJson).ToArrayAsync(cancellationToken);
        var package = manifest with { VatRates = vats.Select(Read<VatReference>).ToArray(), Exemptions = exemptions.Select(Read<ExemptionReference>).ToArray(), Currencies = currencies.Select(Read<CurrencyReference>).ToArray() };
        if (package.ContentHash() != publication.Hash) throw new ReferenceCatalogException("PublicationIntegrityMismatch");
        if (tx is not null) await tx.CommitAsync(cancellationToken); return package;
    }
    private static T Read<T>(string text) => JsonSerializer.Deserialize<T>(text, ReferenceCatalogPackage.Json) ?? throw new ReferenceCatalogException("InvalidStoredReference");
}

// Local deployment capability, deliberately absent from DI and HTTP routes.
public sealed class ReferenceCatalogPublisher(AppDbContext db)
{
    public async Task<bool> PublishAsync(ReferenceCatalogPackage input, CancellationToken cancellationToken = default)
    {
        var canonical = input.CanonicalJson(); // Validate, bound and freeze caller-owned collections before any I/O.
        var package = ReferenceCatalogPackage.Read(canonical); var hash = package.ContentHash();
        ReferenceCatalogTransactions.RequireStandalone(db);
        await using var tx = await db.Database.BeginTransactionAsync(cancellationToken);
        await ReferenceCatalogTransactions.LockAsync(db, "Exclusive", cancellationToken);
        var existing = await db.Set<ReferencePublication>().AsNoTracking().SingleOrDefaultAsync(x => x.Version == package.Version, cancellationToken);
        if (existing is not null)
        {
            if (existing.Sequence != package.Sequence || existing.Hash != hash) throw new ReferenceCatalogException("PublicationIdentityConflict");
            await tx.CommitAsync(cancellationToken); return false; // Historical retry never moves the head backwards.
        }
        var current = await db.Set<ReferenceCatalogHead>().AsNoTracking().Where(x => x.Id == 1).Select(x => x.PublishedSequence).SingleAsync(cancellationToken);
        if (current >= package.Sequence || await db.Set<ReferencePublication>().AnyAsync(x => x.Sequence == package.Sequence, cancellationToken)) throw new ReferenceCatalogException("PublicationSequenceConflict");
        var manifest = JsonSerializer.Serialize(package with { VatRates = [], Exemptions = [], Currencies = [] }, ReferenceCatalogPackage.Json);
        await db.Database.ExecuteSqlInterpolatedAsync($"INSERT INTO ReferencePublications ([Sequence],[Version],[Hash],[ManifestJson]) VALUES ({package.Sequence},{package.Version},{hash},{manifest})", cancellationToken);
        foreach (var row in package.VatRates)
        {
            var json = JsonSerializer.Serialize(row, ReferenceCatalogPackage.Json);
            await db.Database.ExecuteSqlInterpolatedAsync($"INSERT INTO ReferenceVatRates ([Publication],[Id],[DefinitionJson]) VALUES ({package.Sequence},{row.Id},{json})", cancellationToken);
        }
        foreach (var row in package.Exemptions)
        {
            var json = JsonSerializer.Serialize(row, ReferenceCatalogPackage.Json);
            await db.Database.ExecuteSqlInterpolatedAsync($"INSERT INTO ReferenceExemptionBases ([Publication],[Id],[DefinitionJson]) VALUES ({package.Sequence},{row.Id},{json})", cancellationToken);
        }
        foreach (var row in package.Currencies)
        {
            var json = JsonSerializer.Serialize(row, ReferenceCatalogPackage.Json);
            await db.Database.ExecuteSqlInterpolatedAsync($"INSERT INTO ReferenceCurrencies ([Publication],[Id],[DefinitionJson]) VALUES ({package.Sequence},{row.Code},{json})", cancellationToken);
        }
        await db.Database.ExecuteSqlInterpolatedAsync($"UPDATE ReferenceCatalogHead SET PublishedSequence={package.Sequence} WHERE Id=1", cancellationToken);
        await tx.CommitAsync(cancellationToken); return true;
    }
}

internal static class ReferenceCatalogTransactions
{
    internal const string Resource = "xKsef:reference-catalog:publication";
    internal static void RequireStandalone(AppDbContext db)
    {
        if (!db.Database.IsSqlServer() || db.Database.CurrentTransaction is not null || Transaction.Current is not null || db.ChangeTracker.HasChanges())
            throw new InvalidOperationException("Reference catalog operations require an independent, clean SQL context.");
    }
    internal static async Task LockAsync(AppDbContext db, string mode, CancellationToken ct)
    {
        await using var command = db.Database.GetDbConnection().CreateCommand(); command.Transaction = db.Database.CurrentTransaction!.GetDbTransaction();
        command.CommandText = "DECLARE @r int; EXEC @r=sys.sp_getapplock @Resource=@resource,@LockMode=@mode,@LockOwner='Transaction',@LockTimeout=15000; SELECT @r;";
        command.Parameters.Add(new SqlParameter("@resource", Resource)); command.Parameters.Add(new SqlParameter("@mode", mode));
        var result = Convert.ToInt32(await command.ExecuteScalarAsync(ct));
        if (result < 0) { ct.ThrowIfCancellationRequested(); throw new ReferenceCatalogException("PublicationLockUnavailable"); }
    }
}
