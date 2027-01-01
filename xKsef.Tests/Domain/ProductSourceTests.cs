using System.Text.Json;
using xKsef.Application.SalesInvoices;
using xKsef.Application.SalesInvoices.Operations;
using xKsef.Domain.ReferenceData;
using xKsef.Domain.SalesInvoices;
using xKsef.Domain.SalesInvoices.Calculation;
using xKsef.Domain.SalesInvoices.History;
using xKsef.Domain.SalesInvoices.Operations;

namespace xKsef.Tests.Domain;

public sealed class ProductSourceTests
{
    internal static ProductSourceSnapshot Source(string version = "AAAAAAAAAAE=", decimal? amount = 0, PriceBasis basis = PriceBasis.Gross) => new(1, Guid.Parse("bb000000-0000-0000-0000-000000000001"), new(version, "Product name"), new(version, new(null, null, null, null, null, null, null, null)),
        new(version, new("23", "23", null, new(2,"edition","23","23","Product"), "Product")), new(version, new("None","None",null,null,null,"Product")), new(version,QualificationValue.No), new(version,new("PLN",amount is not null,amount,amount is null ? null : basis,null)));
    [Theory]
    [InlineData(null, 1)] [InlineData("0", 0)] [InlineData("-1", -1)] [InlineData("0.125", 0.125)]
    public void SelectMapsAllNullsAndPreservesQuantityDiscountDate(string? quantity, decimal expected)
    {
        var discount = new InvoiceDiscount(DiscountKind.UnitAmount, 100);
        var line = new SalesInvoiceLineInput { Id=Guid.NewGuid(),Description="old",Unit="old",Quantity=quantity is null ? null : decimal.Parse(quantity,System.Globalization.CultureInfo.InvariantCulture),UnitPrice=123,PriceBasis=PriceBasis.Net,ProductCode="old",Gtin="old",Pkwiu="old",Cn="old",Pkob="old",Gtu="old",Procedure=InvoiceProcedureCode.IED,Discount=discount,SaleDate=new(2026,1,1) };
        var result=ProductSourceMapping.Propose(line,Source(),"Select",ProductSourceGroups.All);
        Assert.Equal(expected,result.Quantity);Assert.Equal("Product name",result.Description);Assert.Null(result.Unit);Assert.Null(result.ProductCode);Assert.Null(result.Gtin);Assert.Null(result.Pkwiu);Assert.Null(result.Cn);Assert.Null(result.Pkob);Assert.Null(result.Gtu);Assert.Null(result.Procedure);
        Assert.Equal(0,result.UnitPrice);Assert.Equal(PriceBasis.Gross,result.PriceBasis);Assert.Equal(discount,result.Discount);Assert.Equal(line.SaleDate,result.SaleDate);Assert.Equal(QualificationSource.UserProposed,result.Annex15.Source);Assert.Null(result.Annex15.ConfirmedAt);
    }
    [Theory] [InlineData(PriceBasis.Net)] [InlineData(PriceBasis.Gross)]
    public void MissingPriceIsNotZeroAndKeepsExistingBasis(PriceBasis basis)
    {
        var result=ProductSourceMapping.Propose(new(){PriceBasis=basis,UnitPrice=30},Source(amount:null),"Select",ProductSourceGroups.All);
        Assert.Null(result.UnitPrice);Assert.Equal(basis,result.PriceBasis);Assert.False(result.ProductSourceSnapshot!.Price.Value.HasEntry);
    }
    [Fact] public void LinkCreatedPreservesEveryEditableFieldIncludingNullQuantity()
    {
        var line=new SalesInvoiceLineInput{Id=Guid.NewGuid(),Description="local",Quantity=null,UnitPrice=88,TaxCode="8",Discount=new(DiscountKind.Amount,3),ExemptionMode="Inherit",Annex15=new(){Value=QualificationValue.No,Source=QualificationSource.UserConfirmed}};
        var linked=ProductSourceMapping.Propose(line,Source(),"LinkCreated",ProductSourceGroups.All);
        Assert.Equal(line,linked with {SourceProductId=null,ProductSourceSnapshot=null});
        var invoice=SalesInvoice.Create(Guid.NewGuid(),new(){Lines=[line],Fa3=new(){Qualifications=SalesInvoiceSnapshotTestData.ConfirmedQualifications()}},"actor",DateTimeOffset.UtcNow,new());var before=invoice.ToDraft();
        invoice.UpdateDraft(before with {Lines=[ProductSourceMapping.Propose(before.Lines[0],Source(),"LinkCreated",ProductSourceGroups.All)]},"actor",DateTimeOffset.UtcNow.AddMinutes(1),new());var after=invoice.ToDraft();
        Assert.Equal(before.Lines[0],after.Lines[0] with {SourceProductId=null,ProductSourceSnapshot=null});Assert.Equal(before.Fa3.Qualifications,after.Fa3.Qualifications);
    }
    [Fact] public void RefreshChangesOnlyRequestedGroupAndItsVersion()
    {
        var old=Source();var current=Source("AAAAAAAAAAI=",45);var line=new SalesInvoiceLineInput{Description="manual",UnitPrice=9,SourceProductId=old.ProductId,ProductSourceSnapshot=old};
        var result=ProductSourceMapping.Propose(line,current,"Refresh",ProductSourceGroups.Name);
        Assert.Equal("Product name",result.Description);Assert.Equal(9,result.UnitPrice);Assert.Equal(current.Name,result.ProductSourceSnapshot!.Name);Assert.Equal(old.Price,result.ProductSourceSnapshot.Price);
        Assert.Throws<ArgumentException>(()=>old.Merge(current,ProductSourceGroups.Vat));
    }
    [Theory] [InlineData(VatCalculationMethod.PerLineNet)] [InlineData(VatCalculationMethod.PerLineGross)] [InlineData(VatCalculationMethod.ByNetTotals)] [InlineData(VatCalculationMethod.ByGrossTotals)]
    public void MetadataLeavesFinancialResultsUnchanged(VatCalculationMethod method)
    {
        var draft=new SalesInvoiceDraft{VatMethod=method,Lines=[new(){Id=Guid.NewGuid(),Quantity=3.123456m,UnitPrice=8.12345678m,Discount=new(DiscountKind.Percent,12.34m)}]};
        var after=draft with {Lines=[draft.Lines[0] with {SourceProductId=Source().ProductId,ProductSourceSnapshot=Source()}]};
        Assert.Equal(JsonSerializer.Serialize(new SalesInvoiceCalculator().Calculate(draft)),JsonSerializer.Serialize(new SalesInvoiceCalculator().Calculate(after)));
    }
    [Fact] public void V4IncludesInstructionsAndRejectsLegacyReplayVersions()
    {
        var draft=new SalesInvoiceDraft{Lines=[new(){Id=Guid.NewGuid(),SourceProductId=Source().ProductId,ProductSourceSnapshot=Source()}]};
        SalesInvoiceOperationCommand Command(SalesInvoiceDraft d)=>new(Guid.NewGuid(),Guid.NewGuid(),Guid.Parse("cc000000-0000-0000-0000-000000000001"),"actor",SalesInvoiceOperationKind.Create,null,d);
        var command=Command(draft);Assert.Equal("sales-invoice/v4",SalesInvoiceOperationHash.VersionFor(command));
        foreach(var version in new[]{"sales-invoice/v1","sales-invoice/v2","sales-invoice/v3"})Assert.Throws<SalesInvoiceOperationConflictException>(()=>SalesInvoiceOperationHash.Compute(command,version));
        Assert.NotEqual(SalesInvoiceOperationHash.Compute(command),SalesInvoiceOperationHash.Compute(command with {Parameters=draft with {Lines=[draft.Lines[0] with {CopySourceLineId=Guid.NewGuid()}]}}));
    }
    [Fact] public void V4BindsIndependentCopyOriginWhileLegacyRecipeJsonRemainsUnchanged()
    {
        var id=Guid.NewGuid();var recipe=new ProductCopySource(id,null,[]);var json=JsonSerializer.Serialize(recipe);
        Assert.DoesNotContain("OriginLineId",json);var restored=JsonSerializer.Deserialize<ProductCopySource>(json)!;Assert.Null(restored.OriginLineId);
        var origin=Guid.NewGuid();var draft=new SalesInvoiceDraft{Lines=[new(){Id=Guid.NewGuid(),CopySourceLineId=id}],ProductCopySources=[recipe]};
        var command=new SalesInvoiceOperationCommand(Guid.NewGuid(),Guid.NewGuid(),Guid.NewGuid(),"actor",SalesInvoiceOperationKind.Create,null,draft);
        var frozen=draft with {ProductCopySources=[recipe with {OriginLineId=origin}]};
        Assert.Equal("sales-invoice/v4",SalesInvoiceOperationHash.VersionFor(command with {Parameters=frozen}));
        Assert.NotEqual(SalesInvoiceOperationHash.Compute(command),SalesInvoiceOperationHash.Compute(command with {Parameters=frozen}));
        var dto=new xKsef.Contracts.SalesInvoices.ProductCopySourceDto(id,null,[],origin);
        var mapped=SalesInvoiceContractMapper.ToDomain(new(){ProductCopySources=[dto]});Assert.Equal(origin,mapped.ProductCopySources![0].OriginLineId);
    }
    [Fact] public void HistoricalImageAndDtoRoundTripRetainFrozenSource()
    {
        var source=Source();var draft=new SalesInvoiceDraft{Lines=[new(){Id=Guid.NewGuid(),Quantity=1,UnitPrice=12,SourceProductId=source.ProductId,ProductSourceSnapshot=source}]};
        var restored=SalesInvoiceContractMapper.ToDomain(SalesInvoiceContractMapper.ToDataDto(draft));Assert.Equal(source,restored.Lines[0].ProductSourceSnapshot);
        var invoice=SalesInvoice.Create(Guid.NewGuid(),draft,"actor",DateTimeOffset.UtcNow,new());var history=SalesInvoiceHistoryJson.Read(SalesInvoiceHistoryJson.Capture(invoice));Assert.Equal(2,history.Version);Assert.Equal(source,history.Data.Lines[0].ProductSourceSnapshot);
        foreach(var json in new[]{"{\"format\":\"1\"}","{\"catalogSequence\":\"2\"}"})Assert.Throws<JsonException>(()=>JsonSerializer.Deserialize<xKsef.Contracts.SalesInvoices.ProductSelectionContextDto>(json,new JsonSerializerOptions(JsonSerializerDefaults.Web)));
    }
    [Theory] [InlineData("23","Product")] [InlineData(null,"User")]
    public void ProductPreferenceLevelAndNoneAreExplicit(string? productCode,string origin)
    {
        var effective=VatPreferenceResolver.Resolve(new[]{"23","8","zw"},new(DefaultCode:"zw",ExemptionMode:"Explicit",Exemption:new(){Kind=ExemptionBasisKind.PolishLaw,Text="company"}),new(DefaultCode:"8"));
        var result=VatPreferenceResolver.ResolveProduct(effective,new(){DefaultTaxCode=productCode,ExemptionMode="None"},null);Assert.Equal(origin,result.Origin);Assert.Null(result.Basis);
        var unavailable=VatPreferenceResolver.ResolveProduct(effective with {Codes=new[]{"8"}},new(){DefaultTaxCode="23"},null);Assert.Null(unavailable.Code);
        Assert.Equal("8",VatPreferenceResolver.ResolveProduct(effective,new(){DefaultTaxCode="23"},"8").Code);
    }
    [Fact] public void ContextualProductCreateBodyRemainsInsideTheExistingProductLimit()
    {
        var catalog=xKsef.Infrastructure.ReferenceData.BundledReferenceCatalog.Read();
        var prices=catalog.Currencies.Where(c=>c.IsActive&&c.MinorUnits==2&&xKsef.Domain.ReferenceData.Fa3ReferenceVocabulary.AllowsCurrency(c.Code)&&SalesInvoiceCurrencies.Supports(c.Code)).Select(c=>new xKsef.Contracts.Products.ProductPriceDto(c.Code,new(99999999999999.99999999m),"Gross")).ToArray();
        var data=new xKsef.Contracts.Products.ProductDataDto(new string('Ą',512),Code:new string('I',50),Unit:new string('U',256),Description:new string('Ż',4000),Gtin:new string('1',20),Pkwiu:new string('P',50),Cn:new string('C',50),Pkob:new string('B',50),Gtu:"GTU_01",DefaultTaxCode:"23");
        var request=new xKsef.Contracts.Products.ProductWriteRequest(Guid.Parse("60000000-0000-0000-0000-000000000001"),data,prices);
        var options=new JsonSerializerOptions(JsonSerializerDefaults.Web){DefaultIgnoreCondition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull};
        int Bytes(object value)=>JsonSerializer.SerializeToUtf8Bytes(value,options).Length;
        var before=Bytes(request);var saved=Bytes(request with {CreateSource=new("SavedInvoiceLine",Guid.Parse("60000000-0000-0000-0000-000000000002"),Guid.Parse("60000000-0000-0000-0000-000000000003"),"AAAAAAAAAAE=")});var local=Bytes(request with {CreateSource=new("LocalLine",null,Guid.Parse("60000000-0000-0000-0000-000000000003"),null)});
        Assert.True(saved>before);Assert.True(local>before);Assert.InRange(saved,1,256000);Assert.InRange(local,1,256000);
        var root=new DirectoryInfo(AppContext.BaseDirectory);while(root is not null&&!File.Exists(Path.Combine(root.FullName,"XKsef.slnx")))root=root.Parent;
        File.WriteAllText(Path.Combine(xKsef.Tests.Infrastructure.TestEvidenceDirectory.For("stage6b-implementation"),$"r05-product-create-{Guid.NewGuid():N}.json"),JsonSerializer.Serialize(new{before,saved,local,limit=256000,prices=prices.Length},new JsonSerializerOptions{WriteIndented=true}));
    }
    [Theory]
    [InlineData(false,"349FF3779FBC03112E0D86292634F1D6FF9CC65D09F92BBD2CA57C9FC70C7DE0")]
    [InlineData(true,"2B385FB1846AE00BCC619293B01BFB02F9611F2EDD7DD12CC217072647F71381")]
    public void FrozenV4MatchesIndependentLiteralProjection(bool copy,string expected)
    {
        // Node crypto reproduction and literal preimages: artifacts/stage6b-implementation/frozen-hashes.mjs.
        // Old fields are exactly the existing FrozenV2MatchesIndependentCombinedCommandVectors vector 0.
        var data=new SalesInvoiceDraft{ModelVersion=0,IssuePlace=null,SaleDateMode=null,SalePeriod=null,Participants=null!,Fa3=null!,NumberSeriesId=null,Kind=0,PlannedIssueDate=null,SaleDate=null,Currency="PLN",VatMethod=0,GlobalDiscount=null,GlobalDiscountBasis=0,PdfLanguage=0,Notes=null,Seller=null,Buyer=null,Lines=null!,ExchangeRates=null!,Details=null!,ProductCopySources=copy?[new(Guid.Parse("60000000-0000-0000-0000-000000000003"),null,[])]:[]};
        var command=new SalesInvoiceOperationCommand(Guid.Parse("448eb3ed-625d-47b5-a559-56c709a7292b"),Guid.Parse("20631d91-80da-4b86-839a-1f933351f77d"),Guid.Parse("c8d7dc3f-60a1-4d26-a218-52fb72d0a0ed"),"actor",SalesInvoiceOperationKind.CreateAndApprove,null,new SalesInvoiceSaveApproveInput(data,0));
        Assert.Equal(expected,Convert.ToHexString(SalesInvoiceOperationHash.Compute(command,"sales-invoice/v4")));
    }
}
