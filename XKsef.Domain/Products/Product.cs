using xKsef.Domain.ReferenceData;
using xKsef.Domain.SalesInvoices;
namespace xKsef.Domain.Products;

public sealed record ProductData
{
    public string Name { get; init; } = "";
    public string Kind { get; init; } = "Product";
    public string? Code { get; init; }
    public string? Unit { get; init; }
    public string? Description { get; init; }
    public string? Gtin { get; init; }
    public string? Pkwiu { get; init; }
    public string? Cn { get; init; }
    public string? Pkob { get; init; }
    public string? Gtu { get; init; }
    public InvoiceProcedureCode? Procedure { get; init; }
    public QualificationValue Annex15 { get; init; }
    public string? DefaultTaxCode { get; init; }
    public string ExemptionMode { get; init; } = "Inherit";
    public string? ExemptionId { get; init; }
    public InvoiceExemptionBasisData? Exemption { get; init; }
    public ReferenceValueSnapshot? VatReference { get; init; }
    public ReferenceValueSnapshot? ExemptionReference { get; init; }
    public ProductData Normalize()
    {
        static string? Text(string? s) => string.IsNullOrWhiteSpace(s) ? null : s.Trim();
        var d = this with { Name = Name?.Trim() ?? "", Code = Text(Code), Unit = Text(Unit), Description = Text(Description), Gtin = Text(Gtin), Pkwiu = Text(Pkwiu), Cn = Text(Cn), Pkob = Text(Pkob), Gtu = Text(Gtu) };
        if (d.Name.Length is 0 or > 512 || d.Kind is not ("Product" or "Service")) throw new ProductException("InvalidProduct", "name");
        foreach (var (value, limit, field) in new[] { (d.Code,50,"code"), (d.Unit,256,"unit"), (d.Description,4000,"description"), (d.Gtin,20,"gtin"), (d.Pkwiu,50,"pkwiu"), (d.Cn,50,"cn"), (d.Pkob,50,"pkob"), (d.Gtu,6,"gtu") })
            if (value?.Length > limit) throw new ProductException("TextTooLong", field);
        if (!Enum.IsDefined(d.Annex15) || d.Procedure is {} procedure && !Enum.IsDefined(procedure)) throw new ProductException("InvalidEnum");
        if (d.ExemptionMode is not ("Inherit" or "None" or "Explicit") || d.ExemptionId?.Length > 80 || d.Exemption is {} basis && (basis.Version != 1 || basis.Kind is null || !Enum.IsDefined(basis.Kind.Value) || string.IsNullOrWhiteSpace(basis.Text) || basis.Text.Length > 256)
            || d.ExemptionMode != "Explicit" && (d.Exemption is not null || d.ExemptionId is not null) || d.ExemptionMode == "Explicit" && d.Exemption is null && d.ExemptionId is null) throw new ProductException("InvalidExemption", "exemption");
        return d;
    }
}
public sealed class Product
{
    public Guid Id { get; set; }
    public Guid TenantId { get; set; }
    public ProductData Data { get; set; } = new();
    public string Name { get; set; } = "";
    public string Kind { get; set; } = "Product";
    public string? Code { get; set; }
    public string? Gtin { get; set; }
    public bool IsActive { get; set; } = true;
    public string CreatedBy { get; set; } = "";
    public string UpdatedBy { get; set; } = "";
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
    public byte[] RowVersion { get; set; } = [];
    public ProductCreationSource? CreationSource { get; set; }
    public string CreationHashVersion { get; set; } = "product-create/v1";
    public byte[] CreationPayloadHash { get; set; } = [];
    public List<ProductPrice> Prices { get; set; } = [];
}
public sealed record ProductCreationSource(string Kind, Guid? InvoiceId, Guid LineId, string? InvoiceVersion);
public sealed class ProductPrice
{
    public Guid TenantId { get; set; }
    public Guid ProductId { get; set; }
    public string Currency { get; set; } = "";
    public decimal Amount { get; set; }
    public PriceBasis PriceBasis { get; set; }
    public ReferenceValueSnapshot? CurrencyReference { get; set; }
    public static void Validate(decimal amount, PriceBasis basis)
    {
        if (amount < 0 || amount >= 100000000000000m || decimal.Round(amount,8) != amount || !Enum.IsDefined(basis)) throw new ProductException("InvalidPrice", "prices");
    }
}
public sealed class ProductException(string code, string? field = null, bool conflict = false) : Exception(code)
{
    public string Code { get; } = code;
    public string? Field { get; } = field;
    public bool Conflict { get; } = conflict;
}
