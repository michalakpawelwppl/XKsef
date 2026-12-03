using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Storage;
using xKsef.Domain.SalesInvoices;
using xKsef.Domain.InvoiceNumberSeries;

namespace xKsef.Infrastructure.Persistence;

// One invoice mutation, including its post-SQL authorization, within either an owned transaction or a local savepoint.
internal static class SalesInvoicePersistenceScope
{
    public static Task ExecuteAsync(AppDbContext db, Guid tenant, Guid invoice, Func<Task> action, CancellationToken ct, Func<CancellationToken, Task>? authorize = null)
        => ExecuteAsync(db, tenant, invoice, async () => { await action(); return true; }, ct, authorize);

    public static async Task<T> ExecuteAsync<T>(AppDbContext db, Guid tenant, Guid invoice, Func<Task<T>> action, CancellationToken ct, Func<CancellationToken, Task>? authorize = null)
        => await ExecuteCoreAsync(db, tenant, invoice, action, ct, false, authorize);

    public static async Task<T> ExecuteNumberingAsync<T>(AppDbContext db, Guid tenant, Guid invoice, Func<Task<T>> action, CancellationToken ct, Func<CancellationToken, Task>? authorize = null)
    {
        if (!db.Database.IsSqlServer()) throw new NotSupportedException("Numbering requires SQL Server transaction checkpoints.");
        if (db.Database.CurrentTransaction is { } parent && parent.GetDbTransaction().IsolationLevel != System.Data.IsolationLevel.ReadCommitted)
            throw new NotSupportedException("Numbering requires READ COMMITTED to evaluate current authorization.");
        if (db.ChangeTracker.HasChanges() || db.ChangeTracker.Entries<SalesInvoice>().Any(x => x.Entity.PendingHistory.Count != 0))
            throw new InvalidOperationException("Save pending changes before starting a numbering operation.");
        // Reload the target graph and counters without losing unrelated tracked parent work.
        DetachInvoice(db, tenant, invoice, true);
        try { return await ExecuteCoreAsync(db, tenant, invoice, action, ct, true, authorize); }
        finally { if (!db.InvoiceTransactionDiscarded) DetachInvoice(db, tenant, invoice, true); }
    }

    private static async Task<T> ExecuteCoreAsync<T>(AppDbContext db, Guid tenant, Guid invoice, Func<Task<T>> action, CancellationToken ct, bool numbering, Func<CancellationToken, Task>? authorize)
    {
        db.ChangeTracker.DetectChanges();
        var entries = db.ChangeTracker.Entries().ToArray();
        // SaveChanges flushes the entire context. Never silently include another pending unit of work.
        if (entries.Any(x => !BelongsTo(x, entries, tenant, invoice) && !(numbering && x.Entity is InvoiceNumberCounter counter && counter.TenantId == tenant) && (x.State is EntityState.Added or EntityState.Modified or EntityState.Deleted || x.Entity is SalesInvoice other && other.PendingHistory.Count != 0)))
        {
            DetachInvoice(db, tenant, invoice, numbering);
            throw new InvalidOperationException("Save pending changes for other resources before starting an invoice mutation.");
        }

        var ambient = db.Database.CurrentTransaction;
        // SQL Server disables EF's automatic savepoints under MARS, but explicit SAVE/ROLLBACK
        // is already used by the coordinator. No reader is left active across this checkpoint.
        if (ambient is not null && !ambient.SupportsSavepoints && !db.Database.IsSqlServer())
        {
            DetachInvoice(db, tenant, invoice, numbering);
            throw new NotSupportedException("Invoice mutations in an ambient transaction require savepoints.");
        }
        IDbContextTransaction? owned = null;
        try
        {
            if (ambient is null) owned = await TenantAuthorizationTransactions.BeginOwnedBusinessAsync(db, tenant, ct);
            await TenantAuthorizationTransactions.EnsureAsync(db, tenant, false, ct);
        }
        catch (Exception original)
        {
            try { if (!db.InvoiceTransactionDiscarded) DetachInvoice(db, tenant, invoice, numbering); }
            catch (Exception tracker)
            {
                if (db.Database.CurrentTransaction is { } active) await AbortAsync(db, active, db.Database.GetDbConnection());
                else { db.InvoiceTransactionDiscarded = true; await db.DisposeAsync(); }
                throw new InvalidOperationException("Invoice entry recovery failed; the context was discarded.", new AggregateException(original, tracker));
            }
            finally { if (owned is not null && !db.InvoiceTransactionDiscarded) await owned.DisposeAsync(); }
            throw;
        }
        await using var ownedScope = owned;
        var transaction = ambient ?? owned!;
        var connection = db.Database.GetDbConnection();
        var checkpoint = "si" + Guid.NewGuid().ToString("N")[..30];
        var checkpointCreated = false;
        var discarded = false;
        try
        {
            if (ambient is not null) { await transaction.CreateSavepointAsync(checkpoint, ct); checkpointCreated = true; }
            if (authorize is not null) await authorize(ct);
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
                try { DetachInvoice(db, tenant, invoice, numbering); }
                catch (Exception tracker) { cleanupFailure = new AggregateException(rollback, tracker); }
                await AbortAsync(db, transaction, connection);
                throw new InvalidOperationException("Invoice rollback failed; the entire transaction and context have been discarded.", new AggregateException(original, cleanupFailure));
            }
            finally
            {
                if (!discarded)
                {
                    try { DetachInvoice(db, tenant, invoice, numbering); }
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

    internal static async Task AbortAsync(AppDbContext db, IDbContextTransaction transaction, System.Data.Common.DbConnection connection)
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

    private static void DetachInvoice(AppDbContext db, Guid tenant, Guid invoice, bool numbering = false)
    {
        // Do not discard unrelated tracked entities or earlier successful work in the parent transaction.
        var entries = db.ChangeTracker.Entries().ToArray();
        var owned = entries.Where(x => BelongsTo(x, entries, tenant, invoice) || numbering && x.Entity is InvoiceNumberCounter counter && counter.TenantId == tenant).ToArray();
        foreach (var entry in owned) entry.State = EntityState.Detached;
    }
}
