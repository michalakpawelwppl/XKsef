using System.Text.Json.Serialization;
using xKsef.Domain.ReferenceData;

namespace xKsef.Domain.SalesInvoices;

[Flags]
public enum ProductSourceGroups { None = 0, Name = 1, Identity = 2, Vat = 4, Exemption = 8, Annex15 = 16, Price = 32, All = 63 }
public sealed record ProductSourceGroup<T>(string SourceVersion, T Value);
public sealed record ProductIdentitySource(string? Code, string? Unit, string? Gtin, string? Pkwiu, string? Cn, string? Pkob, string? Gtu, InvoiceProcedureCode? Procedure);
public sealed record ProductVatSource(string? ProductTaxCode, string? TaxCode, InvoiceTaxTreatmentData? TaxTreatment, ReferenceValueSnapshot? Reference, string Origin, ReferenceValueSnapshot? ProductReference = null);
public sealed record ProductExemptionSource(string ProductMode, string Mode, InvoiceExemptionBasisData? Basis, string? ReferenceId, ReferenceValueSnapshot? Reference, string Origin, InvoiceExemptionBasisData? ProductBasis = null, string? ProductReferenceId = null, ReferenceValueSnapshot? ProductReference = null);
public sealed record ProductPriceSource(string Currency, bool HasEntry, decimal? Amount, PriceBasis? PriceBasis, ReferenceValueSnapshot? CurrencyReference);

// Every member is immutable; no catalog description, price list or mutable collection is retained.
public sealed record ProductSourceSnapshot(int Format, Guid ProductId, ProductSourceGroup<string> Name, ProductSourceGroup<ProductIdentitySource> Identity,
    ProductSourceGroup<ProductVatSource> Vat, ProductSourceGroup<ProductExemptionSource> Exemption, ProductSourceGroup<QualificationValue> Annex15, ProductSourceGroup<ProductPriceSource> Price)
{
    public void Validate(Guid? productId)
    {
        if (Format != 1 || ProductId == Guid.Empty || ProductId != productId || Name is null || Identity is null || Vat is null || Exemption is null || Annex15 is null || Price is null
            || Name.Value is not { Length: > 0 and <= 512 } || Identity.Value is null || Vat.Value is null || Exemption.Value is null || Price.Value is null
            || !Enum.IsDefined(Annex15.Value) || Price.Value.Currency is not { Length: 3 } || Price.Value.Currency.Any(c => c is < 'A' or > 'Z')
            || Vat.Value.Origin is not ("Product" or "User" or "Company" or "System" or "Explicit" or "None") || Exemption.Value.Origin is not ("Product" or "User" or "Company" or "System" or "Explicit")
            || Exemption.Value.Mode is not ("Inherit" or "None" or "Explicit") || Exemption.Value.ProductMode is not ("Inherit" or "None" or "Explicit")
            || Price.Value.HasEntry != (Price.Value.Amount is not null && Price.Value.PriceBasis is not null)
            || !Price.Value.HasEntry && (Price.Value.Amount is not null || Price.Value.PriceBasis is not null)) throw new ArgumentException("Invalid product source snapshot.");
        foreach (var version in new[] { Name.SourceVersion, Identity.SourceVersion, Vat.SourceVersion, Exemption.SourceVersion, Annex15.SourceVersion, Price.SourceVersion }) ValidateVersion(version);
        if (Price.Value.HasEntry) xKsef.Domain.Products.ProductPrice.Validate(Price.Value.Amount!.Value, Price.Value.PriceBasis!.Value);
    }
    public static void ValidateVersion(string? version)
    {
        Span<byte> decoded = stackalloc byte[8];
        if (version is null || !Convert.TryFromBase64String(version, decoded, out var count) || count != 8 || Convert.ToBase64String(decoded) != version) throw new ArgumentException("Expected an eight-byte version.");
    }
    public ProductSourceSnapshot Merge(ProductSourceSnapshot source, ProductSourceGroups groups)
    {
        if (source.ProductId != ProductId || (groups & ~ProductSourceGroups.All) != 0 || groups.HasFlag(ProductSourceGroups.Vat) != groups.HasFlag(ProductSourceGroups.Exemption)) throw new ArgumentException("Invalid source groups.");
        return this with { Name = groups.HasFlag(ProductSourceGroups.Name) ? source.Name : Name, Identity = groups.HasFlag(ProductSourceGroups.Identity) ? source.Identity : Identity,
            Vat = groups.HasFlag(ProductSourceGroups.Vat) ? source.Vat : Vat, Exemption = groups.HasFlag(ProductSourceGroups.Exemption) ? source.Exemption : Exemption,
            Annex15 = groups.HasFlag(ProductSourceGroups.Annex15) ? source.Annex15 : Annex15, Price = groups.HasFlag(ProductSourceGroups.Price) ? source.Price : Price };
    }
}

