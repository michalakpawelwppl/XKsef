using System.Globalization;
using System.Text.Json;
using xKsef.Domain.SalesInvoices;
using xKsef.Domain.SalesInvoices.Calculation;

namespace xKsef.Tests.Domain;

public sealed class SalesInvoice4BCTests
{
    private static readonly SalesInvoiceCalculator Calculator = new();
    public static IEnumerable<object[]> Vectors()
    {
        var root = new DirectoryInfo(AppContext.BaseDirectory);
        while (root is not null && !File.Exists(Path.Combine(root.FullName, "XKsef.slnx"))) root = root.Parent;
        using var json = JsonDocument.Parse(File.ReadAllText(Path.Combine(root!.FullName, "docs/analysis/sales-invoice-4bc-vectors.json")));
        return json.RootElement.GetProperty("cases").EnumerateArray().Select(x => new object[] { x.GetProperty("id").GetString()!, x.GetRawText() }).ToArray();
    }
    [Theory, MemberData(nameof(Vectors))]
    public void IndependentFxVectors(string id, string raw)
    {
        using var json = JsonDocument.Parse(raw); var v = json.RootElement;
        decimal N(JsonElement value) => decimal.Parse(value.GetString()!, CultureInfo.InvariantCulture);
        var lines = v.GetProperty("lines").EnumerateArray().Select(l => new SalesInvoiceLineInput
        {
            Id = Guid.NewGuid(), Quantity = N(l.GetProperty("quantity")), UnitPrice = N(l.GetProperty("price")), PriceBasis = (PriceBasis)l.GetProperty("basis").GetInt32(), TaxCode = l.GetProperty("tax").GetString()!,
            Discount = l.GetProperty("discount") is var d && d.ValueKind != JsonValueKind.Null ? new((DiscountKind)d.GetProperty("kind").GetInt32(), N(d.GetProperty("value"))) : null
        }).ToArray();
        var draft = new SalesInvoiceDraft { Currency = "EUR", VatMethod = (VatCalculationMethod)v.GetProperty("method").GetInt32(), Lines = lines, ExchangeRates = [Rate(N(v.GetProperty("rate")), N(v.GetProperty("units")))] };
        var result = Calculator.Calculate(draft);
        Assert.True(result.IsComplete, id); Assert.Empty(result.MissingData);
        Assert.Equal(N(v.GetProperty("net")), result.Net); Assert.Equal(N(v.GetProperty("vat")), result.Vat); Assert.Equal(N(v.GetProperty("gross")), result.Gross); Assert.Equal(N(v.GetProperty("vatPln")), result.VatPln);
        for (var i = 0; i < lines.Length; i++)
        {
            var actual = result.Lines.Single(x => x.Id == lines[i].Id); var expected = v.GetProperty("lineMoney")[i];
            Assert.Equal(N(expected[0]), actual.Net); Assert.Equal(N(expected[1]), actual.Vat); Assert.Equal(N(expected[2]), actual.Gross); Assert.Null(actual.VatPln);
        }
        Assert.Equal(result.VatPln, Assert.Single(result.TaxSummaries).VatPln);
    }

    [Theory]
    [InlineData(0)][InlineData(1)][InlineData(2)][InlineData(3)]
    public void MissingRateRetainsCommercialAmountsAndNoInventedPln(int method)
    {
        var result = Calculator.Calculate(new() { Currency = "EUR", VatMethod = (VatCalculationMethod)method, Lines = [Line(10m)] });
        Assert.False(result.IsComplete); Assert.Equal(10m, result.Net); Assert.Equal(12.3m, result.Gross); Assert.Null(result.VatPln);
        Assert.Null(Assert.Single(result.Lines).VatPln); Assert.Null(Assert.Single(result.TaxSummaries).VatPln);
    }
    [Theory]
    [InlineData("JPY")][InlineData("BHD")][InlineData("CLF")][InlineData("XXX")]
    public void UnsupportedCurrencyPrecisionRemainsExplicit(string currency)
    {
        var result = Calculator.Calculate(new() { Currency = currency, Lines = [Line(10m)] });
        Assert.False(result.IsComplete); Assert.Null(result.Gross); Assert.Contains(result.MissingData, x => x.Code == "UnsupportedCurrencyPrecision");
    }
    [Fact]
    public void StatutoryPlnExampleRoundsTheGroupNetBeforeVat()
    {
        var result = Calculator.Calculate(new() { Currency = "EUR", Lines = [Line(425.310m), Line(642.225m)], ExchangeRates = [Rate(1m)] });
        Assert.Equal(245.53m, result.VatPln);
    }
    [Fact]
    public void PlnOverflowRetainsCommercialResults()
    {
        var result = Calculator.Calculate(new() { Currency = "EUR", Lines = [Line(1000000000000m)], ExchangeRates = [Rate(1000000000000m)] });
        Assert.False(result.IsComplete); Assert.Equal(1000000000000m, result.Net); Assert.NotEmpty(result.Lines); Assert.Null(result.VatPln);
        Assert.Contains(result.MissingData, x => x.Code == "ArithmeticRange");
    }
    [Fact]
    public void HugeForeignBaseWithZeroTaxDoesNotProduceFalseArithmeticRange()
    {
        var result = Calculator.Calculate(new() { Currency = "EUR", Lines = [Line(99999999999999m) with { TaxCode = "0 EX" }], ExchangeRates = [Rate(9999999999999999m)] });
        Assert.True(result.IsComplete); Assert.Equal(0m, result.VatPln); Assert.Empty(result.MissingData);
    }

