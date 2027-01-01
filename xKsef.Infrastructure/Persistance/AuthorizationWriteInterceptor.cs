using System.Data.Common;
using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace xKsef.Infrastructure.Persistence;

// Defence against accidental ExecuteUpdate/Delete/raw DML in application code. Maintenance SQL has its own documented protocol.
internal sealed class AuthorizationWriteInterceptor : DbCommandInterceptor
{
    public static readonly AuthorizationWriteInterceptor Instance = new();
    private static readonly Regex Mutation = new(@"\b(?<verb>INSERT|UPDATE|DELETE|MERGE|TRUNCATE)\s+(?:(?:INTO|FROM|TABLE)\s+)?(?<target>(?:\[?\w+\]?\s*\.\s*){0,2}\[?\w+\]?)", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
    private static readonly Regex Source = new(@"\b(?:FROM|JOIN)\s+(?<table>(?:\[?\w+\]?\s*\.\s*){0,2}\[?\w+\]?)(?:\s+(?:AS\s+)?(?<alias>(?!(?:AS|FROM|JOIN|INNER|LEFT|RIGHT|FULL|CROSS|ON|WHERE|WITH|SET|OUTPUT|ORDER|GROUP|OPTION|UNION)\b)\[?\w+\]?))?", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
    private static readonly Regex SqlText = new(@"--[^\r\n]*|/\*[\s\S]*?\*/|N?'(?:''|[^'])*'", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

    private static void Guard(DbCommand command, CommandEventData data)
    {
        if (data.Context is not AppDbContext db || data.CommandSource == CommandSource.Migrations) return;
        // Resolve FROM/JOIN aliases in the DML's own query scope. Scalar subqueries have their own bindings.
        // Supported shapes are static table targets and UPDATE/DELETE aliases, not CTE/derived targets or dynamic SQL.
        var sql = SqlText.Replace(command.CommandText, match => new string(' ', match.Length));
        // A seller-profile CTE target is deliberately rejected rather than inferred as an unrelated alias.
        // This bounded refusal is not a general SQL parser and does not broaden legacy source support.
        if (Regex.IsMatch(sql, @"(?:^|;)\s*WITH\b", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)
            && Regex.IsMatch(sql, @"\bTenantSellerProfiles\b", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant) && Mutation.IsMatch(sql))
            throw new InvalidOperationException("Seller profile CTE mutations are not supported; use tracked protected aggregate writes.");
        var depths = new int[sql.Length];
        var depth = 0;
        for (var i = 0; i < sql.Length; i++)
        {
            if (sql[i] == ')') depth--;
            depths[i] = depth;
            if (sql[i] == '(') depth++;
        }
        foreach (Match mutation in Mutation.Matches(sql))
        {
            string Table(string name) => name.Replace("[", "").Replace("]", "").Split('.').Last().Trim();
            var table = Table(mutation.Groups["target"].Value);
            // An unqualified target can be an alias even when it happens to be named Products/Tenants/etc.
            // A schema-qualified target is a table name and cannot be rebound as an alias.
            if (!mutation.Groups["target"].Value.Contains('.') && (mutation.Groups["verb"].Value.Equals("UPDATE", StringComparison.OrdinalIgnoreCase) || mutation.Groups["verb"].Value.Equals("DELETE", StringComparison.OrdinalIgnoreCase)))
            {
                var end = sql.IndexOf(';', mutation.Index);
                var statement = sql[mutation.Index..(end < 0 ? sql.Length : end)].ToCharArray();
                for (var i = 0; i < statement.Length; i++)
                    if (depths[mutation.Index + i] != depths[mutation.Index]) statement[i] = ' ';
                foreach (Match source in Source.Matches(new string(statement)))
                {
                    if (source.Groups["alias"].Success && Table(source.Groups["alias"].Value).Equals(table, StringComparison.OrdinalIgnoreCase))
                    {
                        table = Table(source.Groups["table"].Value);
                        break;
                    }
                }
            }
            if (table.Equals("AspNetUsers", StringComparison.OrdinalIgnoreCase) && mutation.Groups["verb"].Value is var verb && (verb.Equals("DELETE", StringComparison.OrdinalIgnoreCase) || verb.Equals("TRUNCATE", StringComparison.OrdinalIgnoreCase)))
                throw new NotSupportedException("User deletion with possible cross-tenant cascades requires the maintenance protocol.");
            if (new[] { "TenantSellerProfiles", "Products", "ProductPrices" }.Contains(table, StringComparer.OrdinalIgnoreCase) && !(db.WritingProtectedAuthorization && data.CommandSource == CommandSource.SaveChanges)) throw new InvalidOperationException("Source DML must use tracked protected aggregate writes.");
            if (table.Equals("SalesInvoiceLines", StringComparison.OrdinalIgnoreCase) && Regex.IsMatch(sql[mutation.Index..], @"\b(SourceProductId|ProductSourceSnapshot)\b", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)
                && !(db.WritingProtectedAuthorization && data.CommandSource == CommandSource.SaveChanges)) throw new InvalidOperationException("Product source metadata requires prepared tracked writes.");
            if (new[] { "UserTenants", "TenantPermissionOverrides", "Tenants" }.Contains(table, StringComparer.OrdinalIgnoreCase) && !(db.WritingProtectedAuthorization && data.CommandSource == CommandSource.SaveChanges))
                throw new InvalidOperationException("Authorization DML must use tracked SaveChanges in a protected authorization transaction. ExecuteUpdate/Delete and raw authorization DML are not supported.");
        }
    }

    public override InterceptionResult<int> NonQueryExecuting(DbCommand command, CommandEventData eventData, InterceptionResult<int> result) { Guard(command, eventData); return result; }
    public override InterceptionResult<DbDataReader> ReaderExecuting(DbCommand command, CommandEventData eventData, InterceptionResult<DbDataReader> result) { Guard(command, eventData); return result; }
    public override InterceptionResult<object> ScalarExecuting(DbCommand command, CommandEventData eventData, InterceptionResult<object> result) { Guard(command, eventData); return result; }
    public override ValueTask<InterceptionResult<int>> NonQueryExecutingAsync(DbCommand command, CommandEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default) { Guard(command, eventData); return ValueTask.FromResult(result); }
    public override ValueTask<InterceptionResult<DbDataReader>> ReaderExecutingAsync(DbCommand command, CommandEventData eventData, InterceptionResult<DbDataReader> result, CancellationToken cancellationToken = default) { Guard(command, eventData); return ValueTask.FromResult(result); }
    public override ValueTask<InterceptionResult<object>> ScalarExecutingAsync(DbCommand command, CommandEventData eventData, InterceptionResult<object> result, CancellationToken cancellationToken = default) { Guard(command, eventData); return ValueTask.FromResult(result); }
}
