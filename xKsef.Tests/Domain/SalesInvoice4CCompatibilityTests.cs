using System.Globalization;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;
using xKsef.Domain.SalesInvoices;
using xKsef.Domain.SalesInvoices.Calculation;

namespace xKsef.Tests.Domain;

public sealed class SalesInvoice4CCompatibilityTests
{
    private static readonly JsonSerializerOptions Wire = new() { PropertyNameCaseInsensitive = true, NumberHandling = JsonNumberHandling.AllowReadingFromString, Converters = { new JsonStringEnumConverter() } };
    private static readonly JsonObject Vectors = ReadVectors();
    private static readonly SalesInvoiceCalculator Calculator = new();

    private static JsonObject ReadVectors()
    {
        var root = new DirectoryInfo(AppContext.BaseDirectory);
        while (root is not null && !File.Exists(Path.Combine(root.FullName, "XKsef.slnx"))) root = root.Parent;
        return JsonNode.Parse(File.ReadAllText(Path.Combine(root!.FullName, "docs/analysis/sales-invoice-4c-vectors.json")))!.AsObject();
    }

    public static IEnumerable<object[]> Groups() => Vectors["cases"]!.AsArray().Select(v => v!["group"]!.GetValue<string>()).Distinct().Select(group => new object[] { group });

    [Theory, MemberData(nameof(Groups))]
    public void SharedFrozenSalesV4Results(string group)
    {
        foreach (var vector in Vectors["cases"]!.AsArray().Where(v => v!["group"]!.GetValue<string>() == group))
        {
            var id = vector!["id"]!.GetValue<string>();
            var input = Vectors["defaults"]!.DeepClone().AsObject();
            foreach (var field in vector["input"]!.AsObject()) input[field.Key] = field.Value?.DeepClone();
            var draft = input.Deserialize<SalesInvoiceDraft>(Wire)!;
            var before = JsonSerializer.Serialize(draft, Wire);
            var result = Calculator.Calculate(draft);
            var expected = vector["expected"]!.AsObject();
            Assert.True(result.IsComplete == expected["isComplete"]!.GetValue<bool>(), id);
            Assert.True(result.ResultsBeforeGlobalDiscount == expected["resultsBeforeGlobalDiscount"]!.GetValue<bool>(), id);
            Assert.True(expected["calculationVersion"]!.GetValue<string>() == InvoiceCalculationResult.AlgorithmVersion, id);
            Money(id, expected["totals"]!, result.Net, result.Vat, result.Gross, result.VatPln);
            var lines = expected["lines"]!.AsArray();
            Assert.Equal(lines.Select(l => l!["id"]!.GetValue<string>()), result.Lines.Select(l => l.Id.ToString()));
            for (var i = 0; i < lines.Count; i++) Money(id, lines[i]!, result.Lines[i].Net, result.Lines[i].Vat, result.Lines[i].Gross, result.Lines[i].VatPln);
            var groups = expected["taxSummaries"]!.AsArray();
            Assert.Equal(groups.Select(g => g!["taxCode"]!.GetValue<string>()), result.TaxSummaries.Select(g => g.TaxCode));
            for (var i = 0; i < groups.Count; i++) Money(id, groups[i]!, result.TaxSummaries[i].Net, result.TaxSummaries[i].Vat, result.TaxSummaries[i].Gross, result.TaxSummaries[i].VatPln);
            var issues = expected["issues"]!.AsArray().Select(i => i!["path"]!.GetValue<string>() + "|" + i["code"]!.GetValue<string>()).Distinct().Order(StringComparer.Ordinal);
            Assert.Equal(issues, result.MissingData.Select(i => i.Path + "|" + i.Code).Distinct().Order(StringComparer.Ordinal));
            Assert.Equal(before, JsonSerializer.Serialize(draft, Wire));
        }
    }

    private static void Money(string id, JsonNode expected, params decimal?[] actual)
    {
        var names = new[] { "net", "vat", "gross", "vatPln" };
        for (var i = 0; i < names.Length; i++)
        {
            decimal? value = expected[names[i]] is { } node ? decimal.Parse(node.GetValue<string>(), CultureInfo.InvariantCulture) : null;
            Assert.True(value == actual[i], $"{id}: {names[i]}, expected {value}, actual {actual[i]}");
        }
    }

