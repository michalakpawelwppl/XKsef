using System.Data;
using System.Data.Common;
using System.Globalization;
using System.Runtime.CompilerServices;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using xKsef.Application.SalesInvoices.Operations;

namespace xKsef.Infrastructure.Persistence;

public sealed record ProtectedInvoiceCounter(Guid SeriesId, int Period);

/// <summary>Starts the actual SQL transaction before any protected resource is accessed. External transactions are not adopted.</summary>
public static class TenantAuthorizationTransactions
{
    private sealed class State(Guid tenant, bool exclusive, bool declared)
    {
        public Guid Tenant { get; } = tenant;
        public HashSet<Guid> Tenants { get; } = [tenant];
        public bool Exclusive { get; } = exclusive;
        public bool Declared { get; } = declared;
        public bool Preparing { get; set; }
        public int Level { get; set; } = 1;
        public string LastKey { get; set; } = "";
        public Dictionary<string, string> Locks { get; } = new(StringComparer.Ordinal);
        public HashSet<Guid> Headers { get; } = [];
        public Dictionary<Guid, string> Series { get; } = [];
        public bool SellerProfilePhase { get; set; }
    }

    private static readonly ConditionalWeakTable<DbTransaction, State> Transactions = new();
    internal static bool IsProtected(AppDbContext db) => db.Database.CurrentTransaction is { } transaction && Transactions.TryGetValue(transaction.GetDbTransaction(), out _);
    public static string Resource(Guid tenant) => tenant != Guid.Empty ? $"xKsef:authorization:{tenant:N}" : throw new ArgumentException("Tenant is required.", nameof(tenant));
    public static IEnumerable<Guid> OrderIds(IEnumerable<Guid> ids) => ids.Distinct().OrderBy(x => x.ToString("N"), StringComparer.Ordinal);

    public static async Task<IDbContextTransaction> BeginBusinessAsync(AppDbContext db, Guid tenant, IEnumerable<Guid> invoices, IEnumerable<Guid>? series = null, IEnumerable<ProtectedInvoiceCounter>? counters = null, CancellationToken cancellationToken = default)
    {
        if (db.ChangeTracker.HasChanges()) throw new InvalidOperationException("Declare protected resources before staging changes.");
        return await BeginDeclaredWritesAsync(db, tenant, invoices, series, counters, cancellationToken);
    }

    internal static async Task<IDbContextTransaction> BeginDeclaredWritesAsync(AppDbContext db, Guid tenant, IEnumerable<Guid> invoices, IEnumerable<Guid>? series, IEnumerable<ProtectedInvoiceCounter>? counters, CancellationToken cancellationToken)
    {
        var transaction = await BeginAsync(db, tenant, false, true, cancellationToken);
        var state = Get(db); state.Preparing = true;
        try
        {
            var documents = OrderIds(invoices).ToArray();
            foreach (var invoice in documents)
                if (!await SqlTransactionLocks.AcquireAsync(db, $"xKsef:invoice:{tenant:N}:{invoice:N}", 10000, cancellationToken)) throw Conflict();
            foreach (var invoice in documents) await HeaderAsync(db, tenant, invoice, cancellationToken);
            foreach (var id in OrderIds(series ?? [])) await SeriesAsync(db, tenant, id, cancellationToken);
            foreach (var counter in (counters ?? []).Distinct().OrderBy(x => x.SeriesId.ToString("N"), StringComparer.Ordinal).ThenBy(x => x.Period))
                if (!await SqlTransactionLocks.AcquireAsync(db, $"xKsef:counter:{tenant:N}:{counter.SeriesId:N}:{counter.Period.ToString(CultureInfo.InvariantCulture)}", 10000, cancellationToken)) throw Conflict();
            state.Preparing = false;
            return transaction;
        }
        catch { await transaction.DisposeAsync(); throw; }
    }

    public static Task<IDbContextTransaction> BeginAuthorizationChangeAsync(AppDbContext db, Guid tenant, CancellationToken cancellationToken = default)
        => BeginAsync(db, tenant, true, true, cancellationToken);

