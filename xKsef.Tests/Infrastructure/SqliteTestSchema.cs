using System.Data;
using System.Text.Json;
using System.Text.RegularExpressions;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using xKsef.Infrastructure.Persistence;

namespace xKsef.Tests.Infrastructure;

internal static class SqliteTestSchema
{
    internal static async Task CreateAsync(AppDbContext context, SqliteConnection connection)
    {
        if (!context.Database.IsSqlite() || !ReferenceEquals(context.Database.GetDbConnection(), connection)
            || new SqliteConnectionStringBuilder(connection.ConnectionString).DataSource != ":memory:" || connection.State != ConnectionState.Open)
            throw new InvalidOperationException("The SQLite fixture requires its own open in-memory connection.");

        connection.CreateCollation("Latin1_General_100_CI_AS_SC", (left, right) => string.Compare(left, right, StringComparison.OrdinalIgnoreCase));
        connection.CreateCollation("Latin1_General_100_BIN2", (left, right) => string.Compare(left, right, StringComparison.Ordinal));
        connection.CreateFunction<byte[]?, int?>("DATALENGTH", value => value?.Length, isDeterministic: true);
        connection.CreateFunction<string?, int?>("LEN", value => value?.TrimEnd(' ').Length, isDeterministic: true);
        connection.CreateFunction<string?, int?>("ISJSON", IsJson, isDeterministic: true);
        connection.CreateFunction<string?, string?, string?>("JSON_VALUE", JsonValue, isDeterministic: true);
        connection.CreateFunction<string?, string?, string?>("TRY_CONVERT", TryConvert, isDeterministic: true);

        // Preserve every table, index, FK and CHECK. Adapt only SQL Server-specific SQLite syntax.
        var schema = AdaptCheckSql(context.Database.GenerateCreateScript()).Replace("varbinary(max)", "BLOB", StringComparison.Ordinal).Replace("nvarchar(max)", "TEXT", StringComparison.Ordinal);
        schema = Regex.Replace(schema, @"(\bDEFAULT\s*\(?\s*)N(?=')", "$1", RegexOptions.CultureInvariant);
        await using var command = connection.CreateCommand();
        command.CommandText = "PRAGMA foreign_keys = ON;\n" + schema;
        // A generated DDL script is literal SQL, not an EF composite-format string. JSON braces must survive intact.
        await command.ExecuteNonQueryAsync();
    }

    // SQLite treats SQL Server's unquoted type argument as a column. Preserve the CHECK,
    // quoting only the type token so the local scalar function can evaluate it.
    internal static string AdaptCheckSql(string sql) => sql.Replace("TRY_CONVERT(uniqueidentifier,", "TRY_CONVERT('uniqueidentifier',", StringComparison.Ordinal)
        .Replace("LEFT(LTRIM([Data]),1)", "substr(ltrim([Data]),1,1)", StringComparison.Ordinal);

    private static string? JsonValue(string? value, string? path)
    {
        if (value is null || path is null) return null;
        if (!Regex.IsMatch(path, @"\A\$\.[A-Za-z_][A-Za-z0-9_]*\z")) throw new NotSupportedException("Unsupported JSON path in the isolated fixture.");
        using var document = JsonDocument.Parse(value);
        if (document.RootElement.ValueKind != JsonValueKind.Object || !document.RootElement.TryGetProperty(path[2..], out var property)) return null;
        var result = property.ValueKind switch
        {
            JsonValueKind.String => property.GetString(), JsonValueKind.Number or JsonValueKind.True or JsonValueKind.False => property.GetRawText(), _ => null
        };
        return result?.Length > 4000 ? null : result;
    }

    private static string? TryConvert(string? type, string? value)
    {
        if (type != "uniqueidentifier") throw new NotSupportedException("Unsupported conversion in the isolated fixture.");
        // Current history writes canonical D-format GUIDs. Do not silently emulate other SQL conversions.
        return Guid.TryParseExact(value, "D", out var id) ? id.ToString("D").ToUpperInvariant() : null;
    }

    private static int? IsJson(string? value)
    {
        if (value is null) return null;
        try
        {
            using var json = JsonDocument.Parse(value, new JsonDocumentOptions { MaxDepth = int.MaxValue });
            // SQL Server's one-argument ISJSON accepts objects/arrays, not scalar JSON values.
            return json.RootElement.ValueKind is JsonValueKind.Object or JsonValueKind.Array ? 1 : 0;
        }
        catch (JsonException) { return 0; }
    }
}