    private static string MoneySignature(InvoiceCalculationResult r) => JsonSerializer.Serialize(new
    {
        r.IsComplete, r.Net, r.Vat, r.Gross, r.VatPln,
        Lines = r.Lines.Select(l => new { l.Id, l.Net, l.Vat, l.Gross, l.VatPln }),
        Groups = r.TaxSummaries.Select(g => new { g.TaxCode, g.Net, g.Vat, g.Gross, g.VatPln })
    });

    [Theory, InlineData("PLN"), InlineData("EUR")]
    public void AuditConversionMatrixPreservesEveryLineGroupAndTotal(string currency)
    {
        foreach (var method in Enum.GetValues<VatCalculationMethod>())
        foreach (var basis in Enum.GetValues<PriceBasis>())
        foreach (var kind in new DiscountKind?[] { null, DiscountKind.Percent, DiscountKind.Amount, DiscountKind.UnitAmount })
        {
            var line = new SalesInvoiceLineInput { Id = Guid.Parse("11111111-1111-1111-1111-111111111111"), Quantity = 2m, UnitPrice = basis == PriceBasis.Net ? 10m : 12.3m, PriceBasis = basis, Discount = kind is null ? null : new(kind.Value, kind == DiscountKind.Percent ? 10m : basis == PriceBasis.Net ? 1m : 1.23m) };
            var other = line with { Id = Guid.Parse("22222222-2222-2222-2222-222222222222"), UnitPrice = 2.34567890m, Discount = null };
            var draft = new SalesInvoiceDraft { VatMethod = method, Currency = currency, Lines = [line, other], ExchangeRates = currency == "PLN" ? [] : [new() { Id = Guid.Parse("33333333-3333-3333-3333-333333333333"), FromCurrency = "EUR", Rate = 432m, QuotedUnits = 100m, RateDate = new(2026, 12, 10) }] };
            var input = JsonSerializer.Serialize(draft, Wire);
            var before = Calculator.Calculate(draft);
            var converted = SalesInvoicePriceConversion.Convert(draft, line.Id, basis == PriceBasis.Net ? PriceBasis.Gross : PriceBasis.Net);
            Assert.True(converted.Succeeded, $"{currency}/{method}/{basis}/{kind}: {converted.Message}");
            Assert.NotNull(converted.Line);
            Assert.Equal(MoneySignature(before), MoneySignature(Calculator.Calculate(draft with { Lines = [converted.Line, other] })));
            Assert.Equal(input, JsonSerializer.Serialize(draft, Wire));
        }
    }

    [Fact]
    public void AuditNonRepresentableConversionPreservesTheOriginalInput()
    {
        var line = new SalesInvoiceLineInput { Id = Guid.NewGuid(), Quantity = 100000000m, UnitPrice = 1m, PriceBasis = PriceBasis.Gross };
        var draft = new SalesInvoiceDraft { VatMethod = VatCalculationMethod.ByGrossTotals, Lines = [line] };
        var before = JsonSerializer.Serialize(draft, Wire);
        var result = SalesInvoicePriceConversion.Convert(draft, line.Id, PriceBasis.Net);
        Assert.False(result.Succeeded); Assert.Equal("PriceConversionNotRepresentable", result.Code); Assert.Null(result.Line);
        Assert.Equal(before, JsonSerializer.Serialize(draft, Wire));
    }

    [Fact]
    public void AuditEmptySelectedDiscountRejectsConversionWithoutChangingTheInput()
    {
        var line = new SalesInvoiceLineInput { Id = Guid.NewGuid(), Quantity = 1m, UnitPrice = 10m, Discount = new(DiscountKind.Percent, null) };
        var draft = new SalesInvoiceDraft { Lines = [line] };
        var before = JsonSerializer.Serialize(draft, Wire);
        var result = SalesInvoicePriceConversion.Convert(draft, line.Id, PriceBasis.Gross);
        Assert.False(result.Succeeded); Assert.Equal("ConversionRequiresCommercialResults", result.Code); Assert.Null(result.Line);
        Assert.Equal(before, JsonSerializer.Serialize(draft, Wire));
    }
}