    public static async Task<IDbContextTransaction> BeginAuthorizationChangesAsync(AppDbContext db, IEnumerable<Guid> tenants, CancellationToken cancellationToken = default)
    {
        var ids = OrderIds(tenants).ToArray();
        if (ids.Length == 0) throw new ArgumentException("At least one tenant is required.", nameof(tenants));
        var transaction = await BeginAuthorizationChangeAsync(db, ids[0], cancellationToken);
        try
        {
            foreach (var tenant in ids.Skip(1))
            {
                Get(db).Tenants.Add(tenant);
                if (!await SqlTransactionLocks.AcquireAsync(db, Resource(tenant), 10000, cancellationToken)) throw Conflict();
            }
            return transaction;
        }
        catch { await transaction.DisposeAsync(); throw; }
    }

    internal static Task<IDbContextTransaction> BeginOwnedBusinessAsync(AppDbContext db, Guid tenant, CancellationToken ct)
        => BeginAsync(db, tenant, false, false, ct);

    internal static async Task<IDbContextTransaction> BeginSeriesAdministrationAsync(AppDbContext db, Guid tenant, IEnumerable<Guid> series, CancellationToken ct)
    {
        var transaction = await BeginOwnedBusinessAsync(db, tenant, ct);
        try
        {
            // Namespace serialization needs the existing tenant key, not hydration of version-dependent tenant columns.
            await db.Database.SqlQuery<int>($"SELECT COUNT(*) AS Value FROM [Tenants] WITH (UPDLOCK,HOLDLOCK) WHERE [Id]={tenant}").SingleAsync(ct);
            foreach (var id in OrderIds(series)) await SeriesAsync(db, tenant, id, ct, true);
            return transaction;
        }
        catch { await transaction.DisposeAsync(); throw; }
    }

    private static async Task<IDbContextTransaction> BeginAsync(AppDbContext db, Guid tenant, bool exclusive, bool declared, CancellationToken ct)
    {
        _ = Resource(tenant);
        if (!db.Database.IsSqlServer()) throw new NotSupportedException("Protected transactions require SQL Server.");
        if (db.Database.CurrentTransaction is not null || System.Transactions.Transaction.Current is not null)
            throw new InvalidOperationException("Start the protected transaction before any other transaction or resource lock.");
        var transaction = await db.Database.BeginTransactionAsync(IsolationLevel.ReadCommitted, ct);
        try
        {
            Transactions.Add(transaction.GetDbTransaction(), new(tenant, exclusive, declared));
            var acquired = exclusive ? await SqlTransactionLocks.AcquireAsync(db, Resource(tenant), 10000, ct) : await SqlTransactionLocks.AcquireSharedAsync(db, Resource(tenant), 10000, ct);
            if (!acquired) throw Conflict();
            return transaction;
        }
        catch { await transaction.DisposeAsync(); throw; }
    }

    private static State Get(AppDbContext db)
    {
        var transaction = db.Database.CurrentTransaction ?? throw new InvalidOperationException("A protected transaction is required.");
        if (!ReferenceEquals(transaction.GetDbTransaction().Connection, db.Database.GetDbConnection()))
            throw new InvalidOperationException("Protection must use the actual writing connection and transaction.");
        if (transaction.GetDbTransaction().IsolationLevel != IsolationLevel.ReadCommitted)
            throw new NotSupportedException("Protected transactions require READ COMMITTED.");
        if (!Transactions.TryGetValue(transaction.GetDbTransaction(), out var state))
            throw new InvalidOperationException("Uncontrolled parent transaction. Use TenantAuthorizationTransactions to declare resources before starting work.");
        return state;
    }

    internal static async Task EnsureAsync(AppDbContext db, Guid tenant, bool exclusive, CancellationToken ct)
    {
        if (!db.Database.IsSqlServer()) return;
        var state = Get(db);
        if (!state.Tenants.Contains(tenant) || state.Exclusive != exclusive)
            throw new InvalidOperationException("A transaction cannot mix authorization changes and business operations or tenants.");
        await VerifyAsync(db, Resource(tenant), exclusive ? "Exclusive" : "Shared", ct);
    }

