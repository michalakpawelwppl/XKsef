using Microsoft.Data.SqlClient;
using xKsef.Infrastructure.Persistence;

namespace xKsef.DevelopmentTools;

internal static class SalesInvoiceMigrationInspection
{
    public static async Task<int> RunAsync(string[] args)
    {
        if (args.Length != 3)
        {
            Console.Error.WriteLine("Usage: --sales-invoice-preflight <expected-server> <expected-database>; connection supplied only through XKSEF_MIGRATION_CONNECTION.");
            return 2;
        }
        try
        {
            var configured = Environment.GetEnvironmentVariable("XKSEF_MIGRATION_CONNECTION") ?? throw new InvalidOperationException();
            var target = new SqlConnectionStringBuilder(configured);
            if (!string.Equals(target.DataSource, args[1], StringComparison.OrdinalIgnoreCase) || !string.Equals(target.InitialCatalog, args[2], StringComparison.OrdinalIgnoreCase)) throw new InvalidOperationException();
            await using var connection = new SqlConnection(configured); await connection.OpenAsync();
            using var identity = connection.CreateCommand(); identity.CommandText = "SELECT DB_NAME()";
            if (!string.Equals((string?)await identity.ExecuteScalarAsync(), args[2], StringComparison.OrdinalIgnoreCase)) throw new InvalidOperationException();
            var issues = await SalesInvoiceLegacyPreflightV1.InspectAsync(connection);
            Console.WriteLine("Target database identity verified. Read-only inspection; no migration or data modification performed.");
            Console.WriteLine("TenantId\tInvoiceId\tLegacyStatus\tReason");
            foreach (var issue in issues) Console.WriteLine($"{issue.TenantId}\t{issue.InvoiceId}\t{issue.LegacyStatus}\t{issue.Reason}");
            Console.WriteLine($"Issues: {issues.Count}"); return issues.Count == 0 ? 0 : 1;
        }
        catch (Exception exception)
        {
            Console.Error.WriteLine(exception is SqlException sql ? $"Preflight failed (SQL error {sql.Number}); no changes made. Requires the previous schema with the legacy Status column." : "Preflight failed: explicit target identity and connection must match; no changes made.");
            return 2;
        }
    }
}
