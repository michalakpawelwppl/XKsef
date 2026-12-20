using xKsef.Contracts.SalesInvoices;
using xKsef.Domain.SalesInvoices;

namespace xKsef.Application.SalesInvoices;

public static partial class SalesInvoiceContractMapper
{
    public static ProductSelectionContext Context(ProductSelectionContextDto x) => new(x.Id, x.Format, x.TenantId, x.ActorId, x.InvoiceId, x.InvoiceVersion, x.Currency, x.CatalogSequence, x.CatalogVersion, x.CatalogIntegrity, x.CompanyVersion, x.UserVersion);
    public static ProductSelectionContextDto Context(ProductSelectionContext x) => new(x.Id, x.Format, x.TenantId, x.ActorId, x.InvoiceId, x.InvoiceVersion, x.Currency, x.CatalogSequence, x.CatalogVersion, x.CatalogIntegrity, x.CompanyVersion, x.UserVersion);
    public static ProductSourceSelection Selection(ProductSourceSelectionDto x) => new(x.StepId, x.ContextId, x.Kind, x.ProductId, x.ProductVersion, SelectionGroups(x.Kind, x.Groups), x.ResultDigest, x.ExplicitTaxCode, x.CreationIdentity);
    public static ProductSourceSelectionDto Selection(ProductSourceSelection x) => new(x.StepId, x.ContextId, x.Kind, x.ProductId, x.ProductVersion, x.Kind == "Refresh" ? Groups(x.Groups) : [], x.ResultDigest, x.ExplicitTaxCode, x.CreationIdentity);
    public static ProductSourceGroups SelectionGroups(string kind, IReadOnlyList<string> groups) => (kind is "Select" or "LinkCreated") && groups is { Count: 0 } ? ProductSourceGroups.All : Groups(groups);
    public static ProductSourceGroups Groups(IReadOnlyList<string> groups)
    {
        if (groups is null || groups.Count > 6 || groups.Distinct(StringComparer.Ordinal).Count() != groups.Count) throw new ArgumentException("Invalid source groups.");
        var result = ProductSourceGroups.None;
        foreach (var name in groups)
        {
            if (name is not ("Name" or "Identity" or "Vat" or "Exemption" or "Annex15" or "Price")) throw new ArgumentException("Invalid source group.");
            result |= Enum.Parse<ProductSourceGroups>(name);
        }
        if (result.HasFlag(ProductSourceGroups.Vat) != result.HasFlag(ProductSourceGroups.Exemption)) throw new ArgumentException("VAT and exemption form an atomic group.");
        return result;
    }
    public static string[] Groups(ProductSourceGroups groups) => new[] { ProductSourceGroups.Name, ProductSourceGroups.Identity, ProductSourceGroups.Vat, ProductSourceGroups.Exemption, ProductSourceGroups.Annex15, ProductSourceGroups.Price }.Where(g => groups.HasFlag(g)).Select(g => g.ToString()).ToArray();
    public static ProductSourceSnapshot? Source(ProductSourceSnapshotDto? x)
    {
        if (x is null) return null;
        if (x.Name is null || x.Identity?.Value is null || x.Vat?.Value is null || x.Exemption?.Value is null || x.Annex15 is null || x.Price?.Value is null) throw new ArgumentException("Incomplete product source.");
        var i = x.Identity.Value; var v = x.Vat.Value; var e = x.Exemption.Value; var p = x.Price.Value;
        var source = new ProductSourceSnapshot(x.Format, x.ProductId, new(x.Name.SourceVersion, x.Name.Value), new(x.Identity.SourceVersion, new(i.Code, i.Unit, i.Gtin, i.Pkwiu, i.Cn, i.Pkob, i.Gtu, (InvoiceProcedureCode?)i.Procedure)),
            new(x.Vat.SourceVersion, new(v.ProductTaxCode, v.TaxCode, TaxTreatment(v.TaxTreatment), Reference(v.Reference), v.Origin, Reference(v.ProductReference))),
            new(x.Exemption.SourceVersion, new(e.ProductMode, e.Mode, Basis(e.Basis), e.ReferenceId, Reference(e.Reference), e.Origin, Basis(e.ProductBasis), e.ProductReferenceId, Reference(e.ProductReference))), new(x.Annex15.SourceVersion, (QualificationValue)x.Annex15.Value),
            new(x.Price.SourceVersion, new(p.Currency, p.HasEntry, p.Amount?.Value, (PriceBasis?)p.PriceBasis, Reference(p.CurrencyReference))));
        source.Validate(x.ProductId); return source;
    }
    public static ProductSourceSnapshotDto? Source(ProductSourceSnapshot? x)
    {
        if (x is null) return null;
        var i = x.Identity.Value; var v = x.Vat.Value; var e = x.Exemption.Value; var p = x.Price.Value;
        return new(x.Format, x.ProductId, new(x.Name.SourceVersion, x.Name.Value), new(x.Identity.SourceVersion, new(i.Code, i.Unit, i.Gtin, i.Pkwiu, i.Cn, i.Pkob, i.Gtu, (int?)i.Procedure)),
            new(x.Vat.SourceVersion, new(v.ProductTaxCode, v.TaxCode, TaxTreatment(v.TaxTreatment), Reference(v.Reference), v.Origin, Reference(v.ProductReference))),
            new(x.Exemption.SourceVersion, new(e.ProductMode, e.Mode, Basis(e.Basis), e.ReferenceId, Reference(e.Reference), e.Origin, Basis(e.ProductBasis), e.ProductReferenceId, Reference(e.ProductReference))), new(x.Annex15.SourceVersion, (int)x.Annex15.Value),
            new(x.Price.SourceVersion, new(p.Currency, p.HasEntry, Exact(p.Amount), (int?)p.PriceBasis, Reference(p.CurrencyReference))));
    }
}
