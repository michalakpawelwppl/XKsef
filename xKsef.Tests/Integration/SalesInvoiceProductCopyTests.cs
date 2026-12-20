using System.Net;
using System.Net.Http.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using xKsef.Application.Tenants;
using xKsef.Contracts.Products;
using xKsef.Contracts.SalesInvoices;
using xKsef.Domain.SalesInvoices.Operations;
using xKsef.Infrastructure.Persistence;

namespace xKsef.Tests.Integration;

public sealed partial class BrowserAuthenticationTests
{
    private static (SalesInvoiceLineDto Copy, ProductCopySourceDto Recipe) FreezeCopy6B(SalesInvoiceLineDto line)
    {
        var recipe=new ProductCopySourceDto(Guid.NewGuid(),line.CopySourceLineId,(line.SourceSelection??[]).Select(s=>s with {StepId=Guid.NewGuid()}).ToArray(),line.Id);
        return (line with {Id=Guid.NewGuid(),CopySourceLineId=recipe.LineId,SourceSelection=null},recipe);
    }
    private static async Task<ResolveProductSelectionsResponse> ResolveCopy6B(Browser browser,Guid tenant,ProductResult product,SalesInvoiceLineDto line,string kind,string[] groups,SalesInvoiceDto? invoice,IReadOnlyList<ProductSelectionContextDto> contexts,IReadOnlyList<ProductCopySourceDto> copies)
    {
        using var response=await browser.SendAsync(HttpMethod.Post,"/api/sales-invoices/product-selections/resolve",new ResolveProductSelectionsRequest(invoice?.Id,invoice?.Version,"PLN",[new(line.Id,product.Current.Id,product.Current.Version,kind,groups,line,CreationIdentity:product.CreationIdentity)],contexts,copies),tenantId:tenant);
        Assert.True(response.IsSuccessStatusCode,await response.Content.ReadAsStringAsync());return (await response.Content.ReadFromJsonAsync<ResolveProductSelectionsResponse>())!;
    }
    [Theory] [InlineData(false,false)] [InlineData(false,true)] [InlineData(true,false)] [InlineData(true,true)]
    public async Task ProductCopies6BCapturePendingSelectionAcrossReselectRepeatedCopyAndOriginalRemoval(bool savedOriginal,bool removeOriginal)
    {
        await using var f=await Fixture.CreateAsync();var(tenant,browser,_)=await NumberingScenarioAsync(f);var a=await Product6B(browser,tenant,"A");var b=await Product6B(browser,tenant,"B");
        var initial=await Resolve6B(browser,tenant,a,new(){Id=Guid.NewGuid(),Quantity=new(0.125m)});SalesInvoiceDto? invoice=null;
        var original=Selected6B(initial).Lines[0];ProductSelectionContextDto[] contexts=[initial.Context];var captured=a;var later=b;
        if(savedOriginal)
        {
            invoice=await CreateSalesAsync(browser,tenant,Selected6B(initial));var pending=await Resolve6B(browser,tenant,b,invoice.Draft.Lines[0],invoice:invoice);
            original=Selected6B(pending).Lines[0];contexts=[pending.Context];captured=b;later=a;
        }
        var(copy,recipe)=FreezeCopy6B(original);var second=copy with {Id=Guid.NewGuid()};var expected=copy.ProductSourceSnapshot;
        var reselected=await ResolveCopy6B(browser,tenant,later,original,"Select",AllSourceGroups,invoice,contexts,[recipe]);
        original=reselected.Items[0].Proposal with {SourceSelection=[..original.SourceSelection!,reselected.Items[0].Selection],Description="Original edited after copying"};
        copy=copy with {Description="First copy edited independently",UnitPrice=new(7)};
        var data=(invoice?.Draft??new SalesInvoiceDraftDto()) with {ProductSelectionContexts=[..contexts,reselected.Context],ProductCopySources=[recipe],Lines=removeOriginal?[copy,second]:[original,copy,second]};
        var saved=invoice is null?await CreateSalesAsync(browser,tenant,data):await Save6B(browser,tenant,invoice,data);
        var copies=saved.Draft.Lines.Where(l=>l.Id==copy.Id||l.Id==second.Id).ToArray();Assert.Equal(2,copies.Length);
        foreach(var line in copies){Assert.Equal(captured.Current.Id,line.SourceProductId);Assert.Equal(expected,line.ProductSourceSnapshot);Assert.Equal(0.125m,line.Quantity!.Value.Value);Assert.Null(line.CopySourceLineId);Assert.Null(line.SourceSelection);}
        Assert.Equal("First copy edited independently",copies[0].Description);Assert.Equal(7,copies[0].UnitPrice!.Value.Value);Assert.Equal(captured.Current.Data.Name,copies[1].Description);Assert.Equal(12.34567890m,copies[1].UnitPrice!.Value.Value);
        if(!removeOriginal)Assert.Equal(later.Current.Id,saved.Draft.Lines[0].SourceProductId);Assert.Null(saved.Draft.ProductCopySources);
        await OverrideAsync(f,tenant,TenantPermissions.ProductsRead,"Deny");var edited=await Save6B(browser,tenant,saved,saved.Draft with {Lines=saved.Draft.Lines.Select(l=>l.Id==copy.Id?l with {Description="Later ordinary edit"}:l).ToArray()});
        Assert.Equal(expected,edited.Draft.Lines.Single(l=>l.Id==copy.Id).ProductSourceSnapshot);Assert.Equal(expected,edited.Draft.Lines.Single(l=>l.Id==second.Id).ProductSourceSnapshot);
    }
    [Theory] [InlineData(false)] [InlineData(true)]
    public async Task ProductCopies6BUnusedValidRecipeDoesNotRequireCurrentCatalogOrProductRights(bool denyRead)
    {
        await using var f=await Fixture.CreateAsync();var(tenant,browser,_)=await NumberingScenarioAsync(f);var product=await Product6B(browser,tenant);
        var first=await Resolve6B(browser,tenant,product,new(){Id=Guid.NewGuid()});var(_,recipe)=FreezeCopy6B(Selected6B(first).Lines[0]);
        using(var changed=await browser.SendAsync(HttpMethod.Put,$"/api/products/{product.Current.Id}",new ProductWriteRequest(product.Current.Id,product.Current.Data with {Name="Unrelated catalog edit"},product.Current.Prices,product.Current.Version),tenantId:tenant))Assert.True(changed.IsSuccessStatusCode);
        if(denyRead)await OverrideAsync(f,tenant,TenantPermissions.ProductsRead,"Deny");
        // Raw DTO deliberately bypasses the client's pruning: the server must distinguish unused valid history.
        var remaining=new SalesInvoiceLineDto{Id=Guid.NewGuid(),Description="Independent manual remainder",Quantity=new(2),UnitPrice=new(5)};
        var saved=await CreateSalesAsync(browser,tenant,new(){ProductSelectionContexts=[first.Context],ProductCopySources=[recipe],Lines=[remaining]});
        Assert.Single(saved.Draft.Lines);Assert.Equal(remaining.Description,saved.Draft.Lines[0].Description);Assert.Null(saved.Draft.Lines[0].SourceProductId);Assert.Null(saved.Draft.Lines[0].ProductSourceSnapshot);Assert.Null(saved.Draft.ProductCopySources);
    }
    [Theory] [InlineData("Cycle")] [InlineData("UnknownParent")] [InlineData("MalformedStep")] [InlineData("DuplicateIdentity")] [InlineData("UnlinkedRefresh")]
    public async Task ProductCopies6BUnusedInvalidRecipeRemainsRejected(string defect)
    {
        await using var f=await Fixture.CreateAsync();var(tenant,browser,_)=await NumberingScenarioAsync(f);var product=await Product6B(browser,tenant);var first=await Resolve6B(browser,tenant,product,new(){Id=Guid.NewGuid()});
        var(_,recipe)=FreezeCopy6B(Selected6B(first).Lines[0]);ProductCopySourceDto[] recipes=[recipe];
        if(defect=="Cycle"){var second=Guid.NewGuid();recipes=[recipe with {CopySourceLineId=second},new(second,recipe.LineId,[],Guid.NewGuid())];}
        if(defect=="UnknownParent")recipes=[recipe with {CopySourceLineId=Guid.NewGuid()}];
        if(defect=="MalformedStep")recipes=[recipe with {Steps=[recipe.Steps[0] with {ResultDigest="invalid"}]}];
        if(defect=="DuplicateIdentity")recipes=[recipe,recipe];
        if(defect=="UnlinkedRefresh")recipes=[recipe with {Steps=[recipe.Steps[0] with {Kind="Refresh",Groups=["Name"]}]}];
        var invoice=Guid.NewGuid();using var response=await browser.SendAsync(HttpMethod.Post,"/api/sales-invoices",new CreateSalesInvoiceRequest(invoice,Guid.NewGuid(),new(){ProductSelectionContexts=[first.Context],ProductCopySources=recipes,Lines=[new(){Id=Guid.NewGuid(),Description="Manual"}]}),tenantId:tenant);
        Assert.Equal(HttpStatusCode.BadRequest,response.StatusCode);using var check=f.Scope();var db=check.ServiceProvider.GetRequiredService<AppDbContext>();Assert.False(await db.SalesInvoices.AnyAsync(i=>i.Id==invoice));Assert.False(await db.Set<SalesInvoiceOperation>().AnyAsync(o=>o.InvoiceId==invoice));
    }
    [Fact] public async Task ProductCopies6BLastRemainingCopyStillRequiresFreshSourcesAndWritesNothingOnConflict()
    {
        await using var f=await Fixture.CreateAsync();var(tenant,browser,_)=await NumberingScenarioAsync(f);var product=await Product6B(browser,tenant);var first=await Resolve6B(browser,tenant,product,new(){Id=Guid.NewGuid()});var(copy,recipe)=FreezeCopy6B(Selected6B(first).Lines[0]);
        using(var changed=await browser.SendAsync(HttpMethod.Put,$"/api/products/{product.Current.Id}",new ProductWriteRequest(product.Current.Id,product.Current.Data with {Name="Later"},product.Current.Prices,product.Current.Version),tenantId:tenant))Assert.True(changed.IsSuccessStatusCode);
        var invoice=Guid.NewGuid();using var response=await browser.SendAsync(HttpMethod.Post,"/api/sales-invoices",new CreateSalesInvoiceRequest(invoice,Guid.NewGuid(),new(){ProductSelectionContexts=[first.Context],ProductCopySources=[recipe],Lines=[copy]}),tenantId:tenant);
        Assert.Equal(HttpStatusCode.Conflict,response.StatusCode);using var check=f.Scope();var db=check.ServiceProvider.GetRequiredService<AppDbContext>();Assert.False(await db.SalesInvoices.AnyAsync(i=>i.Id==invoice));Assert.False(await db.Set<SalesInvoiceOperation>().AnyAsync(o=>o.InvoiceId==invoice));
    }
    [Fact] public async Task ProductCopies6BCopiedPendingPartialRefreshKeepsItsOwnSnapshotAfterOriginalReselect()
    {
        await using var f=await Fixture.CreateAsync();var(tenant,browser,_)=await NumberingScenarioAsync(f);var product=await Product6B(browser,tenant,"Old name");var other=await Product6B(browser,tenant,"Other product");
        var first=await Resolve6B(browser,tenant,product,new(){Id=Guid.NewGuid(),Quantity=new(0.125m)});var invoice=await CreateSalesAsync(browser,tenant,Selected6B(first));
        using var change=await browser.SendAsync(HttpMethod.Put,$"/api/products/{product.Current.Id}",new ProductWriteRequest(product.Current.Id,product.Current.Data with {Name="New name"},[new("PLN",new(90),"Net")],product.Current.Version),tenantId:tenant);Assert.True(change.IsSuccessStatusCode);var current=(await change.Content.ReadFromJsonAsync<ProductResult>())!;
        var refresh=await Resolve6B(browser,tenant,current,invoice.Draft.Lines[0],"Refresh",["Name"],invoice);var refreshed=Selected6B(refresh).Lines[0];var(copy,recipe)=FreezeCopy6B(refreshed);
        var select=await ResolveCopy6B(browser,tenant,other,refreshed,"Select",AllSourceGroups,invoice,[refresh.Context],[recipe]);
        var original=select.Items[0].Proposal with {SourceSelection=[refresh.Items[0].Selection,select.Items[0].Selection]};
        var saved=await Save6B(browser,tenant,invoice,invoice.Draft with {ProductSelectionContexts=[refresh.Context,select.Context],ProductCopySources=[recipe],Lines=[original,copy]});var copied=saved.Draft.Lines[1];
        Assert.Equal(product.Current.Id,copied.SourceProductId);Assert.Equal("New name",copied.Description);Assert.Equal(current.Current.Version,copied.ProductSourceSnapshot!.Name.SourceVersion);Assert.Equal(product.Current.Version,copied.ProductSourceSnapshot.Price.SourceVersion);Assert.Equal(12.34567890m,copied.UnitPrice!.Value.Value);Assert.Equal(other.Current.Id,saved.Draft.Lines[0].SourceProductId);
    }
    [Fact] public async Task ProductCopies6BCopyOfLocallyRefreshedCopySurvivesRemovalOfEveryEarlierLine()
    {
        await using var f=await Fixture.CreateAsync();var(tenant,browser,_)=await NumberingScenarioAsync(f);var product=await Product6B(browser,tenant);var first=await Resolve6B(browser,tenant,product,new(){Id=Guid.NewGuid(),Quantity=new(0.125m)});
        var(copy,recipe)=FreezeCopy6B(Selected6B(first).Lines[0]);copy=copy with {Description="Manual intermediate",UnitPrice=new(8)};
        var refresh=await ResolveCopy6B(browser,tenant,product,copy,"Refresh",["Name"],null,[first.Context],[recipe]);var pending=refresh.Items[0].Proposal with {CopySourceLineId=copy.CopySourceLineId,SourceSelection=[refresh.Items[0].Selection],UnitPrice=new(8)};
        var(last,lastRecipe)=FreezeCopy6B(pending);last=last with {Description="Final independent copy"};
        var saved=await CreateSalesAsync(browser,tenant,new(){ProductSelectionContexts=[first.Context,refresh.Context],ProductCopySources=[recipe,lastRecipe],Lines=[last]});var line=Assert.Single(saved.Draft.Lines);
        Assert.Equal(product.Current.Id,line.SourceProductId);Assert.Equal("Final independent copy",line.Description);Assert.Equal(8,line.UnitPrice!.Value.Value);Assert.Equal(0.125m,line.Quantity!.Value.Value);Assert.Equal(product.Current.Version,line.ProductSourceSnapshot!.Name.SourceVersion);Assert.Equal(12.34567890m,line.ProductSourceSnapshot.Price.Value.Amount!.Value.Value);
    }
    [Fact] public async Task ProductCopies6BAnotherInvoiceOriginIsRejectedEvenWhenRecipeIsUnused()
    {
        await using var f=await Fixture.CreateAsync();var(tenant,browser,_)=await NumberingScenarioAsync(f);var foreign=await CreateSalesAsync(browser,tenant,new(){Lines=[new(){Id=Guid.NewGuid()}]});var product=await Product6B(browser,tenant);var resolution=await Resolve6B(browser,tenant,product,new(){Id=Guid.NewGuid()});var(_,recipe)=FreezeCopy6B(Selected6B(resolution).Lines[0]);
        using var response=await browser.SendAsync(HttpMethod.Post,"/api/sales-invoices",new CreateSalesInvoiceRequest(Guid.NewGuid(),Guid.NewGuid(),new(){ProductSelectionContexts=[resolution.Context],ProductCopySources=[recipe with {OriginLineId=foreign.Draft.Lines[0].Id}],Lines=[new(){Id=Guid.NewGuid()}]}),tenantId:tenant);Assert.Equal(HttpStatusCode.BadRequest,response.StatusCode);
    }
    [Fact] public async Task ProductCopies6BChangingProductOnOneLocalCopyLeavesItsSiblingIndependent()
    {
        await using var f=await Fixture.CreateAsync();var(tenant,browser,_)=await NumberingScenarioAsync(f);var a=await Product6B(browser,tenant,"A");var b=await Product6B(browser,tenant,"B");var first=await Resolve6B(browser,tenant,a,new(){Id=Guid.NewGuid()});
        var(copy,recipe)=FreezeCopy6B(Selected6B(first).Lines[0]);var sibling=copy with {Id=Guid.NewGuid(),Description="Independent A sibling"};
        var selected=await ResolveCopy6B(browser,tenant,b,copy,"Select",AllSourceGroups,null,[first.Context],[recipe]);
        var changed=selected.Items[0].Proposal with {CopySourceLineId=recipe.LineId,SourceSelection=[selected.Items[0].Selection]};var(last,lastRecipe)=FreezeCopy6B(changed);
        var saved=await CreateSalesAsync(browser,tenant,new(){ProductSelectionContexts=[first.Context,selected.Context],ProductCopySources=[recipe,lastRecipe],Lines=[sibling,last]});
        Assert.Equal(a.Current.Id,saved.Draft.Lines[0].SourceProductId);Assert.Equal("Independent A sibling",saved.Draft.Lines[0].Description);Assert.Equal(b.Current.Id,saved.Draft.Lines[1].SourceProductId);Assert.Equal("B",saved.Draft.Lines[1].Description);
    }
    [Fact] public async Task ProductCopies6BRemainingCopyStillRequiresCatalogPermission()
    {
        await using var f=await Fixture.CreateAsync();var(tenant,browser,_)=await NumberingScenarioAsync(f);var product=await Product6B(browser,tenant);var first=await Resolve6B(browser,tenant,product,new(){Id=Guid.NewGuid()});var(copy,recipe)=FreezeCopy6B(Selected6B(first).Lines[0]);await OverrideAsync(f,tenant,TenantPermissions.ProductsRead,"Deny");
        using var response=await browser.SendAsync(HttpMethod.Post,"/api/sales-invoices",new CreateSalesInvoiceRequest(Guid.NewGuid(),Guid.NewGuid(),new(){ProductSelectionContexts=[first.Context],ProductCopySources=[recipe],Lines=[copy]}),tenantId:tenant);Assert.Equal(HttpStatusCode.Forbidden,response.StatusCode);
    }
    [Fact] public async Task ProductCopies6BMaximumRecipeChainCopiesSavedSourceWithoutRecursionOrCatalogRights()
    {
        await using var f=await Fixture.CreateAsync();var(tenant,browser,_)=await NumberingScenarioAsync(f);var product=await Product6B(browser,tenant);var first=await Resolve6B(browser,tenant,product,new(){Id=Guid.NewGuid()});var invoice=await CreateSalesAsync(browser,tenant,Selected6B(first));
        await OverrideAsync(f,tenant,TenantPermissions.ProductsRead,"Deny");var parent=invoice.Draft.Lines[0].Id;var recipes=new List<ProductCopySourceDto>();
        for(var i=0;i<10000;i++){var id=Guid.NewGuid();recipes.Add(new(id,parent,[],Guid.NewGuid()));parent=id;}
        var copy=invoice.Draft.Lines[0] with {Id=Guid.NewGuid(),CopySourceLineId=parent,Description="Independent last copy"};
        var saved=await Save6B(browser,tenant,invoice,invoice.Draft with {ProductCopySources=recipes,Lines=[copy]});var line=Assert.Single(saved.Draft.Lines);
        Assert.Equal(copy.Description,line.Description);Assert.Equal(product.Current.Id,line.SourceProductId);Assert.Equal(invoice.Draft.Lines[0].ProductSourceSnapshot,line.ProductSourceSnapshot);Assert.Null(saved.Draft.ProductCopySources);
    }
    [Theory] [InlineData(false)] [InlineData(true)]
    public async Task ProductCopies6BCopiedPendingLinkUsesItsOriginalCreationScopeAndKeepsManualValues(bool savedOriginal)
    {
        await using var f=await Fixture.CreateAsync();var(tenant,browser,_)=await NumberingScenarioAsync(f);SalesInvoiceDto? invoice=null;
        var original=new SalesInvoiceLineDto{Id=Guid.NewGuid(),Description="Original local values",Quantity=null,UnitPrice=new(77),TaxCode="8"};
        if(savedOriginal){invoice=await CreateSalesAsync(browser,tenant,new(){Lines=[original]});original=invoice.Draft.Lines[0];}
        var request=new ProductWriteRequest(Guid.NewGuid(),new("Edited catalog prefill",DefaultTaxCode:"23"),[new("PLN",new(12),"Gross")],CreateSource:new(savedOriginal?"SavedInvoiceLine":"LocalLine",invoice?.Id,original.Id,invoice?.Version));
        using var created=await browser.SendAsync(HttpMethod.Post,"/api/products",request,tenantId:tenant);Assert.True(created.IsSuccessStatusCode);var product=(await created.Content.ReadFromJsonAsync<ProductResult>())!;
        var link=await Resolve6B(browser,tenant,product,original,"LinkCreated",invoice:invoice);var(copy,recipe)=FreezeCopy6B(Selected6B(link).Lines[0]);
        var data=(invoice?.Draft??new SalesInvoiceDraftDto()) with {ProductSelectionContexts=[link.Context],ProductCopySources=[recipe],Lines=[copy]};
        var saved=invoice is null?await CreateSalesAsync(browser,tenant,data):await Save6B(browser,tenant,invoice,data);var line=Assert.Single(saved.Draft.Lines);
        Assert.Equal(product.Current.Id,line.SourceProductId);Assert.Equal(original.Description,line.Description);Assert.Null(line.Quantity);Assert.Equal(original.UnitPrice,line.UnitPrice);Assert.Equal(original.TaxCode,line.TaxCode);Assert.Equal(link.Items[0].Proposal.ProductSourceSnapshot,line.ProductSourceSnapshot);
    }
}
