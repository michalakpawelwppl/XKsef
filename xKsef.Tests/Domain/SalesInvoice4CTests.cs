using System.Text.Json;
using xKsef.Contracts.SalesInvoices;
using xKsef.Domain.SalesInvoices;
using xKsef.Domain.SalesInvoices.Calculation;

namespace xKsef.Tests.Domain;

public sealed class SalesInvoice4CTests
{
    [Theory]
    [InlineData(0)][InlineData(1)][InlineData(2)]
    public void EmptySelectedDiscountIsPreservedButNeverCalculated(int kind)
    {
        var good = new SalesInvoiceLineInput { Id = Guid.NewGuid(), Quantity = 1m, UnitPrice = 10m };
        var missing = good with { Id = Guid.NewGuid(), Discount = new((DiscountKind)kind, null) };
        var invoice = SalesInvoice.Create(Guid.NewGuid(), new() { Lines = [good, missing] }, "owner", DateTimeOffset.UtcNow, new());
        Assert.False(invoice.CalculationComplete); Assert.Null(invoice.GrossAmount);
        Assert.Equal(12.3m, invoice.Lines.Single(x => x.Id == good.Id).GrossAmount);
        Assert.Null(invoice.Lines.Single(x => x.Id == missing.Id).GrossAmount);
        Assert.Equal((DiscountKind)kind, invoice.ToDraft().Lines[1].Discount!.Kind); Assert.Null(invoice.ToDraft().Lines[1].Discount!.Value);
        Assert.Contains(invoice.CalculationIssues, x => x.Path.Contains("discount.value") && x.Code == "RequiredForCalculation");
        Assert.Throws<SalesInvoiceValidationException>(() => invoice.Approve(invoice.Revision, "owner", DateTimeOffset.UtcNow, "{}"));
        invoice.UpdateDraft(invoice.ToDraft() with { Lines = [good, missing with { Discount = new((DiscountKind)kind, 0m) }] }, "owner", DateTimeOffset.UtcNow, new());
        Assert.True(invoice.CalculationComplete); Assert.Equal(24.6m, invoice.GrossAmount);
    }

    [Fact]
    public void ExplicitNullRoundTripsWhileMissingValueStillRejects()
    {
        var dto = JsonSerializer.Deserialize<DiscountDto>("{\"Kind\":\"UnitAmount\",\"Value\":null}")!;
        Assert.Equal(2, dto.Kind); Assert.Null(dto.Value);
        Assert.Contains("\"Value\":null", JsonSerializer.Serialize(dto));
        Assert.Throws<JsonException>(() => JsonSerializer.Deserialize<DiscountDto>("{\"Kind\":\"UnitAmount\"}"));
        var old = JsonSerializer.Deserialize<InvoiceDiscount>("{\"Kind\":2,\"Value\":1.23}"); Assert.Equal(1.23m, old!.Value);
    }
}
