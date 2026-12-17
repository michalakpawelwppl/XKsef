using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Data.SqlClient;
using xKsef.Application.Tenants;
using xKsef.Contracts.Products;
using xKsef.Domain.Tenants;
using xKsef.Infrastructure.Products;
using xKsef.Infrastructure.ReferenceData;
namespace xKsef.Tests.Integration;
[Collection(LocalDbIntegrationCollection.Name)]
public sealed class ProductMigrationTests
{
    private sealed class Allowed : ITenantPermissionService { public Task<bool> HasPermissionAsync(string user,Guid tenant,string permission,CancellationToken ct=default)=>Task.FromResult(true); }
    [Fact] public async Task ProductMigrationPreservesTenantAndRefusesDataLoss()
    {
        await using var owned=await SqlServerTestDatabase.CreateEmptyAsync();await using var db=owned.CreateContext();var migrator=db.GetService<IMigrator>();
        const string previous="20261213100000_AddVatPreferencesAndReferenceSnapshots";
        await migrator.MigrateAsync(previous);var tenant=new Tenant{Name="Preserved",TaxEntity=new TaxEntity{Name="Preserved",Nip="9876543210"}};db.Tenants.Add(tenant);await db.SaveChangesAsync();var id=tenant.Id;db.ChangeTracker.Clear();
        await migrator.MigrateAsync();Assert.Equal("Preserved",(await db.Tenants.AsNoTracking().SingleAsync(x=>x.Id==id)).Name);
        await migrator.MigrateAsync(previous);await migrator.MigrateAsync();
        await new ReferenceCatalogPublisher(db).PublishAsync(BundledReferenceCatalog.Read());
        var service=new ProductRepository(db,new Allowed(),TimeProvider.System);var command=new ProductWriteRequest(Guid.NewGuid(),new("P",Code:"INDEX"),[new("PLN",new(1.12345678m),"Net")]);
        var created=await service.WriteAsync(id,"test",command,true,default);Assert.Equal(1.12345678m,created.Current.Prices[0].Amount.Value);
        var error=await Assert.ThrowsAsync<SqlException>(()=>migrator.MigrateAsync(previous));Assert.Equal(51160,error.Number);Assert.Equal(24,(await db.Database.GetAppliedMigrationsAsync()).Count());
        await SqlServerTestDatabase.ExecuteAuthorizationMaintenanceAsync(db,id,$"DELETE FROM ProductPrices WHERE TenantId={id}; DELETE FROM Products WHERE TenantId={id};");db.ChangeTracker.Clear();
        await migrator.MigrateAsync(previous);Assert.Equal(23,(await db.Database.GetAppliedMigrationsAsync()).Count());Assert.Equal("Preserved",(await db.Tenants.AsNoTracking().SingleAsync(x=>x.Id==id)).Name);await migrator.MigrateAsync();Assert.False(db.Database.HasPendingModelChanges());
    }
}