    internal static async Task<T> ReadFactsAsync<T>(AppDbContext db, Guid tenant, Func<Task<T>> read, CancellationToken ct)
    {
        if (!db.Database.IsSqlServer()) return await read();
        if (db.Database.CurrentTransaction is not null)
        {
            var state = Get(db);
            if (!state.Tenants.Contains(tenant)) throw new InvalidOperationException("Cross-tenant authorization inside a protected transaction is not supported.");
            await VerifyAsync(db, Resource(tenant), state.Exclusive ? "Exclusive" : "Shared", ct);
            return await read();
        }
        await using var transaction = await BeginOwnedBusinessAsync(db, tenant, ct);
        var result = await read();
        await transaction.CommitAsync(ct);
        return result;
    }

    internal static async Task BeforeLockAsync(AppDbContext db, string resource, string mode, CancellationToken ct)
    {
        if (!db.Database.IsSqlServer()) return;
        if (resource.StartsWith("xKsef:authorization:", StringComparison.Ordinal))
        {
            var authorization = Get(db);
            if (!authorization.Tenants.Any(x => Resource(x) == resource) || mode != (authorization.Exclusive ? "Exclusive" : "Shared"))
                throw new InvalidOperationException("Authorization lock conversion or undeclared tenant.");
            return;
        }
        var parts = resource.Split(':');
        if (parts.Length >= 2 && parts[0] == "xKsef" && parts[1] == "vat-settings" && Get(db).SellerProfilePhase)
            throw new InvalidOperationException("VAT sources must be acquired before seller profile sources.");
        if (parts.Length == 3 && parts[0] == "xKsef" && parts[1] == "seller-profile")
        {
            var profileTenant = Guid.ParseExact(parts[2], "N");
            await EnsureAsync(db, profileTenant, false, ct);
            var profileState = Get(db);
            if (profileState.Locks.TryGetValue(resource, out var profileMode))
            {
                if (profileMode != mode) throw new InvalidOperationException("Seller profile lock conversion is not supported.");
                await VerifyAsync(db, resource, mode, ct); return;
            }
            if (profileState.Level >= 7 || profileState.Declared && !profileState.Preparing)
                throw new InvalidOperationException("Declare seller profile protection before DML and before completing the resource declaration.");
            profileState.SellerProfilePhase = true; profileState.Locks.Add(resource, mode); return;
        }
        if (parts.Length < 4 || parts[0] != "xKsef" || parts[1] is not ("operation" or "invoice" or "counter")) return;
        var tenant = Guid.ParseExact(parts[2], "N");
        await EnsureAsync(db, tenant, false, ct);
        var state = Get(db);
        if (state.Locks.TryGetValue(resource, out var held))
        {
            if (held != mode) throw new InvalidOperationException("Lock conversion is not supported.");
            await VerifyAsync(db, resource, mode, ct);
            return;
        }
        var level = parts[1] == "operation" ? 2 : parts[1] == "invoice" ? 3 : 6;
        var key = parts[1] == "counter" ? $"{parts[3]}:{int.Parse(parts[4], CultureInfo.InvariantCulture):D10}" : parts[3];
        Advance(state, level, key);
        state.Locks.Add(resource, mode);
    }

    private static void Advance(State state, int level, string key)
    {
        if (state.SellerProfilePhase || state.Declared && !state.Preparing || level < state.Level || level == state.Level && StringComparer.Ordinal.Compare(key, state.LastKey) < 0)
            throw new InvalidOperationException("Resource was not declared or violates the transaction-wide lock hierarchy.");
        state.Level = level; state.LastKey = key;
    }

    internal static async Task HeaderAsync(AppDbContext db, Guid tenant, Guid invoice, CancellationToken ct)
    {
        await EnsureAsync(db, tenant, false, ct);
        var state = Get(db);
        if (!state.Headers.Contains(invoice)) Advance(state, 4, invoice.ToString("N"));
        await db.Database.SqlQuery<int>($"SELECT COUNT(*) AS Value FROM [SalesInvoices] WITH (UPDLOCK,ROWLOCK) WHERE [TenantId]={tenant} AND [Id]={invoice}").SingleAsync(ct);
        state.Headers.Add(invoice);
    }

