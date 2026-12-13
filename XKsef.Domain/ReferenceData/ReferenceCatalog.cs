using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using xKsef.Domain.SalesInvoices;

namespace xKsef.Domain.ReferenceData;

public sealed record ReferenceSource(string Id, string Url, string Edition, DateOnly VerifiedOn, string Sha256);
public enum ReferenceBoundaryKind { Unknown, Known, Open, NotUniversal }
public sealed record ReferencePeriod(DateOnly? From, DateOnly? Until, ReferenceBoundaryKind FromKind = ReferenceBoundaryKind.Unknown, ReferenceBoundaryKind UntilKind = ReferenceBoundaryKind.Unknown)
{
    // A concrete date is always a known boundary. Missing data is never positive evidence.
    public bool Contains(DateOnly date) => (From is { } start ? date >= start : FromKind == ReferenceBoundaryKind.Open)
        && (Until is { } end ? date < end : UntilKind == ReferenceBoundaryKind.Open);
    public bool IsValid() => Enum.IsDefined(FromKind) && Enum.IsDefined(UntilKind)
        && (From is null ? FromKind != ReferenceBoundaryKind.Known : FromKind is ReferenceBoundaryKind.Unknown or ReferenceBoundaryKind.Known)
        && (Until is null ? UntilKind != ReferenceBoundaryKind.Known : UntilKind is ReferenceBoundaryKind.Unknown or ReferenceBoundaryKind.Known)
        && (From is null || Until is null || From < Until);
}
public sealed record VatReference(string Id, string Code, decimal Value, InvoiceTaxTreatmentKind Treatment, string Description, string SourceId)
{
    public decimal? NumericRateValue => Treatment is InvoiceTaxTreatmentKind.DomesticTaxable or InvoiceTaxTreatmentKind.DomesticZero
        or InvoiceTaxTreatmentKind.IntraCommunitySupplyZero or InvoiceTaxTreatmentKind.ExportZero ? Value : null;
}
public sealed record ExemptionReference(string Id, ExemptionBasisKind Kind, string Text, string Description, string SourceId);
public sealed record CurrencyReference(string Code, string Name, string? Symbol, int? MinorUnits, bool IsActive, ReferencePeriod Period, string? WithdrawalPeriod, string SourceId);

