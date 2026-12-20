using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using xKsef.Domain.Products;
using xKsef.Domain.Tenants;
namespace xKsef.Infrastructure.Persistence.Configurations;
public sealed class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> b)
    {
        b.ToTable("Products", t => { t.HasCheckConstraint("CK_Products_Name", "LEN([Name]) > 0"); t.HasCheckConstraint("CK_Products_Code", "[Code] IS NULL OR LEN([Code]) > 0"); t.HasCheckConstraint("CK_Products_Kind", "[Kind] IN ('Product','Service')"); t.HasCheckConstraint("CK_Products_Data", "ISJSON([Data]) = 1"); });
        b.HasKey(x => x.Id); b.Property(x => x.Id).ValueGeneratedNever(); b.HasAlternateKey(x => new { x.TenantId, x.Id });
        b.HasOne<Tenant>().WithMany().HasForeignKey(x => x.TenantId).OnDelete(DeleteBehavior.Restrict);
        b.Property(x => x.Name).HasMaxLength(512); b.Property(x => x.Kind).HasMaxLength(16); b.Property(x => x.Code).HasMaxLength(50).UseCollation("Latin1_General_100_CI_AS_SC"); b.Property(x => x.Gtin).HasMaxLength(20);
        b.HasIndex(x => new { x.TenantId, x.Code }).IsUnique().HasFilter("[Code] IS NOT NULL");
        b.HasIndex(x => new { x.TenantId, x.IsActive, x.Name, x.Id }); b.HasIndex(x => new { x.TenantId, x.Gtin, x.Id }); b.HasIndex(x => new { x.TenantId, x.Name, x.Id });
        SalesInvoiceJson.Map(b.Property(x => x.Data));
        b.Property(x => x.RowVersion).IsRowVersion(); b.Property(x => x.CreatedBy).HasMaxLength(450); b.Property(x => x.UpdatedBy).HasMaxLength(450);
        SalesInvoiceJson.Map(b.Property(x => x.CreationSource));
        b.ToTable(t => t.HasCheckConstraint("CK_Products_CreationSource", "[CreationSource] IS NULL OR ISJSON([CreationSource]) = 1"));
        b.Property(x => x.CreationHashVersion).HasMaxLength(32); b.Property(x => x.CreationPayloadHash).HasColumnType("binary(32)");
        b.HasMany(x => x.Prices).WithOne().HasForeignKey(x => new { x.TenantId, x.ProductId }).HasPrincipalKey(x => new { x.TenantId, x.Id }).OnDelete(DeleteBehavior.Restrict);
    }
}
public sealed class ProductPriceConfiguration : IEntityTypeConfiguration<ProductPrice>
{
    public void Configure(EntityTypeBuilder<ProductPrice> b)
    {
        b.ToTable("ProductPrices", t => { t.HasCheckConstraint("CK_ProductPrices_Amount", "[Amount] >= 0"); t.HasCheckConstraint("CK_ProductPrices_Basis", "[PriceBasis] IN (0,1)"); });
        b.HasKey(x => new { x.TenantId, x.ProductId, x.Currency }); b.Property(x => x.Currency).HasMaxLength(3); b.Property(x => x.Amount).HasPrecision(22,8); SalesInvoiceJson.Map(b.Property(x => x.CurrencyReference));
    }
}