    internal static async Task SeriesAsync(AppDbContext db, Guid tenant, Guid series, CancellationToken ct, bool exclusive = false)
    {
        await EnsureAsync(db, tenant, false, ct);
        var state = Get(db);
        var resource = $"xKsef:series:{tenant:N}:{series:N}";
        var mode = exclusive ? "Exclusive" : "Shared";
        if (state.Series.TryGetValue(series, out var held))
        {
            if (held != mode) throw new InvalidOperationException("Series lock conversion is not supported.");
            await VerifyAsync(db, resource, mode, ct);
            return;
        }
        Advance(state, 5, series.ToString("N"));
        var acquired = exclusive ? await SqlTransactionLocks.AcquireAsync(db, resource, 10000, ct) : await SqlTransactionLocks.AcquireSharedAsync(db, resource, 10000, ct);
        if (!acquired) throw Conflict();
        if (exclusive)
            await db.Database.SqlQuery<int>($"SELECT COUNT(*) AS Value FROM [InvoiceNumberSeries] WITH (XLOCK,HOLDLOCK) WHERE [TenantId]={tenant} AND [Id]={series}").SingleAsync(ct);
        else
            await db.Database.SqlQuery<int>($"SELECT COUNT(*) AS Value FROM [InvoiceNumberSeries] WITH (HOLDLOCK) WHERE [TenantId]={tenant} AND [Id]={series}").SingleAsync(ct);
        state.Series.Add(series, mode);
    }

    internal static void BeforeWrite(AppDbContext db)
    {
        if (!db.Database.IsSqlServer() || db.Database.CurrentTransaction is null) return;
        if (Transactions.TryGetValue(db.Database.CurrentTransaction.GetDbTransaction(), out var state) && !state.Exclusive)
            state.Level = Math.Max(state.Level, 7);
    }
    internal static async Task VerifySourceDocumentAsync(AppDbContext db, Guid tenant, Guid invoice, CancellationToken ct)
    {
        await EnsureAsync(db, tenant, false, ct);
        if (!Get(db).Headers.Contains(invoice)) throw new InvalidOperationException("Declare the document and header before product sources.");
        await VerifyAsync(db, $"xKsef:invoice:{tenant:N}:{invoice:N}", "Exclusive", ct);
    }
    internal static bool SourceDmlStarted(AppDbContext db) => Get(db).Level >= 7;
    internal static void RecordSourceProductLocks(AppDbContext db, Guid tenant, IEnumerable<Guid> ids, bool record)
    {
        var state = Get(db);
        foreach (var id in ids)
        {
            var key = $"xKsef:product:{tenant:N}:{id:N}";
            if (state.SellerProfilePhase && !state.Locks.ContainsKey(key)) throw new InvalidOperationException("Product sources must be acquired before seller profile sources.");
            if (state.Locks.TryGetValue(key, out var mode) && mode != "Shared") throw new InvalidOperationException("Product source locks cannot convert lock modes.");
            if (record) state.Locks[key] = "Shared";
        }
    }

    internal static async Task VerifyAsync(AppDbContext db, string resource, string expected, CancellationToken ct)
    {
        ct.ThrowIfCancellationRequested();
        await using var command = db.Database.GetDbConnection().CreateCommand();
        command.Transaction = db.Database.CurrentTransaction!.GetDbTransaction();
        command.CommandText = "SELECT APPLOCK_MODE('public', @resource, 'Transaction')";
        var parameter = command.CreateParameter(); parameter.ParameterName = "@resource"; parameter.Value = resource; command.Parameters.Add(parameter);
        string? actual;
        try { actual = Convert.ToString(await command.ExecuteScalarAsync(ct), CultureInfo.InvariantCulture); }
        catch (Exception exception) when (ct.IsCancellationRequested && exception is SqlException or InvalidOperationException)
        {
            // SqlClient can report cancellation of this native scalar query as a severe SQL error as well.
            throw new OperationCanceledException("Cancelled authorization lock verification.", exception, ct);
        }
        if (actual != expected)
        {
            await SalesInvoicePersistenceScope.AbortAsync(db, db.Database.CurrentTransaction!, db.Database.GetDbConnection());
            throw new InvalidOperationException("The actual SQL transaction lost its declared lock and was discarded. Restart the protected transaction.");
        }
    }

    private static SalesInvoiceOperationConflictException Conflict() => new("ConcurrencyConflict");
}
