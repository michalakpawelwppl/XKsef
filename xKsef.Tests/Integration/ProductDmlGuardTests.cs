using Microsoft.EntityFrameworkCore;
using xKsef.Infrastructure.Persistence;

namespace xKsef.Tests.Integration;

[Collection(LocalDbIntegrationCollection.Name)]
public sealed class ProductDmlGuardTests
{
    public static IEnumerable<object[]> ProtectedCommands()
    {
        foreach(var alias in new[]{"p","pp","row","catalogPriceWithLongAlias"})
        {
            yield return [$"UPDATE [{alias}] SET Amount=99 FROM [dbo].[ProductPrices] AS [{alias}] WHERE 1=0"];
            yield return [$"DELETE [{alias}] FROM [dbo].[Products] [{alias}] WHERE 1=0"];
            yield return [$"DELETE FROM [{alias}] FROM [dbo].[ProductPrices] AS [{alias}] JOIN [Products] rootProduct ON rootProduct.Id=[{alias}].ProductId WHERE 1=0"];
        }
        yield return ["UPDATE [dbo] . [Products] SET Name=Name WHERE 1=0"];
        yield return ["UPDATE /* comment */ targetProduct SET Name=targetProduct.Name FROM Tenants AS tenantRow JOIN Products targetProduct ON targetProduct.TenantId=tenantRow.Id WHERE 1=0"];
        yield return ["DELETE targetProduct FROM Tenants AS tenantRow INNER JOIN [dbo].[Products] AS targetProduct ON targetProduct.TenantId=tenantRow.Id WHERE 1=0"];
        yield return ["UPDATE membershipLongAlias SET Role=Role FROM UserTenants AS membershipLongAlias WHERE 1=0"];
        yield return ["DELETE rightsAlias FROM TenantPermissionOverrides rightsAlias WHERE 1=0"];
        yield return ["UPDATE tenantAlias SET Name=Name FROM [dbo].[Tenants] tenantAlias WHERE 1=0"];
        yield return ["UPDATE dbo.Products SET Name=Name WHERE EXISTS(SELECT 1 FROM TaxEntities e WHERE 1=0)"];
        yield return ["UPDATE Products SET Name=Name WHERE EXISTS(SELECT 1 FROM TaxEntities AS Products WHERE 1=0)"];
        yield return ["DELETE FROM Tenants WHERE EXISTS(SELECT 1 FROM TaxEntities AS Tenants WHERE 1=0)"];
        yield return ["SELECT 1; UPDATE priceTarget SET Amount=Amount FROM ProductPrices priceTarget WHERE 1=0; SELECT 1"];
    }
    [Theory, MemberData(nameof(ProtectedCommands))]
    public async Task RawDmlResolvesProtectedTargetsIndependentlyOfAliasLength(string sql)
    {
        await using var db=new AppDbContext(new DbContextOptionsBuilder<AppDbContext>().UseSqlServer(SqlServerTestDatabase.ConnectionString).Options);
        await Assert.ThrowsAsync<InvalidOperationException>(()=>db.Database.ExecuteSqlRawAsync(sql));
    }
    [Theory, InlineData("DELETE userWithLongAlias FROM dbo.AspNetUsers userWithLongAlias WHERE 1=0"), InlineData("TRUNCATE TABLE [dbo].[AspNetUsers]")]
    public async Task RawUserDeletionRetainsMaintenanceRequirement(string sql)
    {
        await using var db=new AppDbContext(new DbContextOptionsBuilder<AppDbContext>().UseSqlServer(SqlServerTestDatabase.ConnectionString).Options);
        await Assert.ThrowsAsync<NotSupportedException>(()=>db.Database.ExecuteSqlRawAsync(sql));
    }
    [Theory]
    [InlineData("UPDATE taxEntityAlias SET Name=taxEntityAlias.Name FROM TaxEntities taxEntityAlias JOIN Tenants readOnlyTenant ON readOnlyTenant.TaxEntityId=taxEntityAlias.Id WHERE 1=0")]
    [InlineData("UPDATE TaxEntities SET Name=N'UPDATE ProductPrices SET Amount=99 FROM Products p' WHERE 1=0")]
    [InlineData("-- DELETE FROM Products\nUPDATE TaxEntities SET Name=Name WHERE 1=0 /* UPDATE Products SET Name=Name */")]
    [InlineData("UPDATE unrelated SET Name=unrelated.Name FROM TaxEntities unrelated WHERE 1=0; SELECT 1 FROM Products unrelated WHERE 1=0")]
    public async Task ReadOnlyProtectedSourcesAndSqlTextDoNotBlockUnrelatedWrites(string sql)
    {
        await using var db=new AppDbContext(new DbContextOptionsBuilder<AppDbContext>().UseSqlServer(SqlServerTestDatabase.ConnectionString).Options);
        await db.Database.ExecuteSqlRawAsync(sql);
    }
    public static IEnumerable<object[]> ScopedProtectedCommands()
    {
        foreach (var (table, field, value) in new[] { ("Products", "Name", "N'unchanged'"), ("ProductPrices", "Amount", "CONVERT(decimal(22,8),99)"), ("UserTenants", "Role", "N'User'"), ("TenantPermissionOverrides", "Permission", "N'Products.Read'"), ("Tenants", "Name", "N'unchanged'") })
        {
            yield return [$"UPDATE outerTarget SET {field}=(SELECT TOP(1) {value} FROM TaxEntities AS outerTarget) FROM dbo.{table} AS outerTarget WHERE 1=0"];
            yield return [$"UPDATE [outerTarget] SET {field}=(SELECT TOP(1) {value} FROM TaxEntities [outerTarget] WHERE EXISTS(SELECT 1 FROM TaxEntities nestedTarget)) FROM TaxEntities readOnlySource JOIN [dbo].[{table}] [outerTarget] ON 1=0 WHERE 1=0"];
        }
        yield return ["DELETE outerTarget FROM dbo.ProductPrices outerTarget WHERE EXISTS(SELECT 1 FROM TaxEntities outerTarget)"];
        yield return ["UPDATE dbo.Products SET Name=(SELECT TOP(1) Name FROM TaxEntities Products) WHERE 1=0"];
    }
    [Theory, MemberData(nameof(ScopedProtectedCommands))]
    public async Task NestedAliasBindingsCannotReplaceTheActualProtectedTarget(string sql)
    {
        await using var db = new AppDbContext(new DbContextOptionsBuilder<AppDbContext>().UseSqlServer(SqlServerTestDatabase.ConnectionString).Options);
        await Assert.ThrowsAsync<InvalidOperationException>(() => db.Database.ExecuteSqlRawAsync(sql));
    }
    [Theory, InlineData("Products"), InlineData("ProductPrices"), InlineData("UserTenants"), InlineData("TenantPermissionOverrides"), InlineData("Tenants"), InlineData("AspNetUsers")]
    public async Task OuterUnrelatedTargetMayUseAProtectedTableNameAsItsAlias(string alias)
    {
        await using var db = new AppDbContext(new DbContextOptionsBuilder<AppDbContext>().UseSqlServer(SqlServerTestDatabase.ConnectionString).Options);
        // Identifier values come exclusively from the fixed InlineData above.
        var update = $"UPDATE [{alias}] SET Name=(SELECT TOP(1) Name FROM Products [{alias}]) FROM TaxEntities [{alias}] WHERE 1=0";
        var delete = $"DELETE [{alias}] FROM TaxEntities [{alias}] WHERE 1=0 AND EXISTS(SELECT 1 FROM Products [{alias}])";
        await db.Database.ExecuteSqlRawAsync(update);
        await db.Database.ExecuteSqlRawAsync(delete);
    }
    [Theory]
    [InlineData("DELETE userTarget FROM AspNetUsers userTarget WHERE EXISTS(SELECT 1 FROM TaxEntities userTarget)")]
    [InlineData("SELECT 1; DELETE userTarget FROM AspNetUsers userTarget WHERE EXISTS(SELECT 1 FROM TaxEntities userTarget); SELECT 1")]
    public async Task ScopedUserDeletionStillRequiresMaintenance(string sql)
    {
        await using var db = new AppDbContext(new DbContextOptionsBuilder<AppDbContext>().UseSqlServer(SqlServerTestDatabase.ConnectionString).Options);
        await Assert.ThrowsAsync<NotSupportedException>(() => db.Database.ExecuteSqlRawAsync(sql));
    }
}
