using System.Data.Common;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.DependencyInjection;
using xKsef.Contracts.Products;
using xKsef.Infrastructure.Persistence;

namespace xKsef.Tests.Integration;

public sealed partial class BrowserAuthenticationTests
{
    private sealed class ProductPostCommitFault : DbCommandInterceptor
    {
        public bool Armed, Fired, Committed;
        public Guid? WritingContext;
        public override ValueTask<InterceptionResult<DbDataReader>> ReaderExecutingAsync(DbCommand command, CommandEventData data, InterceptionResult<DbDataReader> result, CancellationToken ct = default)
        {
            if (Armed && data.CommandSource == CommandSource.SaveChanges && command.CommandText.Contains("INSERT INTO [Products]", StringComparison.Ordinal)) WritingContext = data.Context!.ContextId.InstanceId;
            if (Armed && Committed && !Fired && data.Context?.ContextId.InstanceId == WritingContext && command.CommandText.Contains("[UserTenants]", StringComparison.Ordinal))
            {
                Fired = true;
                command.CommandText = "THROW 51071, 'Synthetic permission SQL outage after product COMMIT', 1;";
                command.Parameters.Clear();
            }
            return ValueTask.FromResult(result);
        }
    }
    private sealed class ProductCommitObserver(ProductPostCommitFault fault) : DbTransactionInterceptor
    {
        public override Task TransactionCommittedAsync(DbTransaction transaction, TransactionEndEventData data, CancellationToken ct = default)
        {
            if (fault.Armed && data.Context?.ContextId.InstanceId == fault.WritingContext) fault.Committed = true;
            return Task.CompletedTask;
        }
    }
    [Theory, InlineData(false), InlineData(true)]
    public async Task ProductCreateOrCopyCanReturnRealHttp500AfterCommitAndReplayIdentically(bool copy)
    {
        var fault = new ProductPostCommitFault();
        await using var f = await Fixture.CreateAsync(fault, new ProductCommitObserver(fault));
        var (tenant, browser, _) = await NumberingScenarioAsync(f);
        try
        {
            ProductDto? source = null;
            if (copy)
            {
                using var seed = await browser.SendAsync(HttpMethod.Post, "/api/products", new ProductWriteRequest(Guid.NewGuid(), new("Source"), [new("PLN", new(12.12345678m), "Gross")]), tenantId: tenant);
                Assert.Equal(HttpStatusCode.Created, seed.StatusCode);
                source = (await seed.Content.ReadFromJsonAsync<ProductResult>())!.Current;
            }
            var input = new ProductWriteRequest(Guid.NewGuid(), new("Committed original"), [new("PLN", new(12.12345678m), "Gross"), new("EUR", new(7), "Net")], CopySourceId: source?.Id, CopySourceVersion: source?.Version);
            fault.Armed = true;
            using var failed = await browser.SendAsync(HttpMethod.Post, "/api/products", input, tenantId: tenant);
            fault.Armed = false;
            Assert.True(fault.Fired && fault.Committed);
            Assert.Equal(HttpStatusCode.InternalServerError, failed.StatusCode);
            var body = await failed.Content.ReadAsStringAsync();
            Assert.DoesNotContain("Synthetic permission SQL outage", body);
            using var problem = JsonDocument.Parse(body);
            Assert.Equal(500, problem.RootElement.GetProperty("status").GetInt32());
            Assert.True(problem.RootElement.TryGetProperty("traceId", out _));
            Assert.Contains(f.Exceptions.Captured, e => e is SqlException { Number: 51071 });
            using var read = await browser.SendAsync(HttpMethod.Get, $"/api/products/{input.ProductId}", tenantId: tenant);
            Assert.Equal(HttpStatusCode.OK, read.StatusCode);
            var committed = (await read.Content.ReadFromJsonAsync<ProductDto>())!;
            Assert.Equal(input.Data.Name, committed.Data.Name);
            Assert.Equal(input.Prices.OrderBy(x => x.Currency).Select(x => (x.Currency, x.Amount.Value, x.PriceBasis)), committed.Prices.Select(x => (x.Currency, x.Amount.Value, x.PriceBasis)));
            using var replay = await browser.SendAsync(HttpMethod.Post, "/api/products", input, tenantId: tenant);
            Assert.Equal(HttpStatusCode.OK, replay.StatusCode);
            var result = (await replay.Content.ReadFromJsonAsync<ProductResult>())!;
            Assert.True(result.Replayed);
            Assert.Equal(JsonSerializer.Serialize(committed), JsonSerializer.Serialize(result.Current));
            using var scope = f.Scope();
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            Assert.Equal(copy ? 2 : 1, await db.Set<xKsef.Domain.Products.Product>().CountAsync(x => x.TenantId == tenant));
        }
        finally { fault.Armed = false; await ClearProducts(f, tenant); }
    }
    [Theory, InlineData(false), InlineData(true)]
    public async Task ScopedRawDmlCannotChangeProductPricesOrMemberships(bool membership)
    {
        await using var f = await Fixture.CreateAsync();
        var (tenant, browser, _) = await NumberingScenarioAsync(f);
        try
        {
            using var seed = await browser.SendAsync(HttpMethod.Post, "/api/products", new ProductWriteRequest(Guid.NewGuid(), new("Protected"), [new("PLN", new(12.12345678m), "Gross")]), tenantId: tenant);
            Assert.Equal(HttpStatusCode.Created, seed.StatusCode);
            var before = (await seed.Content.ReadFromJsonAsync<ProductResult>())!.Current;
            using var scope = f.Scope();
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var role = await db.UserTenants.Where(x => x.TenantId == tenant && x.UserId == f.UserId).Select(x => x.Role).SingleAsync();
            if (membership)
                await Assert.ThrowsAsync<InvalidOperationException>(() => db.Database.ExecuteSqlInterpolatedAsync($"UPDATE memberTarget SET Role=(SELECT TOP(1) N'User' FROM TaxEntities memberTarget) FROM UserTenants memberTarget WHERE memberTarget.TenantId={tenant} AND memberTarget.UserId={f.UserId}"));
            else
                await Assert.ThrowsAsync<InvalidOperationException>(() => db.Database.ExecuteSqlInterpolatedAsync($"UPDATE priceTarget SET Amount=(SELECT TOP(1) CONVERT(decimal(22,8),99) FROM TaxEntities priceTarget) FROM ProductPrices priceTarget WHERE priceTarget.TenantId={tenant} AND priceTarget.ProductId={before.Id}"));
            Assert.Equal(role, await db.UserTenants.Where(x => x.TenantId == tenant && x.UserId == f.UserId).Select(x => x.Role).SingleAsync());
            using var get = await browser.SendAsync(HttpMethod.Get, $"/api/products/{before.Id}", tenantId: tenant);
            Assert.Equal(HttpStatusCode.OK, get.StatusCode);
            Assert.Equal(JsonSerializer.Serialize(before), JsonSerializer.Serialize((await get.Content.ReadFromJsonAsync<ProductDto>())!));
        }
        finally { await ClearProducts(f, tenant); }
    }
}
