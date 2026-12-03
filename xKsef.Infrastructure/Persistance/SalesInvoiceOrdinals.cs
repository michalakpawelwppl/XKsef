using System.Data.Common;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Storage;
using xKsef.Application.SalesInvoices;
using xKsef.Domain.SalesInvoices;

namespace xKsef.Infrastructure.Persistence;

internal static class SalesInvoiceOrdinalCollision
{
    public static bool RequiresStaging(IReadOnlyDictionary<Guid, int> original, IReadOnlyDictionary<Guid, int> target)
    {
        var owners = original.ToDictionary(x => x.Value, x => x.Key);
        return target.Any(x => owners.TryGetValue(x.Value, out var owner) && owner != x.Key);
    }
}

internal sealed class SalesInvoiceOrdinals : IDisposable
{
    private readonly AppDbContext db;
    private readonly DbTransaction transaction;
    private readonly Guid tenant;
    private readonly Guid invoice;
    private readonly Dictionary<Type, Dictionary<Guid, int>> targets = [];
    private SalesInvoiceOrdinals(AppDbContext db, Guid tenant, Guid invoice)
    {
        this.db = db; this.tenant = tenant; this.invoice = invoice;
        transaction = db.Database.CurrentTransaction!.GetDbTransaction();
    }

    internal sealed record Snapshot(byte[]? Version, Dictionary<Guid, int> Lines, Dictionary<Guid, int> Participants);

    internal static async Task<Snapshot> ReadAsync(AppDbContext db, Guid tenant, Guid invoice, CancellationToken ct)
    {
        try { return await ReadCoreAsync(db, tenant, invoice, ct); }
        catch (Exception error) when (ct.IsCancellationRequested && error is SqlException or InvalidOperationException)
        { throw new OperationCanceledException("Cancelled invoice ordinal snapshot.", error, ct); }
    }

    private static async Task<Snapshot> ReadCoreAsync(AppDbContext db, Guid tenant, Guid invoice, CancellationToken ct)
    {
        await using var command = db.Database.GetDbConnection().CreateCommand();
        command.Transaction = db.Database.CurrentTransaction!.GetDbTransaction();
        command.CommandText = "SELECT RowVersion FROM SalesInvoices WHERE TenantId=@tenant AND Id=@invoice; SELECT Id,Ordinal FROM SalesInvoiceLines WITH(FORCESEEK(IX_SalesInvoiceLines_TenantId_SalesInvoiceId_Ordinal(TenantId,SalesInvoiceId))) WHERE TenantId=@tenant AND SalesInvoiceId=@invoice; SELECT Id,Ordinal FROM SalesInvoiceParticipants WITH(FORCESEEK(IX_SalesInvoiceParticipants_TenantId_SalesInvoiceId_Ordinal(TenantId,SalesInvoiceId))) WHERE TenantId=@tenant AND SalesInvoiceId=@invoice;";
        Parameter(command, "@tenant", tenant); Parameter(command, "@invoice", invoice);
        await using var reader = await command.ExecuteReaderAsync(ct);
        byte[]? version = await reader.ReadAsync(ct) ? (byte[])reader.GetValue(0) : null;
        await reader.NextResultAsync(ct); var lines = await Map(reader, ct);
        await reader.NextResultAsync(ct); var participants = await Map(reader, ct);
        return new(version, lines, participants);
    }

    private static async Task<Dictionary<Guid, int>> Map(DbDataReader reader, CancellationToken ct)
    {
        var result = new Dictionary<Guid, int>();
        while (await reader.ReadAsync(ct)) result.Add(reader.GetGuid(0), reader.GetInt32(1));
        return result;
    }
    private static void Parameter(DbCommand command, string name, object value)
    {
        var parameter = command.CreateParameter(); parameter.ParameterName = name; parameter.Value = value; command.Parameters.Add(parameter);
    }
    private static void Validate(IReadOnlyDictionary<Guid, int> map, int limit, bool original)
    {
        if (map.Count > limit || map.Keys.Any(x => x == Guid.Empty) || map.Values.Any(x => x < 1 || x > limit || (long)x + limit > int.MaxValue) || map.Values.Distinct().Count() != map.Count)
        {
            if (original) throw new InvalidOperationException("Invalid persisted invoice ordinal state.");
            throw new SalesInvoiceValidationException([new("ordinals", "InvalidOrdinals", "Nieprawidłowa lub powtarzająca się kolejność elementów faktury.")]);
        }
    }
    private static EntityEntry[] Entries(AppDbContext db, Type type, Guid tenant, Guid invoice)
        => db.ChangeTracker.Entries().Where(x => x.Metadata.ClrType == type && Equals(x.Property("TenantId").CurrentValue, tenant) && Equals(x.Property("SalesInvoiceId").CurrentValue, invoice)).ToArray();
    private static Guid Id(EntityEntry entry) => (Guid)entry.Property("Id").CurrentValue!;
    private static Dictionary<Guid, int> Target(EntityEntry[] entries)
        => entries.Where(x => x.State != EntityState.Deleted).ToDictionary(Id, x => (int)x.Property("Ordinal").CurrentValue!);

