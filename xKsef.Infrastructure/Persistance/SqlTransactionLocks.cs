using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace xKsef.Infrastructure.Persistence;

internal static class SqlTransactionLocks
{
    public static async Task<bool> AcquireAsync(AppDbContext db, string resource, int timeout, CancellationToken cancellationToken)
    {
        var transaction = db.Database.CurrentTransaction ?? throw new InvalidOperationException("Blokada wymaga transakcji SQL.");
        await using var command = db.Database.GetDbConnection().CreateCommand(); command.Transaction = transaction.GetDbTransaction();
        command.CommandText = "DECLARE @result int; EXEC @result=sys.sp_getapplock @Resource=@resource,@LockMode='Exclusive',@LockOwner='Transaction',@LockTimeout=@timeout; SELECT @result;";
        command.Parameters.Add(new SqlParameter("@resource", resource)); command.Parameters.Add(new SqlParameter("@timeout", timeout));
        int result;
        try { result = Convert.ToInt32(await command.ExecuteScalarAsync(cancellationToken)); }
        catch (SqlException exception) when (cancellationToken.IsCancellationRequested)
        {
            // SqlClient can report cancellation of sp_getapplock as SQL error 0 instead of TaskCanceledException.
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
