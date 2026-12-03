using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using xKsef.Infrastructure.Identity;
using xKsef.Infrastructure.Persistence;

namespace xKsef.Tests.Integration;

internal static class TestAuthorizationWrites
{
    public static async Task<int> UpdateAsync<T>(AppDbContext db, IQueryable<T> query, Action<T> change) where T : class
    {
        var rows = await query.AsTracking().ToArrayAsync();
        foreach (var row in rows) change(row);
        await db.SaveChangesAsync(); return rows.Length;
    }

    public static async Task<int> DeleteAsync<T>(AppDbContext db, IQueryable<T> query) where T : class
    {
        var rows = await query.AsTracking().ToArrayAsync();
        db.RemoveRange(rows); await db.SaveChangesAsync(); return rows.Length;
    }

    // Test-only maintenance of disposable databases. No application context bypass or production escape hatch.
    public static async Task<int> DeleteUsersAsync(AppDbContext db, IQueryable<ApplicationUser> query)
    {
        var ids = await query.Select(x => x.Id).ToArrayAsync();
        var connectionString = db.Database.GetConnectionString()!;
        await SqlServerTestDatabase.VerifyAsync(connectionString);
        await using var connection = new SqlConnection(connectionString); await connection.OpenAsync();
        await using var transaction = (SqlTransaction)await connection.BeginTransactionAsync();
        var tenants = await db.UserTenants.AsNoTracking().Where(x => ids.Contains(x.UserId)).Select(x => x.TenantId).Distinct().ToArrayAsync();
        foreach (var tenant in TenantAuthorizationTransactions.OrderIds(tenants))
        {
            await using var gate = new SqlCommand("DECLARE @r int; EXEC @r=sys.sp_getapplock @Resource=@resource,@LockMode='Exclusive',@LockOwner='Transaction',@LockTimeout=10000; IF @r<0 THROW 51000,'Test maintenance lock failed',1;", connection, transaction);
            gate.Parameters.AddWithValue("@resource", TenantAuthorizationTransactions.Resource(tenant)); await gate.ExecuteNonQueryAsync();
        }
        var count = 0;
        foreach (var id in ids)
        {
            await using var command = new SqlCommand("DELETE FROM [AspNetUsers] WHERE [Id]=@id", connection, transaction);
            command.Parameters.AddWithValue("@id", id); count += await command.ExecuteNonQueryAsync();
        }
        await transaction.CommitAsync(); return count;
    }
}