// Request-only instructions. Persisted line images never contain these commands.
public sealed record ProductSelectionContext(Guid Id, int Format, Guid TenantId, string ActorId, Guid? InvoiceId, string? InvoiceVersion, string Currency,
    long CatalogSequence, string CatalogVersion, string CatalogIntegrity, string? CompanyVersion, string? UserVersion);
public sealed record ProductSourceSelection(Guid StepId, Guid ContextId, string Kind, Guid ProductId, string ProductVersion, ProductSourceGroups Groups,
    string ResultDigest, string? ExplicitTaxCode = null, string? CreationIdentity = null);
public sealed record ProductCopySource(Guid LineId, Guid? CopySourceLineId, IReadOnlyList<ProductSourceSelection> Steps,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] Guid? OriginLineId = null);

public static class ProductSourceMapping
{
    public static SalesInvoiceLineInput Propose(SalesInvoiceLineInput line, ProductSourceSnapshot source, string kind, ProductSourceGroups groups)
    {
        source.Validate(source.ProductId);
        if (kind is not ("Select" or "LinkCreated" or "Refresh")) throw new ArgumentException("Invalid source intent.");
        if (kind == "LinkCreated") return line with { SourceProductId = source.ProductId, ProductSourceSnapshot = source };
        if (kind == "Select") groups = ProductSourceGroups.All;
        var result = line;
        if (groups.HasFlag(ProductSourceGroups.Name)) result = result with { Description = source.Name.Value };
        if (groups.HasFlag(ProductSourceGroups.Identity))
        {
            var x = source.Identity.Value;
            result = result with { ProductCode = x.Code, Unit = x.Unit, Gtin = x.Gtin, Pkwiu = x.Pkwiu, Cn = x.Cn, Pkob = x.Pkob, Gtu = x.Gtu, Procedure = x.Procedure };
        }
        if (groups.HasFlag(ProductSourceGroups.Vat))
        {
            var vat = source.Vat.Value; var basis = source.Exemption.Value;
            result = result with { TaxCode = vat.TaxCode ?? line.TaxCode, TaxTreatment = vat.TaxTreatment, VatReference = vat.Reference, TaxSelectionOrigin = "Explicit",
                ExemptionMode = basis.Mode, ExemptionBasis = basis.Basis, ExemptionReferenceId = basis.ReferenceId, ExemptionReference = basis.Reference };
        }
        if (groups.HasFlag(ProductSourceGroups.Annex15)) result = result with { Annex15 = new() { Value = source.Annex15.Value, Source = source.Annex15.Value == QualificationValue.Unknown ? QualificationSource.Unresolved : QualificationSource.UserProposed } };
        if (groups.HasFlag(ProductSourceGroups.Price)) result = result with { UnitPrice = source.Price.Value.Amount, PriceBasis = source.Price.Value.PriceBasis ?? line.PriceBasis };
        return result with { Quantity = kind == "Select" ? line.Quantity ?? 1m : line.Quantity, SourceProductId = source.ProductId,
            ProductSourceSnapshot = kind == "Refresh" ? (line.ProductSourceSnapshot ?? throw new ArgumentException("Refresh requires an existing source.")).Merge(source, groups) : source };
    }
}
