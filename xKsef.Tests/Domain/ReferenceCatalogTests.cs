using System.Security.Cryptography;
using System.Xml.Linq;
using xKsef.Domain.ReferenceData;
using xKsef.Domain.SalesInvoices;
using xKsef.Domain.SalesInvoices.Calculation;
using xKsef.Infrastructure.ReferenceData;

namespace xKsef.Tests.Domain;

public sealed class ReferenceCatalogTests
{
    [Fact]
    public void BundleIsStructurallyCompleteAndDeterministicWithoutChangingCalculatorCapabilities()
    {
        var p = BundledReferenceCatalog.Read(); p.Validate();
        Assert.Equal(14, p.VatRates.Count);
        Assert.Equal(14, p.VatRates.Select(v => v.Code).Distinct().Count());
        Assert.Equal(SalesInvoiceCalculator.TaxRates.Keys.Order(), p.VatRates.Select(v => v.Code).Distinct().Order());
        foreach (var v in p.VatRates) Assert.Equal(SalesInvoiceCalculator.TaxRates[v.Code], v.Value);
        Assert.Equal(p.ContentHash(), (p with { VatRates = p.VatRates.Reverse().ToArray(), Currencies = p.Currencies.Reverse().ToArray() }).ContentHash());
        Assert.Equal(135, p.Currencies.Count(c => SalesInvoiceCurrencies.Supports(c.Code)));
        Assert.Contains(p.Currencies, c => c.Code == "JPY" && c.MinorUnits == 0 && c.IsActive && Fa3ReferenceVocabulary.AllowsCurrency(c.Code) && !SalesInvoiceCurrencies.Supports(c.Code));
        Assert.Contains(p.Currencies, c => c.Code == "KWD" && c.MinorUnits == 3 && !SalesInvoiceCurrencies.Supports(c.Code));
        Assert.Contains(p.Currencies, c => c.Code == "BGN" && !c.IsActive);
        Assert.All(p.Currencies, c => Assert.Null(c.Symbol)); // ISO does not supply symbols.
    }

    [Fact]
    public void CurrencyDataMatchesIndependentOfficialXmlIncludingUnknownHistoricalPrecision()
    {
        var p = BundledReferenceCatalog.Read();
        var current = XDocument.Load(Path.Combine(AppContext.BaseDirectory, "ReferenceDataSources", "iso-list-one.xml"));
        var entries = current.Descendants("CcyNtry").Where(x => x.Element("Ccy") is not null).GroupBy(x => x.Element("Ccy")!.Value).ToArray();
        Assert.Equal(entries.Length, p.Currencies.Count(c => c.IsActive));
        foreach (var g in entries)
        {
            var actual = Assert.Single(p.Currencies, c => c.Code == g.Key); Assert.True(actual.IsActive);
            var units = g.Select(x => x.Element("CcyMnrUnts")!.Value).Distinct().Single();
            Assert.Equal(units == "N.A." ? (int?)null : int.Parse(units), actual.MinorUnits);
        }
        var historical = XDocument.Load(Path.Combine(AppContext.BaseDirectory, "ReferenceDataSources", "iso-list-three.xml"));
        var codes = historical.Descendants("Ccy").Select(x => x.Value).Where(x => x.Length == 3 && x.All(c => c is >= 'A' and <= 'Z')).Concat(entries.Select(x => x.Key)).Distinct().Order().ToArray();
        Assert.Equal(codes, p.Currencies.Select(x => x.Code).Order());
        Assert.All(p.Currencies.Where(c => !c.IsActive), c => { Assert.Null(c.MinorUnits); Assert.Null(c.Period.From); Assert.Null(c.Period.Until); });
        XNamespace xs = "http://www.w3.org/2001/XMLSchema";
        var xsd = XDocument.Load(Path.Combine(AppContext.BaseDirectory, "ReferenceDataSources", "schemat.xsd"));
        var fa = xsd.Descendants(xs + "simpleType").Where(x => ((string?)x.Attribute("name"))?.Contains("Walut", StringComparison.Ordinal) == true).Descendants(xs + "enumeration").Select(x => (string)x.Attribute("value")!).ToHashSet(StringComparer.Ordinal);
        Assert.NotEmpty(fa);
        foreach (var code in codes.Concat(fa).Append("ZZZ").Distinct()) Assert.Equal(fa.Contains(code), Fa3ReferenceVocabulary.AllowsCurrency(code));
    }

    [Fact]
    public void SourceHashesAndVerificationDatesMatchFrozenOfficialFiles()
    {
        var files = new Dictionary<string, string> { ["iso-current"] = "iso-list-one.xml", ["iso-history"] = "iso-list-three.xml", ["fa3"] = "schemat.xsd", ["curated-exemptions"] = "exemptions.json" };
        var p = BundledReferenceCatalog.Read();
        foreach (var source in p.Sources)
        {
            var file = files.TryGetValue(source.Id, out var known) ? known : source.Id + ".pdf";
            Assert.Equal(Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory, "ReferenceDataSources", file)))), source.Sha256);
            Assert.Equal(new DateOnly(2026, 12, 13), source.VerifiedOn);
        }
    }

    [Theory]
    [InlineData(0)][InlineData(1)][InlineData(2)][InlineData(3)][InlineData(4)][InlineData(5)][InlineData(6)][InlineData(7)][InlineData(8)][InlineData(9)][InlineData(10)][InlineData(11)][InlineData(12)][InlineData(13)][InlineData(14)][InlineData(15)]
    public void InvalidPackagesAreRejectedBeforeAnySql(int mutation)
    {
        var p = BundledReferenceCatalog.Read(); var vat = p.VatRates[0]; var currency = p.Currencies[0]; var exemption = p.Exemptions[0];
        p = mutation switch
        {
            0 => p with { SchemaVersion = ReferenceCatalogPackage.CurrentSchema + 1 }, 1 => p with { Sequence = 0 }, 2 => p with { Sources = [] },
            3 => p with { Sources = [p.Sources[0] with { Url = "https://example.test/data" }] },
            4 => p with { VatRates = p.VatRates.Skip(1).Select(v => v.Code == "23" ? v with { Code = "24" } : v).ToArray() },
            5 => p with { VatRates = [..p.VatRates, vat] },
            6 => p with { VatRates = [vat with { Value = 99 }, ..p.VatRates.Skip(1)] },
            7 => p with { VatRates = [vat with { Treatment = InvoiceTaxTreatmentKind.Exempt }, ..p.VatRates.Skip(1)] },
            8 => p with { VatRates = [..p.VatRates, vat with { Id = "overlap" }] },
            9 => p with { Currencies = [currency with { MinorUnits = 5 }, ..p.Currencies.Skip(1)] },
            10 => p with { Currencies = [..p.Currencies, currency] },
            11 => p with { Exemptions = [exemption with { Text = "" }] },
            12 => p with { Exemptions = [exemption with { Kind = (ExemptionBasisKind)99 }] },
            13 => p with { Sources = [p.Sources[0] with { Sha256 = "invalid" }] },
            14 => p with { Currencies = [currency with { Period = new(new(2026, 1, 2), new(2026, 1, 1)) }, ..p.Currencies.Skip(1)] },
            _ => p with { VatRates = [vat with { SourceId = "missing" }, ..p.VatRates.Skip(1)] }
        };
        Assert.Throws<ReferenceCatalogException>(p.Validate);
    }
}
