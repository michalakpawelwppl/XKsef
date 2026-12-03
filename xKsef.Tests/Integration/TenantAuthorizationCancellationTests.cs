using System.Data.Common;
using System.Diagnostics;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Data.SqlClient;
using xKsef.Application.SalesInvoices.Operations;
using xKsef.Domain.SalesInvoices.History;
using xKsef.Domain.SalesInvoices.Operations;
using xKsef.Domain.Tenants;
using xKsef.Infrastructure.Persistence;
using xKsef.Infrastructure.Persistence.Repositories;

namespace xKsef.Tests.Integration;

public sealed partial class TenantAuthorizationTransactionTests
{
    public static IEnumerable<object[]> CancellationConfigurations()
    {
        foreach (var configuration in Configurations())
        foreach (var parent in new[] { false, true })
        foreach (var phase in new[] { "before-command", "before-send", "after-result" }) yield return [configuration[0], configuration[1], parent, phase];
    }

    private sealed class AfterAuditSql(Action action) : SaveChangesInterceptor
    {
        public bool Armed { get; set; }
        public int Calls { get; private set; }
        public override ValueTask<int> SavedChangesAsync(SaveChangesCompletedEventData eventData, int result, CancellationToken cancellationToken = default)
        {
            if (Armed) { Armed = false; Calls++; action(); }
            return ValueTask.FromResult(result);
        }
    }

    // SqlClient diagnostics observe the unmodified native command. "Before" is BEFORE sending;
    // "After" is AFTER ExecuteScalar has completed. Neither claims cancellation inside APPLOCK_MODE.
    private sealed class CancelVerification(DbConnection connection, CancellationTokenSource cancellation, string phase) : IObserver<DiagnosticListener>, IObserver<KeyValuePair<string, object?>>, IDisposable
    {
        private readonly List<IDisposable> subscriptions = [];
        private IDisposable? listeners;
        private SqlCommand? target;
        public bool Armed { get; set; }
        public int Before { get; private set; }
        public int After { get; private set; }
        public void Start() => listeners = DiagnosticListener.AllListeners.Subscribe(this);
        public void OnNext(DiagnosticListener listener) { if (listener.Name == "SqlClientDiagnosticListener") subscriptions.Add(listener.Subscribe(this)); }
        public void OnNext(KeyValuePair<string, object?> entry)
        {
            if (entry.Value?.GetType().GetProperty("Command")?.GetValue(entry.Value) is not SqlCommand command || !ReferenceEquals(command.Connection, connection)
                || !command.CommandText.StartsWith("SELECT APPLOCK_MODE", StringComparison.Ordinal)) return;
            if (!Armed && !ReferenceEquals(command, target)) return;
            if (entry.Key.EndsWith("WriteCommandBefore", StringComparison.Ordinal))
            {
                target ??= command;
                Before++; if (phase == "before-send") { Armed = false; cancellation.Cancel(); }
            }
            if (entry.Key.EndsWith("WriteCommandAfter", StringComparison.Ordinal)) { After++; Armed = false; cancellation.Cancel(); }
        }
        public void OnCompleted() { }
        public void OnError(Exception error) { }
        public void Dispose() { listeners?.Dispose(); foreach (var subscription in subscriptions) subscription.Dispose(); }
    }

    [Theory]
    [MemberData(nameof(CancellationConfigurations))]
    public async Task R03_CancellationAtExplicitNativeVerificationBoundaryRollsBackAndCanRetry(bool mars, bool rcsi, bool parent, string phase)
    {
        await using var f = await Database.Create(mars, rcsi); using var cancellation = new CancellationTokenSource(); CancelVerification? observer = null;
        var afterSql = new AfterAuditSql(() => { observer!.Armed = true; if (phase == "before-command") cancellation.Cancel(); });
        await using var db = f.Context(afterSql); await db.Database.OpenConnectionAsync();
        using var observation = observer = new CancelVerification(db.Database.GetDbConnection(), cancellation, phase); observer.Start();
        var invoice = Invoice(f); var operation = Guid.NewGuid(); var marker = new TaxEntity { Name = "earlier parent work", Nip = Guid.NewGuid().ToString("N")[..10] };
        var transaction = parent ? await TenantAuthorizationTransactions.BeginBusinessAsync(db, f.Tenant, [invoice.Id]) : null;
        try
        {
            if (parent) { db.Add(marker); await db.SaveChangesAsync(); }
            afterSql.Armed = true;
            async Task Execute(CancellationToken ct)
            {
                var repository = new SalesInvoiceRepository(db);
                if (parent) await repository.AddAsync(invoice, ct, token => Authorize(db, f, token));
                else await new SalesInvoiceOperationExecutor(db, repository, TimeProvider.System).ExecuteAsync(new(f.Tenant, operation, invoice.Id, f.User, SalesInvoiceOperationKind.Create, null, new xKsef.Domain.SalesInvoices.SalesInvoiceDraft()),
                    token => Authorize(db, f, token), async token => { await repository.AddAsync(invoice, token, nested => Authorize(db, f, nested)); return new("Created"); }, ct);
            }
            await Assert.ThrowsAnyAsync<OperationCanceledException>(() => Execute(cancellation.Token));
            observer.Armed = false;
            Assert.Equal(1, afterSql.Calls); Assert.DoesNotContain(db.ChangeTracker.Entries(), x => x.Entity == invoice);
            Assert.Equal(phase == "before-command" ? 0 : 1, observer.Before); Assert.Equal(phase == "after-result" ? 1 : 0, observer.After);
            Assert.False(await db.SalesInvoices.AnyAsync(x => x.Id == invoice.Id));
            Assert.False(await db.Set<SalesInvoiceOperation>().AnyAsync(x => x.OperationId == operation));
            Assert.False(await db.Set<SalesInvoiceBusinessEvent>().AnyAsync(x => x.InvoiceId == invoice.Id));
            if (parent)
            {
                Assert.Equal("Shared", await LockMode(db, TenantAuthorizationTransactions.Resource(f.Tenant)));
                Assert.Equal(1, await db.Database.SqlQuery<int>($"SELECT CONVERT(int,XACT_STATE()) AS Value").SingleAsync());
                Assert.Same(marker, db.TaxEntities.Local.Single());
                await transaction!.CommitAsync(); await transaction.DisposeAsync();
            }
            else Assert.Null(db.Database.CurrentTransaction);
            await using (var admin = f.Context())
            await using (var available = await TenantAuthorizationTransactions.BeginAuthorizationChangeAsync(admin, f.Tenant)) { }
            invoice = Invoice(f, invoice.Id);
            await Execute(default); // Same document and operation key; no permanent Failed may prevent retry.
        }
        finally { if (transaction is not null) await transaction.DisposeAsync(); }
        await using var check = f.Context(); Assert.Single(await check.SalesInvoices.Where(x => x.Id == invoice.Id).ToArrayAsync());
        Assert.Single(await check.Set<SalesInvoiceBusinessEvent>().Where(x => x.InvoiceId == invoice.Id).ToArrayAsync());
        Assert.Equal(parent, await check.TaxEntities.AnyAsync(x => x.Id == marker.Id));
        if (!parent) Assert.Equal(SalesInvoiceOperationStatus.Succeeded, (await check.Set<SalesInvoiceOperation>().SingleAsync(x => x.OperationId == operation)).Status);
    }
}
