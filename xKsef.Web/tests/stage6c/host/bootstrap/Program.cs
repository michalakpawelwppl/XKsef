using System.Text.Json;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using xKsef.Infrastructure.Persistence;
using xKsef.Infrastructure.ReferenceData;

if (args is [var owner, "--hold-seller-profile-lock", var resource, var gate]) { await SellerProfileLockHolder.RunAsync(owner, resource, gate); return; }
var output = Path.GetFullPath(args.Single());
Directory.CreateDirectory(output);
var proofFile = Path.Combine(output, "database-created.json");
if (File.Exists(proofFile)) throw new InvalidOperationException("Preserve previous database ownership evidence; use a fresh output directory.");
var database = "xKsef_Tests_" + Guid.NewGuid().ToString("N");
var connection = new SqlConnectionStringBuilder { DataSource = @"(LocalDB)\MSSQLLocalDB", InitialCatalog = "master", IntegratedSecurity = true, TrustServerCertificate = true };
await using (var master = new SqlConnection(connection.ConnectionString))
{
    await master.OpenAsync();
    await using var check = master.CreateCommand(); check.CommandText = "SELECT CONVERT(int,SERVERPROPERTY('IsLocalDB'))";
    if (Convert.ToInt32(await check.ExecuteScalarAsync()) != 1) throw new InvalidOperationException("LocalDB is required.");
    await using var create = master.CreateCommand(); create.CommandText = $"CREATE DATABASE [{database}]"; await create.ExecuteNonQueryAsync();
}
await File.WriteAllTextAsync(proofFile, JsonSerializer.Serialize(new { database, createdBy = "stage6c-implementation", localDbVerified = true, createdUtc = DateTimeOffset.UtcNow }));
connection.InitialCatalog = database;
await using (var db = new AppDbContext(new DbContextOptionsBuilder<AppDbContext>().UseSqlServer(connection.ConnectionString).Options))
{
    await db.Database.MigrateAsync();
    await new ReferenceCatalogPublisher(db).PublishAsync(BundledReferenceCatalog.Read());
    var migrations = (await db.Database.GetAppliedMigrationsAsync()).ToArray();
    if (migrations.Length != 26 || migrations[^1] != "20261230115702_AddTenantSellerProfiles") throw new InvalidOperationException("Expected the original 25 migrations and additive seller profile migration.");
    await File.WriteAllTextAsync(Path.Combine(output,"database-ready.json"), JsonSerializer.Serialize(new { database, migrations, syntheticOnly = true }));
}
Console.WriteLine(database);
