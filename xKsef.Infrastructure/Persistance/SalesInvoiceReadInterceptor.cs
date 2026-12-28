using System.Data.Common;
using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace xKsef.Infrastructure.Persistence;

// EF's FromSql over a table-split entity generates additional unhinted self joins for owned values.
// Keep LINQ materialization (one table access) and hint only these explicitly tagged aggregate reads.
internal sealed class SalesInvoiceReadInterceptor : DbCommandInterceptor
{
    internal static readonly SalesInvoiceReadInterceptor Instance = new();
    private static void Hint(DbCommand command)
    {
        foreach (var (table, suffix) in new[] { ("SalesInvoiceLines", "Ordinal"), ("SalesInvoiceParticipants", "Ordinal"), ("SalesInvoiceTaxSummaries", "TaxCode") })
        {
            if (!command.CommandText.StartsWith($"-- xKsef:OPT1:{table}", StringComparison.Ordinal)) continue;
            var pattern = $@"FROM \[{table}\] AS \[[^\]]+\]";
            if (Regex.Matches(command.CommandText, pattern).Count != 1) throw new InvalidOperationException("Unsupported protected invoice SELECT shape.");
            // A seek can still acquire shared data-page locks for a large lookup.
            // After independent writes those pages can carry both documents' IX locks.
            command.CommandText = Regex.Replace(command.CommandText, pattern, match => match.Value + $" WITH(FORCESEEK(IX_{table}_TenantId_SalesInvoiceId_{suffix}(TenantId,SalesInvoiceId)),ROWLOCK)");
        }
    }
    public override InterceptionResult<DbDataReader> ReaderExecuting(DbCommand command, CommandEventData eventData, InterceptionResult<DbDataReader> result) { Hint(command); return result; }
    public override ValueTask<InterceptionResult<DbDataReader>> ReaderExecutingAsync(DbCommand command, CommandEventData eventData, InterceptionResult<DbDataReader> result, CancellationToken cancellationToken = default) { Hint(command); return ValueTask.FromResult(result); }
}
