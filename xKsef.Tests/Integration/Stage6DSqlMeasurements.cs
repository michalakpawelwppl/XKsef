using System.Diagnostics;
using System.Text.Json;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using xKsef.Contracts.SalesInvoices;
using xKsef.Infrastructure.Persistence;
using xKsef.Infrastructure.Products;

namespace xKsef.Tests.Integration;

public sealed partial class BrowserAuthenticationTests
{
    [Theory] [InlineData(1)] [InlineData(200)]
    public async Task Stage6DComparisonMeasuresBoundedRealSqlProtocolRounds(int count)
    {
        await using var f = await Fixture.CreateAsync(); var (tenant, browser, _) = await NumberingScenarioAsync(f);
        for (var index = 0; index < count; index++) await Product6B(browser, tenant, $"SQL cost {index}");
        string connectionString; Guid[] ids;
        using (var scope = f.Scope())
        {
            var seed = scope.ServiceProvider.GetRequiredService<AppDbContext>(); connectionString = seed.Database.GetConnectionString()!;
            ids = await seed.Set<xKsef.Domain.Products.Product>().Where(p => p.TenantId == tenant).Select(p => p.Id).ToArrayAsync();
        }
        Assert.Equal(count, ids.Length);
        await using var connection = new SqlConnection(connectionString) { StatisticsEnabled = true }; await connection.OpenAsync();
        await using var db = new AppDbContext(new DbContextOptionsBuilder<AppDbContext>().UseSqlServer(connection).Options);
        var service = new SalesInvoiceProductSources(db, C1Permissions(db)); connection.ResetStatistics(); var clock = Stopwatch.StartNew();
        var response = await service.CompareAsync(tenant, f.UserId, new(null, null, "PLN", ids), default); clock.Stop(); var statistics = connection.RetrieveStatistics();
        Assert.Equal(count, response.Items.Count); Assert.All(response.Items, item => { Assert.Equal("Active", item.Status); Assert.True(item.Source!.Price.Value.HasEntry); });
        var rounds = Convert.ToInt64(statistics["ServerRoundtrips"]); Assert.InRange(rounds, 1, 100);
        var root = new DirectoryInfo(AppContext.BaseDirectory); while (root is not null && !File.Exists(Path.Combine(root.FullName, "xKsef.slnx"))) root = root.Parent;
        Assert.NotNull(root); var directory = Path.Combine(root.FullName, "artifacts", "stage6d-implementation"); Directory.CreateDirectory(directory);
        await File.WriteAllTextAsync(Path.Combine(directory, $"M01-sql-{count}.json"), JsonSerializer.Serialize(new { count, elapsedMs = clock.Elapsed.TotalMilliseconds, serverRoundtrips = rounds, bytesReceived = statistics["BytesReceived"], bytesSent = statistics["BytesSent"], scope = "Real SqlClient protocol including authorization and native locks, synthetic fixture of 1/200 products; separate browser catalog measurement covers 100000." }));
    }
}