    internal static async Task<SalesInvoiceOrdinals> PrepareAsync(AppDbContext db, SalesInvoice aggregate, Snapshot snapshot, CancellationToken ct)
    {
        db.ChangeTracker.DetectChanges();
        var prepared = new SalesInvoiceOrdinals(db, aggregate.TenantId, aggregate.Id);
        var collections = new[] { (Type: typeof(SalesInvoiceParticipant), Original: snapshot.Participants, Limit: 100, Table: "SalesInvoiceParticipants"), (Type: typeof(SalesInvoiceLine), Original: snapshot.Lines, Limit: 10000, Table: "SalesInvoiceLines") };
        // Validate BOTH collections before the first raw UPDATE.
        foreach (var collection in collections)
        {
            Validate(collection.Original, collection.Limit, true);
            var entries = Entries(db, collection.Type, aggregate.TenantId, aggregate.Id);
            var target = Target(entries); Validate(target, collection.Limit, false);
            var graph = collection.Type == typeof(SalesInvoiceLine) ? aggregate.Lines.Select(x => x.Id).ToHashSet() : aggregate.Participants.Select(x => x.Id).ToHashSet();
            if (!graph.SetEquals(target.Keys) || !collection.Original.Keys.ToHashSet().SetEquals(entries.Where(x => x.State != EntityState.Added).Select(Id)))
                throw new InvalidOperationException("Incomplete invoice graph or invalid entity states.");
            foreach (var entry in entries)
            {
                if (entry.State == EntityState.Added ? collection.Original.ContainsKey(Id(entry)) : !collection.Original.TryGetValue(Id(entry), out var old) || old != (int)entry.Property("Ordinal").OriginalValue!)
                    throw new InvalidOperationException("Untrusted invoice ordinal original values.");
            }
            prepared.targets.Add(collection.Type, target);
        }
        foreach (var collection in collections)
        {
            if (!SalesInvoiceOrdinalCollision.RequiresStaging(collection.Original, prepared.targets[collection.Type])) continue;
            var sql = collection.Type == typeof(SalesInvoiceLine)
                ? "UPDATE t SET Ordinal=Ordinal+{0} FROM SalesInvoiceLines AS t WITH(INDEX(IX_SalesInvoiceLines_TenantId_SalesInvoiceId_Ordinal)) WHERE TenantId={1} AND SalesInvoiceId={2}"
                : "UPDATE t SET Ordinal=Ordinal+{0} FROM SalesInvoiceParticipants AS t WITH(INDEX(IX_SalesInvoiceParticipants_TenantId_SalesInvoiceId_Ordinal)) WHERE TenantId={1} AND SalesInvoiceId={2}";
            var count = await db.Database.ExecuteSqlRawAsync(sql, [collection.Limit, aggregate.TenantId, aggregate.Id], ct);
            if (count != collection.Original.Count) throw new InvalidOperationException("Invoice ordinal staging row count mismatch.");
            foreach (var entry in Entries(db, collection.Type, aggregate.TenantId, aggregate.Id).Where(x => x.State != EntityState.Added))
            {
                var ordinal = entry.Property("Ordinal"); ordinal.OriginalValue = checked(collection.Original[Id(entry)] + collection.Limit);
                if (entry.State != EntityState.Deleted) ordinal.IsModified = true;
            }
        }
        if (db.OrdinalPreparation is not null) throw new InvalidOperationException("Nested ordinal preparation is not supported.");
        db.OrdinalPreparation = prepared;
        return prepared;
    }

    internal static async Task GuardAsync(AppDbContext db, CancellationToken ct)
    {
        var changed = db.ChangeTracker.Entries().Where(x => x.Entity is SalesInvoiceLine or SalesInvoiceParticipant && (x.State is EntityState.Added or EntityState.Deleted || x.Property("Ordinal").IsModified)).ToArray();
        var roots = db.ChangeTracker.Entries<SalesInvoice>().ToDictionary(x => (x.Entity.TenantId, x.Entity.Id));
        foreach (var group in changed.GroupBy(x => (Tenant: (Guid)x.Property("TenantId").CurrentValue!, Invoice: (Guid)x.Property("SalesInvoiceId").CurrentValue!)))
        {
            roots.TryGetValue((group.Key.Tenant, group.Key.Invoice), out var root);
            if (root?.State == EntityState.Deleted) continue;
            if (db.OrdinalPreparation is { } prepared && prepared.tenant == group.Key.Tenant && prepared.invoice == group.Key.Invoice && ReferenceEquals(prepared.transaction, db.Database.CurrentTransaction?.GetDbTransaction()))
            {
                foreach (var type in group.Select(x => x.Metadata.ClrType).Distinct())
                    if (!prepared.targets[type].OrderBy(x => x.Key).SequenceEqual(Target(Entries(db, type, group.Key.Tenant, group.Key.Invoice)).OrderBy(x => x.Key)))
                        throw new InvalidOperationException("Invoice graph changed after ordinal preparation.");
                continue;
            }
            var snapshot = root?.State == EntityState.Added ? new Snapshot(null, [], []) : await ReadAsync(db, group.Key.Tenant, group.Key.Invoice, ct);
            foreach (var type in group.Select(x => x.Metadata.ClrType).Distinct())
            {
                var original = type == typeof(SalesInvoiceLine) ? snapshot.Lines : snapshot.Participants;
                var limit = type == typeof(SalesInvoiceLine) ? 10000 : 100;
                Validate(original, limit, true); var target = new Dictionary<Guid, int>(original);
                foreach (var entry in group.Where(x => x.Metadata.ClrType == type))
                {
                    if (entry.State == EntityState.Deleted) target.Remove(Id(entry));
                    else target[Id(entry)] = (int)entry.Property("Ordinal").CurrentValue!;
                }
                Validate(target, limit, false);
                if (SalesInvoiceOrdinalCollision.RequiresStaging(original, target)) throw new InvalidOperationException("Colliding ordinal writes require protected repository preparation.");
            }
        }
    }
    public void Dispose() { if (ReferenceEquals(db.OrdinalPreparation, this)) db.OrdinalPreparation = null; }
}