// Reference validity is not a tax qualification, tenant preference or calculator capability.
public sealed record ReferenceCatalogPackage(int SchemaVersion, long Sequence, string Version, DateOnly VerifiedThrough,
    IReadOnlyList<ReferenceSource> Sources, IReadOnlyList<VatReference> VatRates, IReadOnlyList<ExemptionReference> Exemptions,
    IReadOnlyList<CurrencyReference> Currencies)
{
    public const int CurrentSchema = 3;
    public static readonly JsonSerializerOptions Json = new() { PropertyNamingPolicy = JsonNamingPolicy.CamelCase, UnmappedMemberHandling = System.Text.Json.Serialization.JsonUnmappedMemberHandling.Disallow };

    public void Validate()
    {
        static void Require(bool valid, string code) { if (!valid) throw new ReferenceCatalogException(code); }
        static bool Text(string? text, int max) => !string.IsNullOrWhiteSpace(text) && text.Length <= max && !text.Any(c => char.IsControl(c) && c is not '\t' and not '\n' and not '\r');
        static bool Key(string? text, int max) => !string.IsNullOrEmpty(text) && text.Length <= max && text.All(c => c is >= 'a' and <= 'z' or >= '0' and <= '9' or '-' or '.');
        static bool Period(ReferencePeriod? p) => p is not null && p.IsValid();
        Require(SchemaVersion == CurrentSchema && Sequence > 0 && Key(Version, 64) && VerifiedThrough != default, "InvalidManifest");
        Require(Sources is { Count: > 0 and <= 100 } && VatRates is { Count: 14 } && Exemptions is { Count: > 0 and <= 1000 } && Currencies is { Count: > 0 and <= 1000 }, "InvalidCollections");
        Require(Sources!.All(s => s is not null && Text(s.Id, 80) && Text(s.Edition, 256) && Uri.TryCreate(s.Url, UriKind.Absolute, out var u) && u.Scheme == "https" && Official(u.Host) && s.VerifiedOn != default && s.VerifiedOn <= VerifiedThrough && s.Sha256 is { Length: 64 } && s.Sha256.All(Uri.IsHexDigit)), "InvalidSource");
        Require(Sources.Select(s => s.Id).Distinct(StringComparer.Ordinal).Count() == Sources.Count, "DuplicateSource");
        var sources = Sources.Select(s => s.Id).ToHashSet(StringComparer.Ordinal);
        Require(Sources.All(s => Key(s.Id, 80)) && VatRates!.All(v => v is not null && Key(v.Id, 80)) && Exemptions!.All(e => e is not null && Key(e.Id, 80)), "InvalidReferenceKey");
        Require(VatRates!.All(v => v is not null && Text(v.Id, 80) && Text(v.Description, 512) && sources.Contains(v.SourceId) && VatCodes.TryGetValue(v.Code, out var expected) && v.Value == expected.Value && v.Treatment == expected.Kind), "InvalidVatDefinition");
        Require(VatRates.Select(v => v.Code).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal).SequenceEqual(VatCodes.Keys.Order(StringComparer.Ordinal)), "IncompleteVatVocabulary");
        Require(VatRates.Select(v => v.Id).Distinct(StringComparer.Ordinal).Count() == VatRates.Count, "DuplicateVatId");
        Require(Exemptions!.All(e => e is not null && Text(e.Id, 80) && Enum.IsDefined(e.Kind) && Text(e.Text, 256) && Text(e.Description, 512) && sources.Contains(e.SourceId)), "InvalidExemptionDefinition");
        Require(Exemptions.Select(e => e.Id).Distinct(StringComparer.Ordinal).Count() == Exemptions.Count, "DuplicateExemptionId");
        Require(Currencies!.All(c => c is not null && c.Code is { Length: 3 } && c.Code.All(x => x is >= 'A' and <= 'Z') && Text(c.Name, 256) && (c.Symbol is null || Text(c.Symbol, 16)) && c.MinorUnits is null or 0 or 1 or 2 or 3 or 4 && Period(c.Period) && (c.WithdrawalPeriod is null || Text(c.WithdrawalPeriod, 40)) && sources.Contains(c.SourceId)), "InvalidCurrencyDefinition");
        Require(Currencies.Select(c => c.Code).Distinct(StringComparer.Ordinal).Count() == Currencies.Count && Currencies.Any(c => c.Code == "PLN" && c.IsActive && c.MinorUnits == 2), "DuplicateOrMissingCurrency");
    }

    private static bool Official(string host) => host is "eli.gov.pl" or "api.sejm.gov.pl" or "www.six-group.com" or "crd.gov.pl" or "ksef.podatki.gov.pl" or "podatki.gov.pl" or "www.podatki.gov.pl" or "www.gov.pl" or "isap.sejm.gov.pl" or "dziennikustaw.gov.pl" or "finanse-arch.mf.gov.pl";
    private static readonly IReadOnlyDictionary<string, (decimal Value, InvoiceTaxTreatmentKind Kind)> VatCodes = new Dictionary<string, (decimal, InvoiceTaxTreatmentKind)>(StringComparer.Ordinal)
    {
        ["23"]=(23, InvoiceTaxTreatmentKind.DomesticTaxable), ["22"]=(22, InvoiceTaxTreatmentKind.DomesticTaxable), ["8"]=(8, InvoiceTaxTreatmentKind.DomesticTaxable), ["7"]=(7, InvoiceTaxTreatmentKind.DomesticTaxable), ["5"]=(5, InvoiceTaxTreatmentKind.DomesticTaxable), ["4"]=(4, InvoiceTaxTreatmentKind.DomesticTaxable), ["3"]=(3, InvoiceTaxTreatmentKind.DomesticTaxable),
        ["0 KR"]=(0, InvoiceTaxTreatmentKind.DomesticZero), ["0 WDT"]=(0, InvoiceTaxTreatmentKind.IntraCommunitySupplyZero), ["0 EX"]=(0, InvoiceTaxTreatmentKind.ExportZero), ["zw"]=(0, InvoiceTaxTreatmentKind.Exempt), ["np I"]=(0, InvoiceTaxTreatmentKind.OutsidePolandOther), ["np II"]=(0, InvoiceTaxTreatmentKind.OutsidePolandArticle100Services), ["oo"]=(0, InvoiceTaxTreatmentKind.DomesticReverseCharge)
    };

    public string CanonicalJson()
    {
        Validate();
        return JsonSerializer.Serialize(this with { Sources = Sources.OrderBy(x => x.Id, StringComparer.Ordinal).ToArray(), VatRates = VatRates.OrderBy(x => x.Id, StringComparer.Ordinal).ToArray(), Exemptions = Exemptions.OrderBy(x => x.Id, StringComparer.Ordinal).ToArray(), Currencies = Currencies.OrderBy(x => x.Code, StringComparer.Ordinal).ToArray() }, Json);
    }
    public string ContentHash() => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(CanonicalJson())));
    public static ReferenceCatalogPackage Read(string json) => JsonSerializer.Deserialize<ReferenceCatalogPackage>(json, Json) ?? throw new ReferenceCatalogException("InvalidPackage");
}

public sealed class ReferenceCatalogException(string code) : Exception(code)
{
    public string Code { get; } = code;
}
