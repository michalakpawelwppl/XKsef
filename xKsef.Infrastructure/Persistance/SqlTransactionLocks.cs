using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace xKsef.Infrastructure.Persistence;

internal static class SqlTransactionLocks
{
    public static async Task<bool> AcquireAsync(AppDbContext db, string resource, int timeout, CancellationToken cancellationToken)
        => await AcquireAsync(db, resource, timeout, "Exclusive", cancellationToken);

    public static async Task<bool> AcquireSharedAsync(AppDbContext db, string resource, int timeout, CancellationToken cancellationToken)
        => await AcquireAsync(db, resource, timeout, "Shared", cancellationToken);

    private static async Task<bool> AcquireAsync(AppDbContext db, string resource, int timeout, string mode, CancellationToken cancellationToken)
    {
        // Standalone aggregate reads use a short document S transaction after authorization has completed.
        if (!(mode == "Shared" && resource.StartsWith("xKsef:invoice:", StringComparison.Ordinal) && !TenantAuthorizationTransactions.IsProtected(db)))
            await TenantAuthorizationTransactions.BeforeLockAsync(db, resource, mode, cancellationToken);
        var transaction = db.Database.CurrentTransaction ?? throw new InvalidOperationException("Blokada wymaga transakcji SQL.");
        await using var command = db.Database.GetDbConnection().CreateCommand(); command.Transaction = transaction.GetDbTransaction();
        command.CommandText = "DECLARE @result int; EXEC @result=sys.sp_getapplock @Resource=@resource,@LockMode=@mode,@LockOwner='Transaction',@LockTimeout=@timeout; SELECT @result;";
        command.Parameters.Add(new SqlParameter("@mode", mode));
        command.Parameters.Add(new SqlParameter("@resource", resource)); command.Parameters.Add(new SqlParameter("@timeout", timeout));
        int result;
        try { result = Convert.ToInt32(await command.ExecuteScalarAsync(cancellationToken)); }
        catch (Exception exception) when (cancellationToken.IsCancellationRequested && exception is SqlException or InvalidOperationException)
        {
            // SqlClient may cancel before/during RPC as InvalidOperationException or SQL error 0.
            throw new OperationCanceledException("Cancelled SQL lock wait.", exception, cancellationToken);
        }
        if (result == -1) return false;
        if (result < 0)
        {
            cancellationToken.ThrowIfCancellationRequested();
            throw new xKsef.Application.SalesInvoices.Operations.SalesInvoiceOperationConflictException("OperationLockUnavailable");
        }
        return true;
    }
}
