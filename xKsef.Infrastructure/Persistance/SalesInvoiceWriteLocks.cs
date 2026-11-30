using Microsoft.EntityFrameworkCore;
using xKsef.Application.SalesInvoices.Operations;

namespace xKsef.Infrastructure.Persistence;

internal static class SalesInvoiceWriteLocks
{
    // Shared by legacy writes, operation commands and direct aggregate deletion. No tenant-wide mutex.
    public static async Task AcquireAsync(AppDbContext db, Guid tenant, Guid invoice, CancellationToken cancellationToken)
    {
        if (!await SqlTransactionLocks.AcquireAsync(db, $"xKsef:invoice:{tenant:N}:{invoice:N}", 10000, cancellationToken))
            throw new SalesInvoiceOperationConflictException("InvoiceOperationInProgress");
        // Lock the header before EF or ordinal staging can lock any dependent row.
        await db.Database.SqlQuery<int>($"SELECT COUNT(*) AS Value FROM [SalesInvoices] WITH (UPDLOCK,ROWLOCK) WHERE [TenantId]={tenant} AND [Id]={invoice}").SingleAsync(cancellationToken);
    }
}