    public static IEnumerable<object[]> Conversions() => from m in Enumerable.Range(0, 4) from b in Enumerable.Range(0, 2) from d in Enumerable.Range(-1, 4) select new object[] { m, b, d };
    [Theory, MemberData(nameof(Conversions))]
    public void ConversionPreservesAllMoneyAndDoesNotMutateInput(int method, int basis, int discount)
    {
        var line = Line(basis == 0 ? 10m : 12.3m) with { PriceBasis = (PriceBasis)basis, Quantity = 3m, Discount = discount < 0 ? null : new((DiscountKind)discount, discount == 0 ? 10m : basis == 0 ? 1m : 1.23m) };
        var draft = new SalesInvoiceDraft { Currency = "EUR", VatMethod = (VatCalculationMethod)method, Lines = [line, Line(8.7654321m)], ExchangeRates = [Rate(4.321m)] };
        var before = Calculator.Calculate(draft);
        var conversion = SalesInvoicePriceConversion.Convert(draft, line.Id, basis == 0 ? PriceBasis.Gross : PriceBasis.Net);
        Assert.True(conversion.Succeeded, conversion.Message); Assert.Same(line, draft.Lines[0]); Assert.Equal((PriceBasis)basis, line.PriceBasis);
        var after = Calculator.Calculate(draft with { Lines = [conversion.Line!, draft.Lines[1]] });
        Assert.True(after.IsComplete); Assert.Equal(before.Net, after.Net); Assert.Equal(before.Vat, after.Vat); Assert.Equal(before.Gross, after.Gross); Assert.Equal(before.VatPln, after.VatPln);
        var a = after.Lines.Single(x => x.Id == line.Id); var b = before.Lines.Single(x => x.Id == line.Id);
        Assert.Equal(b.Net, a.Net); Assert.Equal(b.Vat, a.Vat); Assert.Equal(b.Gross, a.Gross);
    }
    [Fact]
    public void RepeatingUnitPriceIsAcceptedWhenEconomicAmountsAreRepresentable()
    {
        var line = Line(1m) with { PriceBasis = PriceBasis.Gross };
        var result = SalesInvoicePriceConversion.Convert(new() { VatMethod = VatCalculationMethod.PerLineGross, Lines = [line] }, line.Id, PriceBasis.Net);
        Assert.True(result.Succeeded, result.Message); Assert.Equal(.81300813m, result.Line!.UnitPrice);
    }
    [Fact]
    public void ConversionFindsAnotherGridValueWhenTheFirstRoundedPriceFailsPlnVat()
    {
        var line = Line(.00000002m);
        var draft = new SalesInvoiceDraft { Currency = "EUR", Lines = [line], ExchangeRates = [Rate(1300000m)] };
        Assert.Equal(.01m, Calculator.Calculate(draft).VatPln);
        Assert.Equal(0m, Calculator.Calculate(draft with { Lines = [line with { PriceBasis = PriceBasis.Gross }] }).VatPln);
        var result = SalesInvoicePriceConversion.Convert(draft, line.Id, PriceBasis.Gross);
        Assert.True(result.Succeeded, result.Message); Assert.Equal(.00000003m, result.Line!.UnitPrice);
        Assert.Equal(.01m, Calculator.Calculate(draft with { Lines = [result.Line] }).VatPln);
    }
    [Fact]
    public void ZeroRoundedInvoiceStillChoosesTheClosestPriceAcrossDiscountDecimalLattices()
    {
        var line = Line(.01m) with { Quantity = .000001m, Discount = new(DiscountKind.Percent, 50m) };
        var result = SalesInvoicePriceConversion.Convert(new() { Lines = [line] }, line.Id, PriceBasis.Gross);
        Assert.True(result.Succeeded, result.Message); Assert.Equal(.0123m, result.Line!.UnitPrice);
        Assert.Equal(50m, result.Line.Discount!.Value);
    }
    [Fact]
    public void ImpossibleConversionIsRejectedWithoutMutation()
    {
        var line = Line(1m) with { Quantity = 100000000m, PriceBasis = PriceBasis.Gross };
        var draft = new SalesInvoiceDraft { VatMethod = VatCalculationMethod.ByGrossTotals, Lines = [line] };
        var result = SalesInvoicePriceConversion.Convert(draft, line.Id, PriceBasis.Net);
        Assert.False(result.Succeeded); Assert.Equal("PriceConversionNotRepresentable", result.Code); Assert.Null(result.Line); Assert.Equal(1m, line.UnitPrice);
    }

