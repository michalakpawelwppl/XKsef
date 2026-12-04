using System.Net;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using xKsef.Contracts.SalesInvoices;
using xKsef.Infrastructure.Persistence;
using xKsef.Domain.SalesInvoices;
using xKsef.Application.SalesInvoices.Snapshots;
namespace xKsef.Tests.Integration;
public sealed partial class BrowserAuthenticationTests
{
    [Theory]
    [InlineData(false)][InlineData(true)]
    public async Task Stage4BAAuditCorrectionsSurviveSqlApprovalAndSnapshot(bool discountCase)
    {
        await using var f = await Fixture.CreateAsync(); var (tenant,browser,series) = await NumberingScenarioAsync(f);
        decimal net = discountCase ? 13869813165837.85m : 12345692243972.58m;
        decimal vat = discountCase ? 3190057028142.71m : 2839509216113.69m;
        decimal gross = discountCase ? 17059870193980.56m : 15185201460086.27m;
        var template = IssuanceDraft();
        var line = template.Lines[0] with { Quantity = new(discountCase ? 1.123456m : 1.000001m), UnitPrice = new(discountCase ? 12345678901234.12345678m : 12345679898292.68300813m), PriceBasis = 0, TaxCode = "23", Discount = discountCase ? new(0,new(.0001m)) : null };
        var source = template with { NumberSeriesId = series.Id, VatMethod = discountCase ? 0 : 3, Lines = [line] };
        void Check(SalesInvoiceDto document)
        {
            Assert.True(document.CalculationComplete); Assert.Empty(document.CalculationIssues!);
            Assert.Equal(net,document.Totals.Net!.Value.Value); Assert.Equal(vat,document.Totals.Vat!.Value.Value); Assert.Equal(gross,document.Totals.Gross!.Value.Value);
            var money = Assert.Single(document.LineResults);
            Assert.Equal(net,money.Net!.Value.Value); Assert.Equal(vat,money.Vat!.Value.Value); Assert.Equal(gross,money.Gross!.Value.Value);
            Assert.Equal(line.Quantity,document.Draft.Lines[0].Quantity); Assert.Equal(line.UnitPrice,document.Draft.Lines[0].UnitPrice); Assert.Equal(line.Discount,document.Draft.Lines[0].Discount);
        }
        var created = await CreateSalesAsync(browser,tenant,source); Check(created);
        using var get = await browser.SendAsync(HttpMethod.Get,$"/api/sales-invoices/{created.Id}",tenantId:tenant);
        var saved = (await ReadSalesDocumentAsync(get.Content))!; Check(saved);
        using (var scope = f.Scope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var sql = await db.SalesInvoices.AsNoTracking().Include(x=>x.Lines).SingleAsync(x=>x.TenantId==tenant&&x.Id==saved.Id);
            Assert.Equal(net,sql.NetAmount); Assert.Equal(vat,sql.VatAmount); Assert.Equal(gross,sql.GrossAmount);
            var storedLine = Assert.Single(sql.Lines);
            Assert.Equal(net,storedLine.NetAmount); Assert.Equal(vat,storedLine.VatAmount); Assert.Equal(gross,storedLine.GrossAmount);
        }
        var request = new ApproveSalesInvoiceRequest(saved.Version,saved.Revision,Guid.NewGuid());
        using var response = await browser.SendAsync(HttpMethod.Post,$"/api/sales-invoices/{saved.Id}/approve",request,tenantId:tenant);
        Assert.True(response.IsSuccessStatusCode,await response.Content.ReadAsStringAsync()); var approved = (await ReadSalesDocumentAsync(response.Content))!; Check(approved); Assert.Equal(1,approved.DocumentStatus);
        using var replay = await browser.SendAsync(HttpMethod.Post,$"/api/sales-invoices/{saved.Id}/approve",request,tenantId:tenant);
        Assert.True(replay.IsSuccessStatusCode,await replay.Content.ReadAsStringAsync()); Check((await ReadSalesDocumentAsync(replay.Content))!);
        using (var scope = f.Scope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var approval = await db.Set<SalesInvoiceApproval>().AsNoTracking().SingleAsync(x=>x.TenantId==tenant&&x.SalesInvoiceId==saved.Id);
            var snapshot = scope.ServiceProvider.GetRequiredService<ISalesInvoiceApprovalSnapshotReader>().Read(approval);
            Assert.Equal("sales-v3-4ba",snapshot.CalculatorVersion); Assert.True(snapshot.Calculations!.IsComplete);
            Assert.Equal(net,snapshot.Calculations.Totals!.Net!.Value.Value); Assert.Equal(vat,snapshot.Calculations.Totals.Vat!.Value.Value); Assert.Equal(gross,snapshot.Calculations.Totals.Gross!.Value.Value);
            var money = Assert.Single(snapshot.Calculations.Lines!);
            Assert.Equal(net,money.Net!.Value.Value); Assert.Equal(vat,money.Vat!.Value.Value); Assert.Equal(gross,money.Gross!.Value.Value);
            Assert.Equal(discountCase?13869827.03566488340226023168m:0m,money.LineDiscount!.Value.Value);
            using var reread = await browser.SendAsync(HttpMethod.Get,$"/api/sales-invoices/{saved.Id}",tenantId:tenant); Check((await ReadSalesDocumentAsync(reread.Content))!);
            Assert.Equal(approval.SnapshotJson,await db.Set<SalesInvoiceApproval>().Where(x=>x.Id==approval.Id).Select(x=>x.SnapshotJson).SingleAsync());
        }
    }

