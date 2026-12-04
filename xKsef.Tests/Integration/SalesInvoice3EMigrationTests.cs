using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using xKsef.Domain.SalesInvoices;
using xKsef.Domain.SalesInvoices.Operations;
using xKsef.Domain.Tenants;
using xKsef.Infrastructure.Identity;

namespace xKsef.Tests.Integration;

[Collection(LocalDbIntegrationCollection.Name)]
public sealed class SalesInvoice3EMigrationTests
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task MigrationPreservesV1AndGuardsRollbackOfPermissionsOrNewOperations(bool permissions)
    {
        await using var database = await SqlServerTestDatabase.CreateEmptyAsync(); await using var db = database.CreateContext(); var migration = db.GetService<IMigrator>();
        await migration.MigrateAsync(); // Current EF inserts require the current columns.
        var tenant = new Tenant { Name = "3E", TaxEntity = new() { Name = "3E", Nip = Guid.NewGuid().ToString("N")[..10] } };
        var user = new ApplicationUser { Id = Guid.NewGuid().ToString(), UserName = "3e@example.test", NormalizedUserName = "3E@EXAMPLE.TEST" }; db.AddRange(tenant, user); await db.SaveChangesAsync();
        db.UserTenants.Add(new() { UserId = user.Id, TenantId = tenant.Id, Role = "Admin" }); await db.SaveChangesAsync();
        var invoice = SalesInvoice.Create(tenant.Id, new(), user.Id, DateTimeOffset.UtcNow, new()); db.Add(invoice); await db.SaveChangesAsync();
        var original = new SalesInvoiceOperation(tenant.Id, Guid.NewGuid(), invoice.Id, SalesInvoiceOperationKind.Create, user.Id, user.UserName, "sales-invoice/v1", new byte[32], DateTimeOffset.UtcNow);
        original.Record(invoice, null, true, "Created", DateTimeOffset.UtcNow); db.Add(original); await db.SaveChangesAsync(); var rowVersion = original.RowVersion.ToArray(); var version = invoice.RowVersion.ToArray();
        await migration.MigrateAsync("20261130064905_AddSalesInvoiceOperations");
        await db.Database.MigrateAsync(); Assert.False(db.Database.HasPendingModelChanges());
        Assert.Equal(version, await db.SalesInvoices.Where(x => x.Id == invoice.Id).Select(x => x.RowVersion).SingleAsync());
        Assert.Equal(rowVersion, await db.Set<SalesInvoiceOperation>().Where(x => x.OperationId == original.OperationId).Select(x => x.RowVersion).SingleAsync());
        await migration.MigrateAsync("20261130064905_AddSalesInvoiceOperations"); await db.Database.MigrateAsync();
        // Check the 3E guard on its own schema, before an independently committed 4A Down.
        await migration.MigrateAsync("20261201063612_AddSalesInvoicePermissionsAndCommands");
        if (permissions) db.Add(new TenantPermissionOverride { TenantId = tenant.Id, UserId = user.Id, Permission = "SalesInvoices.Read", Value = TenantPermissionOverrideValue.Deny, UpdatedBy = user.Id, UpdatedAt = DateTimeOffset.UtcNow });
        else
        {
            var combined = new SalesInvoiceOperation(tenant.Id, Guid.NewGuid(), invoice.Id, SalesInvoiceOperationKind.CreateAndApprove, user.Id, user.UserName, "sales-invoice/v2", new byte[32], DateTimeOffset.UtcNow);
            combined.Record(invoice, null, true, "Approved", DateTimeOffset.UtcNow); db.Add(combined);
        }
        await db.SaveChangesAsync();
        var applied = (await db.Database.GetAppliedMigrationsAsync()).ToArray();
        var error = await Assert.ThrowsAsync<SqlException>(() => migration.MigrateAsync("20261130064905_AddSalesInvoiceOperations")); Assert.Equal(51035, error.Number);
        Assert.Equal(applied, await db.Database.GetAppliedMigrationsAsync());
        if (permissions) Assert.Equal(TenantPermissionOverrideValue.Deny, (await db.Set<TenantPermissionOverride>().SingleAsync()).Value);
        else Assert.Equal(2, await db.Set<SalesInvoiceOperation>().CountAsync());
        Assert.Equal(rowVersion, await db.Set<SalesInvoiceOperation>().Where(x => x.OperationId == original.OperationId).Select(x => x.RowVersion).SingleAsync());
    }
}
