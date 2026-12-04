using System.Text.Json;
using xKsef.Domain.SalesInvoices;
using xKsef.Domain.SalesInvoices.Calculation;
using xKsef.Contracts.SalesInvoices;
namespace xKsef.Tests.Domain;
public sealed class SalesInvoice4BATests
{
    public static IEnumerable<object[]> Vectors()
    {
        var root = new DirectoryInfo(AppContext.BaseDirectory);
        while(root is not null && !File.Exists(Path.Combine(root.FullName,"XKsef.slnx"))) root=root.Parent;
        using var json=JsonDocument.Parse(File.ReadAllText(Path.Combine(root!.FullName,"docs","analysis","sales-invoice-4ba-vectors.json")));
        return json.RootElement.GetProperty("cases").EnumerateArray().Select(x=>new object[]{x.GetProperty("id").GetString()!,x.GetRawText()}).ToArray();
    }
    [Theory, MemberData(nameof(Vectors))]
    public void IndependentVectors(string id,string raw)
    {
        using var json=JsonDocument.Parse(raw);var v=json.RootElement;
        decimal? Num(JsonElement e)=>e.ValueKind==JsonValueKind.Null?null:decimal.Parse(e.GetString()!,System.Globalization.CultureInfo.InvariantCulture);
        var lines=v.GetProperty("lines").EnumerateArray().Select(x=>new SalesInvoiceLineInput{Id=Guid.NewGuid(),Quantity=Num(x.GetProperty("quantity")),UnitPrice=Num(x.GetProperty("price")),PriceBasis=(PriceBasis)x.GetProperty("basis").GetInt32(),TaxCode=x.GetProperty("tax").GetString()!,Discount=x.GetProperty("discount") is var d && d.ValueKind!=JsonValueKind.Null?new((DiscountKind)d.GetProperty("kind").GetInt32(),Num(d.GetProperty("value"))!.Value):null}).ToArray();
        var input=new SalesInvoiceDraft{VatMethod=(VatCalculationMethod)v.GetProperty("method").GetInt32(),Lines=lines};
        if(v.TryGetProperty("technicalError",out _)){Assert.Throws<SalesInvoiceValidationException>(()=>new SalesInvoiceCalculator().Calculate(input));return;}
        var r=new SalesInvoiceCalculator().Calculate(input);
        Assert.Equal(Num(v.GetProperty("net")),r.Net);Assert.Equal(Num(v.GetProperty("vat")),r.Vat);Assert.Equal(Num(v.GetProperty("gross")),r.Gross);Assert.True((r.Gross is not null)==r.IsComplete,id);
        if(v.TryGetProperty("lineMoney",out var lm))for(int i=0;i<lines.Length;i++){var found=r.Lines.SingleOrDefault(x=>x.Id==lines[i].Id);if(lm[i].ValueKind==JsonValueKind.Null)Assert.Null(found);else{Assert.NotNull(found);Assert.Equal(Num(lm[i][0]),found.Net);Assert.Equal(Num(lm[i][1]),found.Vat);Assert.Equal(Num(lm[i][2]),found.Gross);}}
        Assert.All(r.Lines,x=>{Assert.Equal(x.Net+x.Vat,x.Gross);Assert.Equal(0,x.VatRoundingAdjustment);});
    }
    [Theory]
    [InlineData(0,0)][InlineData(0,1)][InlineData(1,0)][InlineData(1,1)][InlineData(2,0)][InlineData(2,1)][InlineData(3,0)][InlineData(3,1)]
    public void FractionalUnitDiscountAndRecovery(int method,int basis)
    {
        var price=basis==0?10m:12.3m;var unit=basis==0?1m:1.23m;
        var line=new SalesInvoiceLineInput{Id=Guid.NewGuid(),Quantity=1.5m,UnitPrice=price,PriceBasis=(PriceBasis)basis,Discount=new(DiscountKind.UnitAmount,unit)};
        var draft=new SalesInvoiceDraft{VatMethod=(VatCalculationMethod)method,Lines=[line,line with{Id=Guid.NewGuid(),UnitPrice=null}]};
        var inv=SalesInvoice.Create(Guid.NewGuid(),draft,"actor",DateTimeOffset.UtcNow,new());
        Assert.False(inv.CalculationComplete);Assert.Equal(13.5m,inv.Lines[0].NetAmount);Assert.Null(inv.Lines[1].NetAmount);Assert.Null(inv.GrossAmount);
        Assert.Throws<SalesInvoiceValidationException>(()=>inv.Approve(inv.Revision,"actor",DateTimeOffset.UtcNow,"{}"));
        inv.UpdateDraft(draft with{Lines=[line]},"actor",DateTimeOffset.UtcNow,new());Assert.True(inv.CalculationComplete);Assert.Empty(inv.CalculationIssues);
        inv.UpdateDraft(draft with{Lines=[line with{Discount=new(DiscountKind.UnitAmount,price+.01m)}]},"actor",DateTimeOffset.UtcNow,new());Assert.False(inv.CalculationComplete);Assert.Null(inv.Lines[0].NetAmount);
    }
    [Fact] public void MissingDiscountValueCannotSilentlyBecomeZero()=>Assert.Throws<JsonException>(()=>JsonSerializer.Deserialize<DiscountDto>("{\"Kind\":\"UnitAmount\"}"));

