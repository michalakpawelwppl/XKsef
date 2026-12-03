using System.Data.Common;
using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace xKsef.Infrastructure.Persistence;

// Defence against accidental ExecuteUpdate/Delete/raw DML in application code. Maintenance SQL has its own documented protocol.
internal sealed class AuthorizationWriteInterceptor : DbCommandInterceptor
{
    public static readonly AuthorizationWriteInterceptor Instance = new();
    private static readonly Regex Mutation = new(@"\b(?<verb>INSERT|UPDATE|DELETE|MERGE|TRUNCATE)\s+(?:(?:INTO|FROM|TABLE)\s+)?(?<target>(?:\[?\w+\]?\.)?\[?\w+\]?)", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
    private static readonly Regex From = new(@"\bFROM\s+(?<target>(?:\[?\w+\]?\.)?\[?\w+\]?)", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

    private static void Guard(DbCommand command, CommandEventData data)
    {
        if (data.Context is not AppDbContext db || data.CommandSource == CommandSource.Migrations) return;
        foreach (Match mutation in Mutation.Matches(command.CommandText))
        {
            string Table(string name) => name.Replace("[", "").Replace("]", "").Split('.').Last();
            var table = Table(mutation.Groups["target"].Value);
            // ExecuteUpdate/Delete uses an alias as its target. Resolve the first FROM, not subqueries in predicates.
            var from = From.Match(command.CommandText, mutation.Index);
            if (from.Success && (mutation.Groups["verb"].Value.Equals("UPDATE", StringComparison.OrdinalIgnoreCase) || mutation.Groups["verb"].Value.Equals("DELETE", StringComparison.OrdinalIgnoreCase)))
            {
                var source = Table(from.Groups["target"].Value);
                if (source.Equals(table, StringComparison.OrdinalIgnoreCase) && table.Length <= 2)
                {
                    var actual = From.Match(command.CommandText, from.Index + from.Length);
                    if (actual.Success) source = Table(actual.Groups["target"].Value);
                }
                if (table.Length <= 2) table = source;
            }
            if (table.Equals("AspNetUsers", StringComparison.OrdinalIgnoreCase) && mutation.Groups["verb"].Value is var verb && (verb.Equals("DELETE", StringComparison.OrdinalIgnoreCase) || verb.Equals("TRUNCATE", StringComparison.OrdinalIgnoreCase)))
                throw new NotSupportedException("User deletion with possible cross-tenant cascades requires the maintenance protocol.");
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
