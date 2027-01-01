using System.Text.Json;
using System.Text.RegularExpressions;
using Microsoft.Data.SqlClient;

internal static class SellerProfileLockHolder
{
    public static async Task RunAsync(string directory, string resource, string gate)
    {
        var root = new DirectoryInfo(AppContext.BaseDirectory);
        while (root is not null && !File.Exists(Path.Combine(root.FullName, "XKsef.slnx"))) root = root.Parent;
        if (root is null) throw new InvalidOperationException("Repository required.");
        var owner = Path.GetFullPath(directory);
        var allowed = Path.Combine(root.FullName, "artifacts", "stage6c-implementation") + Path.DirectorySeparatorChar;
        var signal = Path.GetFullPath(gate);
        if (!owner.StartsWith(allowed, StringComparison.OrdinalIgnoreCase) || !signal.StartsWith(Path.Combine(root.FullName, "artifacts") + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase)
            || File.Exists(Path.Combine(owner, "cleanup.json")) || !Regex.IsMatch(resource, "^xKsef:(authorization|seller-profile):[a-f0-9]{32}$")) throw new InvalidOperationException("Live owned fixture and a seller profile resource required.");
        using var proof = JsonDocument.Parse(await File.ReadAllTextAsync(Path.Combine(owner, "database-created.json")));
        var database = proof.RootElement.GetProperty("database").GetString()!;
        if (!proof.RootElement.GetProperty("localDbVerified").GetBoolean() || proof.RootElement.GetProperty("createdBy").GetString() != "stage6c-implementation" || !Regex.IsMatch(database, "^xKsef_Tests_[a-f0-9]{32}$")) throw new InvalidOperationException("Owned LocalDB required.");
        await using var connection = new SqlConnection(new SqlConnectionStringBuilder { DataSource = @"(LocalDB)\MSSQLLocalDB", InitialCatalog = database, IntegratedSecurity = true, TrustServerCertificate = true }.ConnectionString);
        await connection.OpenAsync();
        await using var check = connection.CreateCommand();
        check.CommandText = "SELECT CASE WHEN DB_NAME()=@database AND CONVERT(int,SERVERPROPERTY('IsLocalDB'))=1 THEN 1 ELSE 0 END";
        check.Parameters.AddWithValue("@database", database);
        if (Convert.ToInt32(await check.ExecuteScalarAsync()) != 1) throw new InvalidOperationException("Unexpected database.");
        await using var transaction = (SqlTransaction)await connection.BeginTransactionAsync();
        await using var command = new SqlCommand("DECLARE @r int; EXEC @r=sys.sp_getapplock @Resource=@resource,@LockMode='Exclusive',@LockOwner='Transaction',@LockTimeout=1000; SELECT @r", connection, transaction);
        command.Parameters.AddWithValue("@resource", resource);
        if (Convert.ToInt32(await command.ExecuteScalarAsync()) < 0) throw new InvalidOperationException("Test barrier unavailable.");
        Directory.CreateDirectory(Path.GetDirectoryName(signal)!);
        await using (var ready = new FileStream(signal + ".ready", FileMode.CreateNew, FileAccess.Write)) await JsonSerializer.SerializeAsync(ready, new { database, resource, at = DateTimeOffset.UtcNow });
        var deadline = DateTimeOffset.UtcNow.AddSeconds(45);
        while (!File.Exists(signal + ".release") && DateTimeOffset.UtcNow < deadline) await Task.Delay(25);
        await transaction.RollbackAsync();
        if (!File.Exists(signal + ".release")) throw new TimeoutException("Test barrier release missing; owned lock rolled back.");
    }
}