    [Theory]
    [InlineData(0,false)][InlineData(0,true)][InlineData(1,false)][InlineData(1,true)][InlineData(2,false)][InlineData(2,true)]
    public void ZeroAndFullDiscountAllMethodsAndBases(int kind,bool full)
    {
        foreach(var method in Enum.GetValues<VatCalculationMethod>()) foreach(var basis in Enum.GetValues<PriceBasis>())
        {
            decimal price=basis==PriceBasis.Net?10m:12.3m;
            decimal value=!full?0:kind==0?100:kind==1?price*1.5m:price;
            var r=new SalesInvoiceCalculator().Calculate(new(){VatMethod=method,Lines=[new(){Id=Guid.NewGuid(),Quantity=1.5m,UnitPrice=price,PriceBasis=basis,Discount=new((DiscountKind)kind,value)}]});
            Assert.True(r.IsComplete);Assert.Equal(full?0m:15m,r.Net);Assert.Equal(full?0m:3.45m,r.Vat);Assert.Equal(full?0m:18.45m,r.Gross);
        }
    }
    [Fact] public void ZeroInvoiceHasExplicitWarning()
    {
        var invoice=SalesInvoice.Create(Guid.NewGuid(),new(){Lines=[new(){Id=Guid.NewGuid(),Quantity=1,UnitPrice=100,Discount=new(DiscountKind.Percent,100)}]},"actor",DateTimeOffset.UtcNow,new());
        Assert.True(invoice.CalculationComplete);
        Assert.Contains(new xKsef.Application.SalesInvoices.SalesInvoiceIssuanceValidator(new()).Validate(invoice).Warnings,x=>x.Code=="ZeroInvoiceAmount");
    }

    [Fact] public void LargeConvertedGroupUsesExactRationalBase()
    {
        var lines=Enumerable.Range(0,3).Select(_=>new SalesInvoiceLineInput{Id=Guid.NewGuid(),Quantity=.123457m,UnitPrice=90000000000000.00000001m,PriceBasis=PriceBasis.Gross}).ToArray();
        var numerator=System.Numerics.BigInteger.Parse("9000000000000000000001")*123457*3*10000;
        var denominator=System.Numerics.BigInteger.Pow(10,14)*123;
        var cents=System.Numerics.BigInteger.DivRem(numerator,denominator,out var remainder);if(remainder*2>=denominator)cents++;
        var expected=(decimal)cents/100m;
        var result=new SalesInvoiceCalculator().Calculate(new(){VatMethod=VatCalculationMethod.ByNetTotals,Lines=lines});
        Assert.True(result.IsComplete);Assert.Equal(expected,result.Net);
        Assert.Equal(decimal.Round(expected*.23m,2,MidpointRounding.AwayFromZero),result.Vat);
    }
    [Fact] public void UnrepresentableIntermediateDiscountDifferenceHasCorrectMoneyResults()
    {
        var result=new SalesInvoiceCalculator().Calculate(new(){Lines=[new(){Id=Guid.NewGuid(),Quantity=1.123456m,UnitPrice=12345678901234.12345678m,Discount=new(DiscountKind.Percent,.0001m)}]});
        Assert.True(result.IsComplete);Assert.Empty(result.MissingData);
        Assert.Equal(13869813165837.85m,result.Net);Assert.Equal(3190057028142.71m,result.Vat);Assert.Equal(17059870193980.56m,result.Gross);
        Assert.Equal(13869827.03566488340226023168m,Assert.Single(result.Lines).LineDiscount);
    }