    [Theory]
    [InlineData(0)][InlineData(1)][InlineData(2)][InlineData(3)]
    public async Task Stage4BAPartialDraftUnitDiscountRoundTripsAndRecovers(int method)
    {
        await using var f=await Fixture.CreateAsync();var(tenant,browser,series)=await NumberingScenarioAsync(f);
        var source=IssuanceDraft() with{NumberSeriesId=series.Id,VatMethod=method,Lines=[new(){Id=Guid.NewGuid(),Description="A",Unit="szt.",Quantity=new(3),UnitPrice=new(10),Discount=new(2,new(1))},new(){Id=Guid.NewGuid(),Description="B",Unit="szt.",Quantity=new(1),UnitPrice=null}]};
        var created=await CreateSalesAsync(browser,tenant,source);
        using var get=await browser.SendAsync(HttpMethod.Get,$"/api/sales-invoices/{created.Id}",tenantId:tenant);var saved=(await ReadSalesDocumentAsync(get.Content))!;
        Assert.False(saved.CalculationComplete);Assert.Null(saved.Totals.Gross);Assert.Equal(27m,saved.LineResults.Single(x=>x.Id==source.Lines[0].Id).Net!.Value.Value);Assert.Null(saved.LineResults.Single(x=>x.Id==source.Lines[1].Id).Net);
        using var denied=await browser.SendAsync(HttpMethod.Post,$"/api/sales-invoices/{saved.Id}/approve",new ApproveSalesInvoiceRequest(saved.Version,saved.Revision),tenantId:tenant);Assert.Equal(HttpStatusCode.UnprocessableEntity,denied.StatusCode);
        using var put=await browser.SendAsync(HttpMethod.Put,$"/api/sales-invoices/{saved.Id}",new UpdateSalesInvoiceRequest(saved.Version,source with{Lines=[source.Lines[0]]}),tenantId:tenant);Assert.True(put.IsSuccessStatusCode,await put.Content.ReadAsStringAsync());var fixedDraft=(await ReadSalesDocumentAsync(put.Content))!;Assert.True(fixedDraft.CalculationComplete);Assert.Empty(fixedDraft.CalculationIssues!);Assert.Equal(33.21m,fixedDraft.Totals.Gross!.Value.Value);
        using var bad=await browser.SendAsync(HttpMethod.Put,$"/api/sales-invoices/{saved.Id}",new UpdateSalesInvoiceRequest(fixedDraft.Version,source with{Lines=[source.Lines[0] with{Quantity=new(-1)}]}),tenantId:tenant);Assert.True(bad.IsSuccessStatusCode);var invalid=(await ReadSalesDocumentAsync(bad.Content))!;Assert.Null(invalid.LineResults[0].Gross);Assert.Null(invalid.Totals.Gross);Assert.False(invalid.CalculationComplete);
    }
}
