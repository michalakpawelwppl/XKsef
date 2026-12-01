using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Storage;
using xKsef.Domain.SalesInvoices;

namespace xKsef.Infrastructure.Persistence;

// One invoice mutation, including its post-SQL authorization, within either an owned transaction or a local savepoint.
internal static class SalesInvoicePersistenceScope
{
    public static Task ExecuteAsync(AppDbContext db, Guid tenant, Guid invoice, Func<Task> action, CancellationToken ct)
        => ExecuteAsync(db, tenant, invoice, async () => { await action(); return true; }, ct);

    public static async Task<T> ExecuteAsync<T>(AppDbContext db, Guid tenant, Guid invoice, Func<Task<T>> action, CancellationToken ct)
    {
        db.ChangeTracker.DetectChanges();
        var entries = db.ChangeTracker.Entries().ToArray();
        // SaveChanges flushes the entire context. Never silently include another pending unit of work.
        if (entries.Any(x => !BelongsTo(x, entries, tenant, invoice) && (x.State is EntityState.Added or EntityState.Modified or EntityState.Deleted || x.Entity is SalesInvoice other && other.PendingHistory.Count != 0)))
        {
            DetachInvoice(db, tenant, invoice);
            throw new InvalidOperationException("Save pending changes for other resources before starting an invoice mutation.");
        }

        var ambient = db.Database.CurrentTransaction;
        // SQL Server disables EF's automatic savepoints under MARS, but explicit SAVE/ROLLBACK
        // is already used by the coordinator. No reader is left active across this checkpoint.
        if (ambient is not null && !ambient.SupportsSavepoints && !db.Database.IsSqlServer())
        {
            DetachInvoice(db, tenant, invoice);
            throw new NotSupportedException("Invoice mutations in an ambient transaction require savepoints.");
        }
        await using var owned = ambient is null ? await db.Database.BeginTransactionAsync(ct) : null;
        var transaction = ambient ?? owned!;
        var connection = db.Database.GetDbConnection();
        var checkpoint = "si" + Guid.NewGuid().ToString("N")[..30];
        var checkpointCreated = false;
        var discarded = false;
        try
        {
            if (ambient is not null) { await transaction.CreateSavepointAsync(checkpoint, ct); checkpointCreated = true; }
            // SAVE TRANSACTION takes no document locks; the normal document/header hierarchy is unchanged.
            await SalesInvoiceWriteLocks.AcquireAsync(db, tenant, invoice, ct);
            var result = await action();
            if (owned is not null) await owned.CommitAsync(ct);
            return result;
        }
        catch (Exception original)
        {
            try
            {
                if (owned is not null) await owned.RollbackAsync(CancellationToken.None);
                else if (checkpointCreated && await StateAsync(db, transaction) == 1)
                    await transaction.RollbackToSavepointAsync(checkpoint, CancellationToken.None);
                else throw new InvalidOperationException("No safe invoice checkpoint is available in the active transaction.");
            }
            catch (Exception rollback)
            {
                // Invalidate the actual SQL transaction/connection, not merely an application flag or an exception.
                discarded = true;
                Exception cleanupFailure = rollback;
                try { DetachInvoice(db, tenant, invoice); }
                catch (Exception tracker) { cleanupFailure = new AggregateException(rollback, tracker); }
                await AbortAsync(db, transaction, connection);
                throw new InvalidOperationException("Invoice rollback failed; the entire transaction and context have been discarded.", new AggregateException(original, cleanupFailure));
            }
            finally
            {
                if (!discarded)
                {
                    try { DetachInvoice(db, tenant, invoice); }
                    catch (Exception tracker)
                    {
                        discarded = true; await AbortAsync(db, transaction, connection);
                        throw new InvalidOperationException("Invoice tracker recovery failed; the transaction and context have been discarded.", new AggregateException(original, tracker));
                    }
                }
            }
            throw;
        }
    }

    private static async Task<int> StateAsync(AppDbContext db, IDbContextTransaction transaction)
    {
        if (!db.Database.IsSqlServer()) return 1;
        await using var command = db.Database.GetDbConnection().CreateCommand(); command.Transaction = transaction.GetDbTransaction();
        command.CommandText = "SELECT XACT_STATE()";
        return Convert.ToInt32(await command.ExecuteScalarAsync(CancellationToken.None));
    }

    private static async Task AbortAsync(AppDbContext db, IDbContextTransaction transaction, System.Data.Common.DbConnection connection)
    {
        db.InvoiceTransactionDiscarded = true;
        try { await transaction.RollbackAsync(CancellationToken.None); } catch { /* The native connection must still be invalidated below. */ }
        try { if (connection is SqlConnection sql) SqlConnection.ClearPool(sql); }
        finally
        {
            try { await connection.CloseAsync(); }
            finally { try { await connection.DisposeAsync(); } finally { await db.DisposeAsync(); } }
        }
    }

    private static bool BelongsTo(EntityEntry entry, EntityEntry[] entries, Guid tenant, Guid invoice)
    {
        if (entry.Entity is SalesInvoice root) return root.TenantId == tenant && root.Id == invoice;
        var id = entry.Metadata.FindProperty("SalesInvoiceId") ?? entry.Metadata.FindProperty("InvoiceId");
        var tenantProperty = entry.Metadata.FindProperty("TenantId");
        if (id is not null && tenantProperty is not null)
            return Equals(entry.Property(id.Name).CurrentValue, invoice) && Equals(entry.Property(tenantProperty.Name).CurrentValue, tenant);
        if (entry.Metadata.FindOwnership() is { } ownership)
        {
            var principal = entries.FirstOrDefault(x => x.Metadata == ownership.PrincipalEntityType && ownership.Properties.Select(p => entry.Property(p.Name).CurrentValue)
                .SequenceEqual(ownership.PrincipalKey.Properties.Select(p => x.Property(p.Name).CurrentValue)));
            return principal is not null && BelongsTo(principal, entries, tenant, invoice);
        }
        return false;
    }

    private static void DetachInvoice(AppDbContext db, Guid tenant, Guid invoice)
    {
        // Do not discard unrelated tracked entities or earlier successful work in the parent transaction.
        var entries = db.ChangeTracker.Entries().ToArray();
        var owned = entries.Where(x => BelongsTo(x, entries, tenant, invoice)).ToArray();
        foreach (var entry in owned) entry.State = EntityState.Detached;
    }
}