    [Theory]
    [InlineData("8",8)][InlineData("5",5)][InlineData("0 KR",0)][InlineData("zw",0)]
    public void DiscountsAcrossRatesAndBases(string code,int rate)
    {
        foreach(var method in Enum.GetValues<VatCalculationMethod>()) foreach(var basis in Enum.GetValues<PriceBasis>()) foreach(var kind in Enum.GetValues<DiscountKind>())
        {
            decimal factor=basis==PriceBasis.Net?1m:1m+rate/100m;
            var r=new SalesInvoiceCalculator().Calculate(new(){VatMethod=method,Lines=[new(){Id=Guid.NewGuid(),Quantity=3,UnitPrice=10m*factor,PriceBasis=basis,TaxCode=code,Discount=new(kind,kind==DiscountKind.Percent?10m:factor)}]});
            decimal net=kind==DiscountKind.Amount?29m:27m;
            Assert.True(r.IsComplete);Assert.Equal(net,r.Net);Assert.Equal(decimal.Round(net*rate/100m,2,MidpointRounding.AwayFromZero),r.Vat);Assert.Equal(r.Net+r.Vat,r.Gross);
        }
    }

    [Theory]
    [InlineData(0,0)][InlineData(0,1)][InlineData(1,0)][InlineData(1,1)][InlineData(2,0)][InlineData(2,1)][InlineData(3,0)][InlineData(3,1)]
    public void ActualLineRangeFailurePreservesOtherLinesAndBlocksApproval(int method,int basis)
    {
        var good = new SalesInvoiceLineInput { Id = Guid.NewGuid(), Quantity = 1, UnitPrice = 100, TaxCode = "0 KR" };
        var bad = good with { Id = Guid.NewGuid(), Quantity = 9999999999999999m, UnitPrice = 99999999999999m, PriceBasis = (PriceBasis)basis };
        var invoice = SalesInvoice.Create(Guid.NewGuid(), new() { VatMethod = (VatCalculationMethod)method, Lines = [good,bad] }, "actor", DateTimeOffset.UtcNow, new());
        Assert.False(invoice.CalculationComplete); Assert.Null(invoice.NetAmount); Assert.Null(invoice.VatAmount); Assert.Null(invoice.GrossAmount); Assert.Null(invoice.VatAmountPln);
        Assert.Equal(100m,invoice.Lines.Single(x=>x.Id==good.Id).GrossAmount); Assert.Null(invoice.Lines.Single(x=>x.Id==bad.Id).GrossAmount);
        Assert.Contains(invoice.CalculationIssues,x=>x.Code=="ArithmeticRange"&&x.Path==$"lines[{bad.Id}]");
        Assert.Throws<SalesInvoiceValidationException>(()=>invoice.Approve(invoice.Revision,"actor",DateTimeOffset.UtcNow,"{}"));
    }

    [Theory]
    [InlineData(0,false)][InlineData(0,true)][InlineData(1,false)][InlineData(1,true)][InlineData(2,false)][InlineData(2,true)][InlineData(3,false)][InlineData(3,true)]
    public void ActualGroupOrDocumentRangeFailureKeepsRepresentableLineResults(int method,bool separateGroups)
    {
        var first = new SalesInvoiceLineInput { Id = Guid.NewGuid(), Quantity = 100, UnitPrice = 50000000000000m, TaxCode = "0 KR" };
        var second = first with { Id = Guid.NewGuid(), TaxCode = separateGroups ? "zw" : "0 KR" };
        var result = new SalesInvoiceCalculator().Calculate(new() { VatMethod = (VatCalculationMethod)method, Lines = [first,second] });
        Assert.False(result.IsComplete); Assert.Null(result.Net); Assert.Null(result.Vat); Assert.Null(result.Gross); Assert.Null(result.VatPln); Assert.Empty(result.TaxSummaries);
        Assert.Equal(2,result.Lines.Count); Assert.All(result.Lines,x=>{Assert.Equal(5000000000000000m,x.Net);Assert.Equal(0m,x.Vat);Assert.Equal(x.Net,x.Gross);});
        Assert.Contains(result.MissingData,x=>x.Code=="ArithmeticRange"&&x.Path=="totals");
    }
}
