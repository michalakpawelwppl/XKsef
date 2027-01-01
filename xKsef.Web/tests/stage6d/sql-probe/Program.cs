using System.Data.Common;
using System.Diagnostics;
using System.Text.Json;
using System.Text.RegularExpressions;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using xKsef.Contracts.SalesInvoices;
using xKsef.Infrastructure.Persistence;
using xKsef.Infrastructure.Products;
using xKsef.Infrastructure.Tenants;

if (args.Length != 1 && (args.Length != 2 || args[1] != "--seller-profile")) throw new ArgumentException("Owned evidence directory and optional seller-profile mode required.");
var owner = Path.GetFullPath(args[0]);
var root = new DirectoryInfo(AppContext.BaseDirectory);
while (root is not null && !File.Exists(Path.Combine(root.FullName, "xKsef.slnx"))) root = root.Parent;
if (root is null || !owner.StartsWith(Path.Combine(root.FullName, "artifacts", "stage6c-implementation") + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase)) throw new InvalidOperationException("Owned evidence directory required.");
using var proof = JsonDocument.Parse(await File.ReadAllTextAsync(Path.Combine(owner, "database-created.json")));
var database = proof.RootElement.GetProperty("database").GetString()!;
if (!proof.RootElement.GetProperty("localDbVerified").GetBoolean() || proof.RootElement.GetProperty("createdBy").GetString() != "stage6c-implementation" || !Regex.IsMatch(database, "^xKsef_Tests_[a-f0-9]{32}$") || File.Exists(Path.Combine(owner, "cleanup.json"))) throw new InvalidOperationException("Live owned synthetic database required.");
await using var connection = new SqlConnection(new SqlConnectionStringBuilder { DataSource = @"(LocalDB)\MSSQLLocalDB", InitialCatalog = database, IntegratedSecurity = true, TrustServerCertificate = true }.ConnectionString) { StatisticsEnabled = true };
await connection.OpenAsync();
await using (var check = connection.CreateCommand()) { check.CommandText = "SELECT CONVERT(int,SERVERPROPERTY('IsLocalDB'))"; if (Convert.ToInt32(await check.ExecuteScalarAsync()) != 1) throw new InvalidOperationException("LocalDB required."); }
var counter = new CommandCounter();
await using var db = new AppDbContext(new DbContextOptionsBuilder<AppDbContext>().UseSqlServer(connection).AddInterceptors(counter).Options);
if (args.Length == 2) { await SellerProfileMeasurements.RunAsync(owner, connection, db, counter); return; }
var tenant = await db.Set<xKsef.Domain.Products.Product>().GroupBy(p => p.TenantId).Where(g => g.Count() >= 100000).Select(g => g.Key).SingleAsync();
var actor = await db.UserTenants.Where(t => t.TenantId == tenant).OrderBy(t => t.UserId).Select(t => t.UserId).FirstAsync();
var ids = await db.Set<xKsef.Domain.Products.Product>().Where(p => p.TenantId == tenant).OrderBy(p => p.Id).Take(1000).Select(p => p.Id).ToArrayAsync();
var permissions = new TenantPermissionService(new TenantAccessService(db), new TenantPermissionOverrideReader(db), db);
var sources = new SalesInvoiceProductSources(db, permissions);
var profiles = new List<object>(); var json = new JsonSerializerOptions(JsonSerializerDefaults.Web);
foreach (var count in new[] { 1, 200, 201, 1000 }) for (var repeat = 1; repeat <= 3; repeat++)
{
    counter.Commands = 0; connection.ResetStatistics(); var clock = Stopwatch.StartNew(); var returned = 0; var bytes = 0; var batches = 0;
    foreach (var portion in ids.Take(count).Chunk(200))
    {
        var response = await sources.CompareAsync(tenant, actor, new CompareProductSourcesRequest(null, null, "EUR", portion), default);
        if (response.Items.Count != portion.Length || response.Items.Any(i => i.Status != "Active" || i.Source?.Price.Value.Currency != "EUR")) throw new InvalidOperationException("Incomplete canonical source result.");
        returned += response.Items.Count; bytes += JsonSerializer.SerializeToUtf8Bytes(response, json).Length; batches++;
    }
    clock.Stop(); var statistics = connection.RetrieveStatistics();
    if (returned != count || counter.Commands > batches * 40) throw new InvalidOperationException("Unexpected item count or unbounded EF commands.");
    profiles.Add(new { count, repeat, cache = repeat == 1 ? "First probe of size; database already used by browser (not cold OS/SQL)" : "Warm repeat", batches, returned, efCommands = counter.Commands, serverRoundtrips = statistics["ServerRoundtrips"], bytesReceived = statistics["BytesReceived"], bytesSent = statistics["BytesSent"], serializedDtoBytes = bytes, elapsedMs = clock.Elapsed.TotalMilliseconds });
}
var directory = Path.Combine(root.FullName, "artifacts", "stage6d-implementation");
await File.WriteAllTextAsync(Path.Combine(directory, "M01-sql-catalog-profiles.json"), JsonSerializer.Serialize(new { database, catalogProducts = 100000, scope = "Real service, production authorization/native locks, EF command interceptor and independent SqlClient roundtrips. No HTTP transport timing. DTO bytes are serialization, not packet bytes. No DML.", profiles }, new JsonSerializerOptions { WriteIndented = true }));
Console.WriteLine($"M01: {profiles.Count} actual SQL comparison measurements passed; no data modified.");

sealed class CommandCounter : DbCommandInterceptor
{
    public int Commands;
    public override ValueTask<InterceptionResult<DbDataReader>> ReaderExecutingAsync(DbCommand command, CommandEventData eventData, InterceptionResult<DbDataReader> result, CancellationToken cancellationToken = default) { Commands++; return ValueTask.FromResult(result); }
    public override ValueTask<InterceptionResult<object>> ScalarExecutingAsync(DbCommand command, CommandEventData eventData, InterceptionResult<object> result, CancellationToken cancellationToken = default) { Commands++; return ValueTask.FromResult(result); }
    public override ValueTask<InterceptionResult<int>> NonQueryExecutingAsync(DbCommand command, CommandEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default) { Commands++; return ValueTask.FromResult(result); }
}
