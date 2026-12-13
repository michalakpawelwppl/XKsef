using xKsef.Domain.ReferenceData;
using xKsef.Infrastructure.ReferenceData;

namespace xKsef.Tests.Domain;

public sealed class VatPreferenceTests
{
    private static string[] Codes => BundledReferenceCatalog.Read().VatRates.Select(x => x.Code).ToArray();
    [Fact] public void InheritanceOrderAndDefaultsRespectCompanyAvailability()
    {
        var company = new VatPreferences(["8", "5", "zw"], ["zw", "8", "5"], "8");
        var user = new VatPreferences(Order: ["5", "23", "8", "zw"], DefaultCode: "23");
        var result = VatPreferenceResolver.Resolve(Codes, company, user);
        Assert.Equal(["5", "8", "zw"], result.Codes); Assert.Equal("8", result.DefaultCode); Assert.Equal("Company", result.DefaultOrigin);
        Assert.Equal("5", VatPreferenceResolver.Resolve(Codes, company, user with { DefaultCode = "5" }).DefaultCode);
        Assert.Equal(["zw", "8", "5"], VatPreferenceResolver.Resolve(Codes, company, null).Codes);
    }
    [Fact] public void DisabledSystemDefaultDoesNotInventAnotherDefault()
    {
        var result = VatPreferenceResolver.Resolve(Codes, new(EnabledCodes: ["8", "5"]), null);
        Assert.Null(result.DefaultCode); Assert.Equal("None", result.DefaultOrigin);
    }
    [Fact] public void ExplicitNoExemptionStopsInheritance()
    {
        var company = new VatPreferences(ExemptionMode: "Explicit", Exemption: new() { Kind = xKsef.Domain.SalesInvoices.ExemptionBasisKind.PolishLaw, Text = "Treść" });
        Assert.NotNull(VatPreferenceResolver.Resolve(Codes, company, null).Exemption);
        Assert.Null(VatPreferenceResolver.Resolve(Codes, company, new(ExemptionMode: "None")).Exemption);
    }
    [Fact] public void UserCannotEnableRatesAndDuplicatesAreRejected()
    {
        Assert.Throws<ReferenceCatalogException>(() => VatPreferenceResolver.Validate(new(EnabledCodes: ["23"]), Codes, false));
        Assert.Throws<ReferenceCatalogException>(() => VatPreferenceResolver.Validate(new(Order: ["23", "23"]), Codes, true));
        Assert.Throws<ReferenceCatalogException>(() => VatPreferenceResolver.Validate(new(DefaultCode: "99"), Codes, true));
    }
    [Theory] [InlineData("2000-01-01")] [InlineData("2026-12-13")] [InlineData("2099-12-31")]
    public void AllFourteenCodesHaveNoInvoiceDateDependency(string date)
    {
        _ = DateOnly.Parse(date); var resolved = VatPreferenceResolver.Resolve(Codes, null, null);
        Assert.Equal(14, resolved.Codes.Count); Assert.Contains("22", resolved.Codes); Assert.Contains("7", resolved.Codes); Assert.Contains("3", resolved.Codes); Assert.Contains("oo", resolved.Codes);
    }
}
