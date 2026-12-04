using System.Text.Json;
using xKsef.Contracts.SalesInvoices;
using xKsef.Domain.SalesInvoices;
using xKsef.Domain.SalesInvoices.Calculation;

namespace xKsef.Tests.Domain;

public sealed class SalesInvoice4AContractTests
{
    private static SalesInvoiceLineInput Line(decimal? quantity = 1, decimal? price = 100, InvoiceDiscount? discount = null) => new() { Id = Guid.NewGuid(), Quantity = quantity, UnitPrice = price, Discount = discount };

    [Theory]
    [InlineData(-1, 100, 0, 0)]
    [InlineData(1, -100, 0, 0)]
    [InlineData(1, 100, 0, 101)]
    [InlineData(1, 100, 1, 101)]
    [InlineData(1, 100, 2, 101)]
    public void BusinessInvalidOrPendingDraftRetainsInputsAndCannotApprove(decimal quantity, decimal price, int kind, decimal discount)
    {
        var draft = new SalesInvoiceDraft { Lines = [Line(quantity, price, new((DiscountKind)kind, discount))] };
        var invoice = SalesInvoice.Create(Guid.NewGuid(), draft, "actor", DateTimeOffset.UtcNow, new());
        Assert.False(invoice.CalculationComplete); Assert.Null(invoice.GrossAmount); Assert.NotEmpty(invoice.CalculationIssues);
        Assert.Equal(quantity, invoice.ToDraft().Lines[0].Quantity); Assert.Equal(discount, invoice.ToDraft().Lines[0].Discount!.Value);
        Assert.Throws<SalesInvoiceValidationException>(() => invoice.Approve(invoice.Revision, "actor", DateTimeOffset.UtcNow, "{}", Guid.NewGuid()));
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(101)]
    public void GlobalDiscountRetainsRequestedValueAndLabelsPreDiscountLines(decimal value)
    {
        var invoice = SalesInvoice.Create(Guid.NewGuid(), new() { Lines = [Line()], GlobalDiscount = new(DiscountKind.Percent, value) }, "actor", DateTimeOffset.UtcNow, new());
        Assert.Equal(value, invoice.GlobalDiscount!.Value); Assert.False(invoice.CalculationComplete); Assert.True(invoice.ResultsBeforeGlobalDiscount);
        Assert.Null(invoice.NetAmount); Assert.Equal(100m, invoice.Lines[0].NetAmount); Assert.Equal(123m, invoice.Lines[0].GrossAmount);
    }

    [Theory]
    [InlineData("1.0000001", "1", "0")]
    [InlineData("1", "1.000000001", "0")]
    [InlineData("1", "1", "0.00001")]
    public void ExcessPrecisionIsTechnicalAndRejected(string quantity, string price, string percent)
    {
        decimal Parse(string x) => decimal.Parse(x, System.Globalization.CultureInfo.InvariantCulture);
        Assert.Throws<SalesInvoiceValidationException>(() => new SalesInvoiceCalculator().Calculate(new() { Lines = [Line(Parse(quantity), Parse(price), new(DiscountKind.Percent, Parse(percent)))] }));
    }

    [Fact]
    public void UnitAmountWirePreservesEnumIdentitiesAndExactDecimal()
    {
        Assert.Equal(0, (int)DiscountKind.Percent); Assert.Equal(1, (int)DiscountKind.Amount); Assert.Equal(2, (int)DiscountKind.UnitAmount);
        Assert.Equal(new[] { 0, 1, 2, 3 }, Enum.GetValues<VatCalculationMethod>().Select(x => (int)x));
        var dto = new DiscountDto(2, new(1.12345678m)); var json = JsonSerializer.Serialize(dto);
        Assert.Contains("UnitAmount", json); Assert.Contains("\"1.12345678\"", json); Assert.Equal(dto, JsonSerializer.Deserialize<DiscountDto>(json));
    }

    [Fact]
    public void MissingAndZeroRemainDistinct()
    {
        var calculator = new SalesInvoiceCalculator();
        var missing = calculator.Calculate(new() { Lines = [Line(price: null)] });
        var zero = calculator.Calculate(new() { Lines = [Line(price: 0)] });
        Assert.False(missing.IsComplete); Assert.Null(missing.Gross); Assert.True(zero.IsComplete); Assert.Equal(0m, zero.Gross);
    }

    [Theory]
    [InlineData("9999999999999999.999999", "0")]
    [InlineData("-9999999999999999.999999", "0")]
    [InlineData("0.000001", "99999999999999.99999999")]
    [InlineData("0.000001", "-99999999999999.99999999")]
    public void SignedTechnicalBoundariesAreStoredWithoutRounding(string quantity, string price)
    {
        decimal Parse(string x) => decimal.Parse(x, System.Globalization.CultureInfo.InvariantCulture);
        var invoice = SalesInvoice.Create(Guid.NewGuid(), new() { Lines = [Line(Parse(quantity), Parse(price))] }, "actor", DateTimeOffset.UtcNow, new());
        Assert.Equal(Parse(quantity), invoice.ToDraft().Lines[0].Quantity); Assert.Equal(Parse(price), invoice.ToDraft().Lines[0].UnitPrice);
    }

    [Fact]
    public void TechnicalInputsWhoseProductOverflowsAreRetainedWithAnArithmeticIssue()
    {
        var invoice = SalesInvoice.Create(Guid.NewGuid(), new() { Lines = [Line(9999999999999999m, 99999999999999m)] }, "actor", DateTimeOffset.UtcNow, new());
        Assert.False(invoice.CalculationComplete); Assert.Null(invoice.GrossAmount); Assert.Contains(invoice.CalculationIssues, x => x.Code == "ArithmeticRange");
    }

    [Fact]
    public void GlobalUnitDiscountIsRejectedAsAnInvalidContract()
    {
        Assert.Throws<SalesInvoiceValidationException>(() => SalesInvoice.Create(Guid.NewGuid(), new() { Lines = [Line()], GlobalDiscount = new(DiscountKind.UnitAmount, 1) }, "actor", DateTimeOffset.UtcNow, new()));
    }

    [Theory]
    [InlineData(VatCalculationMethod.ByNetTotals)]
    [InlineData(VatCalculationMethod.ByGrossTotals)]
    public void B2SummaryDifferencesNeverAdjustLineValues(VatCalculationMethod method)
    {
        var result = new SalesInvoiceCalculator().Calculate(new() { VatMethod = method, Lines = [Line(price: .03m), Line(price: .03m), Line(price: .03m)] });
        Assert.True(result.IsComplete); Assert.Equal(.02m, result.Vat); Assert.Equal(.03m, result.Lines.Sum(x => x.Vat));
        Assert.All(result.Lines, x => { Assert.Equal(0, x.VatRoundingAdjustment); Assert.Equal(VatAmountOrigin.PerLineCalculation, x.VatAmountOrigin); });
        Assert.Equal(result.Net + result.Vat, result.Gross);
    }
}
