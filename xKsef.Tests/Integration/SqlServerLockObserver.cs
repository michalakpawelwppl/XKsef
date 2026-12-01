using Microsoft.Data.SqlClient;

namespace xKsef.Tests.Integration;

internal static class SqlServerLockObserver
{
    public static Task<bool> InvoiceWriterAsync(string connectionString, Guid tenant, Guid invoice)
    {
        // SQL Server exposes the first 32 resource characters plus a hash. The fresh fixture tenant is unique.
        var prefix = $"xKsef:invoice:{tenant:N}:{invoice:N}"[..32];
        return ObserveAsync(connectionString, "SELECT COUNT(*) FROM sys.dm_tran_locks WHERE resource_database_id=DB_ID() AND resource_type='APPLICATION' AND request_status IN ('WAIT','CONVERT') AND request_mode='X' AND CHARINDEX(@resource,resource_description)>0", new SqlParameter("@resource", prefix));
    }
    public static Task<bool> SessionAsync(string connectionString, int session)
        => ObserveAsync(connectionString, "SELECT COUNT(*) FROM sys.dm_exec_requests WHERE database_id=DB_ID() AND session_id=@session AND wait_type LIKE 'LCK[_]M[_]%'", new SqlParameter("@session", session));

    private static async Task<bool> ObserveAsync(string connectionString, string query, SqlParameter parameter)
    {
        await SqlServerTestDatabase.VerifyAsync(connectionString);
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(10));
        await using var connection = new SqlConnection(connectionString); await connection.OpenAsync(timeout.Token);
        await using var command = connection.CreateCommand(); command.CommandText = query; command.Parameters.Add(parameter);
        try
        {
            while (true)
            {
                if (Convert.ToInt32(await command.ExecuteScalarAsync(timeout.Token)) > 0) return true;
                await Task.Delay(20, timeout.Token); // Poll a real DMV wait; elapsed time alone never passes the assertion.
            }
        }
        catch (OperationCanceledException) when (timeout.IsCancellationRequested) { return false; }
        catch (SqlException) when (timeout.IsCancellationRequested) { return false; }
    }
}
