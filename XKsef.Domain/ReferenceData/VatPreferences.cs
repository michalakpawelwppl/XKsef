using xKsef.Domain.SalesInvoices;

namespace xKsef.Domain.ReferenceData;

public sealed record ReferenceValueSnapshot(long Sequence, string Version, string EntryId, string Value, string Origin);
public sealed record VatPreferences(IReadOnlyList<string>? EnabledCodes = null, IReadOnlyList<string>? Order = null, string? DefaultCode = null, string ExemptionMode = "Inherit", InvoiceExemptionBasisData? Exemption = null, string? ExemptionId = null, ReferenceValueSnapshot? ExemptionSource = null);
public sealed record EffectiveVatPreferences(IReadOnlyList<string> Codes, string? DefaultCode, string DefaultOrigin, InvoiceExemptionBasisData? Exemption, string ExemptionOrigin, string? ExemptionId, ReferenceValueSnapshot? ExemptionSource = null);

public static class VatPreferenceResolver
{
    public static (string? Code, string Origin, string Mode, InvoiceExemptionBasisData? Basis, string? BasisId, ReferenceValueSnapshot? BasisSource, string BasisOrigin) ResolveProduct(EffectiveVatPreferences effective, xKsef.Domain.Products.ProductData product, string? explicitCode)
    {
        var code = explicitCode ?? product.DefaultTaxCode ?? effective.DefaultCode;
        var origin = explicitCode is not null ? "Explicit" : product.DefaultTaxCode is not null ? "Product" : effective.DefaultOrigin;
        if (code is not null && !effective.Codes.Contains(code))
        {
            if (explicitCode is not null) throw new ReferenceCatalogException("VatCodeUnavailable");
            code = null; // A concrete unavailable product VAT never falls back to another preference.
        }
        var own = product.ExemptionMode != "Inherit";
        return (code, origin, product.ExemptionMode, code == "zw" ? own ? product.ExemptionMode == "Explicit" ? product.Exemption : null : effective.Exemption : null,
            code == "zw" ? own ? product.ExemptionId : effective.ExemptionId : null,
            code == "zw" ? own ? product.ExemptionReference : effective.ExemptionSource : null, own ? "Product" : effective.ExemptionOrigin);
    }
    public static void Validate(VatPreferences p, IReadOnlyList<string> codes, bool company)
    {
        bool ValidList(IReadOnlyList<string>? xs) => xs is null || xs.Count <= codes.Count && xs.Distinct(StringComparer.Ordinal).Count() == xs.Count && xs.All(codes.Contains);
        if (!ValidList(p.EnabledCodes) || !ValidList(p.Order) || !company && p.EnabledCodes is not null || p.DefaultCode is not null && !codes.Contains(p.DefaultCode)
            || p.ExemptionMode is not ("Inherit" or "None" or "Explicit") || p.ExemptionId is { Length: > 80 }
            || p.Exemption is { } e && (e.Kind is null || !Enum.IsDefined(e.Kind.Value) || string.IsNullOrWhiteSpace(e.Text) || e.Text.Length > 256)
            || p.ExemptionMode != "Explicit" && (p.Exemption is not null || p.ExemptionId is not null)
            || p.ExemptionMode == "Explicit" && p.Exemption is null && p.ExemptionId is null
            || company && p.DefaultCode is not null && p.EnabledCodes is not null && !p.EnabledCodes.Contains(p.DefaultCode))
            throw new ReferenceCatalogException("InvalidVatPreferences");
    }

    public static EffectiveVatPreferences Resolve(IReadOnlyList<string> codes, VatPreferences? company, VatPreferences? user)
    {
        var enabled = company?.EnabledCodes ?? codes;
        var order = (user?.Order ?? company?.Order ?? codes).Concat(company?.Order ?? codes).Concat(codes).Distinct(StringComparer.Ordinal).Where(enabled.Contains).ToArray();
        var candidates = new[] { (user?.DefaultCode, "User"), (company?.DefaultCode, "Company"), ("23", "System") };
        var selected = candidates.FirstOrDefault(x => x.Item1 is not null && enabled.Contains(x.Item1));
        var basis = user is { ExemptionMode: not "Inherit" } ? user : company;
        return new(order, selected.Item1, selected.Item2 ?? "None", basis is { ExemptionMode: "Explicit" } ? basis.Exemption : null,
            user is { ExemptionMode: not "Inherit" } ? "User" : company is { ExemptionMode: not "Inherit" } ? "Company" : "System", basis?.ExemptionId, basis?.ExemptionSource);
    }
}
