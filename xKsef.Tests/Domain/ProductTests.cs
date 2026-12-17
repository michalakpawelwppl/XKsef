using xKsef.Domain.Products;
using xKsef.Domain.SalesInvoices;
using xKsef.Application.Tenants;
using xKsef.Domain.Tenants;
namespace xKsef.Tests.Domain;
public sealed class ProductTests
{
    [Theory]
    [InlineData(null,null)] [InlineData("",null)] [InlineData("  ",null)] [InlineData("\tX\u00a0","X")] [InlineData(" A b ","A b")]
    public void CodeNormalization(string? raw,string? expected) => Assert.Equal(expected,new ProductData{Name="Name",Code=raw}.Normalize().Code);
    [Theory]
    [InlineData("0",true)] [InlineData("1.12345678",true)] [InlineData("99999999999999.99999999",true)] [InlineData("-1",false)] [InlineData("100000000000000",false)] [InlineData("0.000000001",false)]
    public void PricePrecision(string text,bool valid)
    { var amount=decimal.Parse(text,System.Globalization.CultureInfo.InvariantCulture); if(valid) ProductPrice.Validate(amount,PriceBasis.Net); else Assert.Throws<ProductException>(()=>ProductPrice.Validate(amount,PriceBasis.Net)); }
    [Theory]
    [InlineData("", "Product")] [InlineData("Name","Unknown")]
    public void InvalidRequiredData(string name,string kind) => Assert.Throws<ProductException>(()=>new ProductData{Name=name,Kind=kind}.Normalize());
    [Fact] public void LengthAndEnumLimits()
    { Assert.Throws<ProductException>(()=>new ProductData{Name="N",Code=new string('x',51)}.Normalize()); Assert.Throws<ProductException>(()=>new ProductData{Name="N",Annex15=(QualificationValue)99}.Normalize()); Assert.Throws<ProductException>(()=>ProductPrice.Validate(1,(PriceBasis)99)); }
    [Theory]
    [InlineData("Admin","Products.Read",true)] [InlineData("Admin","Products.Write",true)] [InlineData("Admin","Products.ChangeActiveStatus",true)]
    [InlineData("User","Products.Read",true)] [InlineData("User","Products.Write",false)] [InlineData("User","Products.ChangeActiveStatus",false)]
    public void CatalogRightsAreIndependentOfInvoiceRead(string role,string permission,bool expected)
    { var overrides=new Dictionary<string,TenantPermissionOverrideValue>{{TenantPermissions.SalesInvoicesRead,TenantPermissionOverrideValue.Deny}}; Assert.Equal(expected,TenantPermissionPolicy.Allows([role],overrides,permission)); overrides[permission]=TenantPermissionOverrideValue.Allow; Assert.True(TenantPermissionPolicy.Allows([role],overrides,permission)); overrides[TenantPermissions.ProductsRead]=TenantPermissionOverrideValue.Deny; Assert.False(TenantPermissionPolicy.Allows([role],overrides,permission)); }
}
