using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using xKsef.Application.InvoiceNumbering;
using xKsef.Application.SalesInvoices;
using xKsef.Application.SalesInvoices.Operations;
using xKsef.Domain.SalesInvoices;
using xKsef.Domain.SalesInvoices.Operations;
using xKsef.Domain.InvoiceNumberSeries;

namespace xKsef.Infrastructure.Persistence.Repositories;

public sealed class SalesInvoiceOperationExecutor(AppDbContext db, ISalesInvoiceRepository invoices, TimeProvider clock) : ISalesInvoiceOperationExecutor
{
    public async Task<SalesInvoiceOperationResult> ExecuteAsync(SalesInvoiceOperationCommand command, Func<CancellationToken, Task> authorize, Func<CancellationToken, Task<SalesInvoiceOperationEffect>> action, CancellationToken cancellationToken = default)
    {
        await authorize(cancellationToken); // Never look up a key or a result before authorization.
        SalesInvoiceOperationHash.Validate(command);
        if (db.Database.CurrentTransaction is not null || db.ChangeTracker.HasChanges()) throw new InvalidOperationException("Operacja wymaga czystej, niezależnej jednostki pracy.");
        db.ChangeTracker.Clear();
        await using var transaction = await TenantAuthorizationTransactions.BeginOwnedBusinessAsync(db, command.TenantId, cancellationToken);
        try
        {
            await authorize(cancellationToken); // Fresh facts under S, before any operation/document resource.
            if (!await SqlTransactionLocks.AcquireAsync(db, $"xKsef:operation:{command.TenantId:N}:{command.OperationId:N}", 1000, cancellationToken))
            {
                await authorize(cancellationToken);
                return new(false, true, null, null); // An uncommitted local transaction owns the key; never read dirty data.
            }
            await authorize(cancellationToken); // Waiting must not preserve permissions that have since been revoked.
            var operation = await db.Set<SalesInvoiceOperation>().SingleOrDefaultAsync(x => x.TenantId == command.TenantId && x.OperationId == command.OperationId, cancellationToken);
            if (operation is not null)
            {
                if (operation.Kind != command.Kind || operation.InvoiceId != command.InvoiceId || !operation.InputHash.SequenceEqual(SalesInvoiceOperationHash.Compute(command, operation.HashVersion)))
                    throw new SalesInvoiceOperationConflictException("OperationKeyReused");
                var replay = await ReadAsync(operation, true, cancellationToken);
                await authorize(cancellationToken); await transaction.CommitAsync(cancellationToken); return replay;
            }
            // The reservation key predates the shared registry. Never allow a legacy key to acquire new meaning.
            if (await db.Set<xKsef.Domain.InvoiceNumberSeries.InvoiceNumberReservation>().AnyAsync(x => x.TenantId == command.TenantId && x.OperationId == command.OperationId, cancellationToken))
                throw new SalesInvoiceOperationConflictException("LegacyReservationKeyRequiresReconciliation");
            var hash = SalesInvoiceOperationHash.Compute(command);
            await SalesInvoiceWriteLocks.AcquireAsync(db, command.TenantId, command.InvoiceId, cancellationToken);
            await authorize(cancellationToken);
            var name = await db.Users.AsNoTracking().Where(x => x.Id == command.InitiatorId).Select(x => x.UserName).SingleOrDefaultAsync(cancellationToken) ?? command.InitiatorId;
            operation = new(command.TenantId, command.OperationId, command.InvoiceId, command.Kind, command.InitiatorId, name, SalesInvoiceOperationHash.VersionFor(command), hash, clock.GetUtcNow());
            await transaction.CreateSavepointAsync("BeforeInvoiceOperation", cancellationToken);
            db.LocalSalesInvoiceOperation = (command.TenantId, command.InvoiceId, command.OperationId);
            SalesInvoiceOperationEffect effect; bool failed = false; IReadOnlyList<InvoiceValidationIssue>? validationIssues = null;
            try
            {
                if (command.Kind is SalesInvoiceOperationKind.Create or SalesInvoiceOperationKind.CreateAndApprove && await db.Set<xKsef.Domain.SalesInvoices.History.SalesInvoiceIdentity>().AnyAsync(x => x.TenantId == command.TenantId && x.InvoiceId == command.InvoiceId, cancellationToken))
                    throw new SalesInvoiceConflictException(); // A deleted identity cannot be reused by a new create either.
                effect = await action(cancellationToken);
            }
            catch (Exception exception) when (BusinessFailure(exception) is not null)
            {
                await transaction.RollbackToSavepointAsync("BeforeInvoiceOperation", cancellationToken); db.ChangeTracker.Clear();
                failed = true; effect = new(BusinessFailure(exception)!);
                validationIssues = (exception as SalesInvoiceValidationException)?.Issues;
            }
            var invoice = await invoices.GetAsync(command.TenantId, command.InvoiceId, false, cancellationToken);
            operation.Record(invoice, effect.ReservationId, effect.Complete, effect.Code, clock.GetUtcNow(), failed);
            db.Set<SalesInvoiceOperation>().Add(operation); await db.SaveChangesAsync(cancellationToken);
            var result = (await ReadAsync(operation, false, cancellationToken)) with { ValidationIssues = validationIssues };
            await authorize(cancellationToken);
            await transaction.CommitAsync(cancellationToken); return result;
        }
        catch (DbUpdateConcurrencyException) { throw new SalesInvoiceOperationConflictException("ConcurrencyConflict"); }
        catch (Exception exception) when (IsSqlConcurrencyFailure(exception)) { throw new SalesInvoiceOperationConflictException("ConcurrencyConflict", exception); }
        finally { db.LocalSalesInvoiceOperation = null; if (!db.InvoiceTransactionDiscarded) db.ChangeTracker.Clear(); }
    }

    private async Task<SalesInvoiceOperationResult> ReadAsync(SalesInvoiceOperation operation, bool replayed, CancellationToken cancellationToken)
    {
        var original = new SalesInvoiceOperationOutcome(operation.OperationId, operation.Status, operation.ResultCode, operation.ResultInvoiceId, operation.ResultRevision,
            operation.ResultVersion is null ? null : Convert.ToBase64String(operation.ResultVersion), operation.ResultDocumentStatus, operation.ResultKsefStatus, operation.ResultIssueMode,
            operation.ResultInvoiceNumber, operation.ResultKsefNumber, operation.ReservationId);
        return new(replayed, operation.Status == SalesInvoiceOperationStatus.InProgress, original, await invoices.GetAsync(operation.TenantId, operation.InvoiceId, false, cancellationToken));
    }
    private static string? BusinessFailure(Exception exception) => exception switch
    {
        SalesInvoiceValidationException => "ValidationFailed", SalesInvoiceConflictException => "InvoiceConflict", KeyNotFoundException => "InvoiceUnavailable",
        InvoiceNumberingConflictException conflict when conflict.Code != "ConcurrencyConflict" => conflict.Code, _ => null
    };
    private static bool IsSqlConcurrencyFailure(Exception exception)
    {
        for (Exception? current = exception; current is not null; current = current.InnerException)
            if (current is SqlException { Number: 1205 or 1222 or -2 }) return true;
        return false;
    }
}
