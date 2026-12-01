using System.Data.Common;
using System.Net;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.DependencyInjection;
using xKsef.Application.InvoiceNumbering;
using xKsef.Application.SalesInvoices;

namespace xKsef.Tests.Integration;

public sealed partial class BrowserAuthenticationTests
{
    private readonly Xunit.Abstractions.ITestOutputHelper _auditOutput;
    public BrowserAuthenticationTests(Xunit.Abstractions.ITestOutputHelper output) => _auditOutput = output;

    [Fact]
    public async Task SalesInvoice3EQueryMeasurementsUseTheSameInvoiceAndControlledSqlContext()
    {
        await using var f = await Fixture.CreateAsync(); var (tenant, browser, series) = await NumberingScenarioAsync(f);
        var invoice = await CreateSalesAsync(browser, tenant, IssuanceDraft() with { NumberSeriesId = series.Id });
        f.SalesSql.Reset();
        using (var list = await browser.SendAsync(HttpMethod.Get, "/api/sales-invoices?page=1&pageSize=50", tenantId: tenant)) Assert.Equal(HttpStatusCode.OK, list.StatusCode);
        _auditOutput.WriteLine($"EF SQL list: {f.SalesSql.Commands.Count}");
        f.SalesSql.Reset();
        using (var details = await browser.SendAsync(HttpMethod.Get, $"/api/sales-invoices/{invoice.Id}", tenantId: tenant)) Assert.Equal(HttpStatusCode.OK, details.StatusCode);
        _auditOutput.WriteLine($"EF SQL details: {f.SalesSql.Commands.Count}");
        using var scope = f.Scope(); var provider = scope.ServiceProvider;
        var image = await provider.GetRequiredService<ISalesInvoiceService>().GetAsync(tenant, invoice.Id, f.UserId);
        f.SalesSql.Reset();
        var dto = await provider.GetRequiredService<SalesInvoiceReadService>().ToDtoAsync(image!, f.UserId);
        Assert.True(dto.AllowedActions!.Single(x => x.Action == "approve").Allowed);
        _auditOutput.WriteLine($"EF SQL allowedActions/DTO: {f.SalesSql.Commands.Count}");
        f.SalesSql.Reset();
        Assert.True(await provider.GetRequiredService<IInvoiceNumberSeriesRepository>().IsActiveAsync(tenant, series.Id, default));
        _auditOutput.WriteLine($"EF SQL active series: {f.SalesSql.Commands.Count}");
        Assert.Single(f.SalesSql.Commands);
        Assert.DoesNotContain("History", f.SalesSql.Commands.Single(), StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("InvoiceNumberSeriesDefaults", f.SalesSql.Commands.Single(), StringComparison.OrdinalIgnoreCase);
        f.SalesSql.Enabled = false;
    }

    private sealed class SalesInvoiceSqlProbe : DbCommandInterceptor
    {
        public System.Collections.Concurrent.ConcurrentQueue<string> Commands { get; } = new();
        public bool Enabled { get; set; }
        public Action<DbCommand>? BeforeCommand { get; set; }
        public void Reset() { Commands.Clear(); Enabled = true; }
        private void Capture(DbCommand command) { BeforeCommand?.Invoke(command); if (Enabled) Commands.Enqueue(command.CommandText); }
        public override ValueTask<InterceptionResult<DbDataReader>> ReaderExecutingAsync(DbCommand command, CommandEventData eventData, InterceptionResult<DbDataReader> result, CancellationToken cancellationToken = default)
        { Capture(command); return ValueTask.FromResult(result); }
        public override ValueTask<InterceptionResult<int>> NonQueryExecutingAsync(DbCommand command, CommandEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default)
        { Capture(command); return ValueTask.FromResult(result); }
        public override ValueTask<InterceptionResult<object>> ScalarExecutingAsync(DbCommand command, CommandEventData eventData, InterceptionResult<object> result, CancellationToken cancellationToken = default)
        { Capture(command); return ValueTask.FromResult(result); }
    }
}
