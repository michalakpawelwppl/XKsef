using System.Text.Json;
using System.Xml.Linq;
using xKsef.Domain.ReferenceData;
using xKsef.Domain.SalesInvoices;
using xKsef.Infrastructure.ReferenceData;

namespace xKsef.Tests.Domain;

public sealed class TechnicalReferenceCatalogTests
{
    [Theory]
    [InlineData("23",23,0)][InlineData("22",22,0)][InlineData("8",8,0)][InlineData("7",7,0)][InlineData("5",5,0)][InlineData("4",4,0)][InlineData("3",3,0)]
    [InlineData("0 KR",0,1)][InlineData("0 WDT",0,2)][InlineData("0 EX",0,3)][InlineData("zw",0,4)][InlineData("np I",0,5)][InlineData("np II",0,6)][InlineData("oo",0,7)]
    public void EveryCodeHasIndependentXsdVocabularyAndTechnicalMeaning(string code, int value, int treatment)
    {
        XNamespace xs = "http://www.w3.org/2001/XMLSchema";
        var vocabulary = XDocument.Load(Path.Combine(AppContext.BaseDirectory, "ReferenceDataSources", "schemat.xsd"))
            .Descendants(xs + "simpleType").Single(t => (string?)t.Attribute("name") == "TStawkaPodatku")
            .Descendants(xs + "enumeration").Select(e => (string)e.Attribute("value")!).ToArray();
        Assert.Equal(14, vocabulary.Length); Assert.Contains(code, vocabulary);
        var entry = Assert.Single(BundledReferenceCatalog.Read().VatRates, v => v.Code == code);
        Assert.Equal(value, entry.Value); Assert.Equal((InvoiceTaxTreatmentKind)treatment, entry.Treatment);
        Assert.Equal(treatment < 4 ? (decimal?)value : null, entry.NumericRateValue);
    }

    [Theory]
    [InlineData("1900-01-01")][InlineData("2010-12-31")][InlineData("2026-01-01")][InlineData("2100-01-01")]
    public void CatalogHasNoDateInputAndAlwaysProvidesAllCodes(string documentDate)
    {
        _ = DateOnly.Parse(documentDate);
        var p = BundledReferenceCatalog.Read(); p.Validate();
        Assert.Equal(14, p.VatRates.Count);
        Assert.All(new[] { "22", "7", "3", "oo" }, code => Assert.Contains(p.VatRates, v => v.Code == code));
        Assert.DoesNotContain(typeof(VatReference).GetProperties(), property => property.Name is "Period" or "Conditions");
        Assert.DoesNotContain(typeof(ExemptionReference).GetProperties(), property => property.Name.Contains("Period", StringComparison.Ordinal));
    }

    [Fact]
    public void ActiveContractsAndPackageDoNotContainTaxEvaluation()
    {
        using var json = JsonDocument.Parse(BundledReferenceCatalog.Read().CanonicalJson());
        Assert.Equal(new[] { "currencies", "exemptions", "schemaVersion", "sequence", "sources", "vatRates", "verifiedThrough", "version" }, json.RootElement.EnumerateObject().Select(x => x.Name).Order(StringComparer.Ordinal));
        Assert.Null(typeof(ReferenceCatalogPackage).Assembly.GetType("xKsef.Domain.ReferenceData.LegalReferenceMatrix"));
        Assert.Null(typeof(ReferenceCatalogPackage).Assembly.GetType("xKsef.Domain.ReferenceData.ReferenceLegalInterpreter"));
        Assert.DoesNotContain(typeof(xKsef.Contracts.ReferenceData.ReferenceCatalogDto).GetProperties(), x => x.Name.Contains("Legal", StringComparison.Ordinal) || x.Name == "DateRules");
    }
}