    [Theory, MemberData(nameof(Conversions))]
    public void ConversionAgreesWithIndependentExhaustiveSmallGrid(int method, int basis, int discount)
    {
        // All arithmetic below is independent, bounded decimal arithmetic (no production helper).
        // With quantity 100000, prices above 300e-8 cannot preserve this invoice's amounts.
        decimal R(decimal value, int scale = 2) => decimal.Round(value, scale, MidpointRounding.AwayFromZero);
        decimal[] Money(decimal price, int priceBasis, decimal d)
        {
            var raw = 100000m * price;
            var amount = raw - (discount < 0 ? 0m : discount == 0 ? raw * d / 100m : discount == 1 ? d : 100000m * d);
            if (amount < 0) return [];
            var net = priceBasis == 0 ? amount : amount / 1.23m;
            var taxBase = R(method % 2 == 0 ? net : net * 1.23m);
            var vat = R(method % 2 == 0 ? taxBase * .23m : taxBase * 23m / 123m);
            return method % 2 == 0 ? [taxBase, vat, taxBase + vat] : [taxBase - vat, vat, taxBase];
        }
        var oldDiscount = discount < 0 ? 0m : discount == 0 ? 12.3456m : discount == 1 ? .01m : .0000001m;
        var line = Line(.00000101m) with { Quantity = 100000m, PriceBasis = (PriceBasis)basis, Discount = discount < 0 ? null : new((DiscountKind)discount, oldDiscount) };
        var expectedMoney = Money(line.UnitPrice!.Value, basis, oldDiscount);
        var candidates = discount < 1 ? new[] { oldDiscount } : discount == 1 ? new[] { 0m, .01m, .02m, .03m }
            : Enumerable.Range(0, 31).Select(x => x / 100000000m).ToArray();
        var scale = discount == 1 ? 2 : 8;
        var netDiscount = R(oldDiscount / (basis == 0 ? 1m : 1.23m), scale);
        var feasible = candidates.Where(d => discount < 1 || R(d / (basis == 0 ? 1.23m : 1m), scale) == netDiscount)
            .Any(d => Enumerable.Range(0, 301).Any(p => Money(p / 100000000m, 1 - basis, d).SequenceEqual(expectedMoney)));
        var result = SalesInvoicePriceConversion.Convert(new() { VatMethod = (VatCalculationMethod)method, Lines = [line] }, line.Id, (PriceBasis)(1 - basis));
        Assert.Equal(feasible, result.Succeeded);
        if (result.Succeeded) Assert.Equal(expectedMoney, Money(result.Line!.UnitPrice!.Value, 1 - basis, result.Line.Discount?.Value ?? 0m));
    }
    [Fact]
    public void GlobalDiscountIsNeverUnlockedByCurrencySupportOrConversion()
    {
        var line = Line(10m); var draft = new SalesInvoiceDraft { Currency = "EUR", Lines = [line], ExchangeRates = [Rate(4m)], GlobalDiscount = new(DiscountKind.Percent, 10m) };
        var result = Calculator.Calculate(draft);
        Assert.False(result.IsComplete); Assert.Null(result.Gross); Assert.True(result.ResultsBeforeGlobalDiscount); Assert.NotEmpty(result.Lines);
        Assert.Contains(result.MissingData, x => x.Code == "GlobalDiscountPending4B"); Assert.False(SalesInvoicePriceConversion.Convert(draft, line.Id, PriceBasis.Gross).Succeeded);
    }
    private static SalesInvoiceLineInput Line(decimal price) => new() { Id = Guid.NewGuid(), Quantity = 1m, UnitPrice = price };
    private static ExchangeRateData Rate(decimal rate, decimal units = 1m) => new() { Id = Guid.NewGuid(), Rate = rate, QuotedUnits = units, RateDate = new(2026, 12, 3) };
}
