using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using xKsef.Application.SalesInvoices;
using xKsef.Application.Tenants;
using xKsef.Contracts.Products;
using xKsef.Contracts.SalesInvoices;
using xKsef.Contracts.ReferenceData;
using xKsef.Domain.Products;
using xKsef.Domain.SalesInvoices;
using xKsef.Domain.SalesInvoices.Operations;
using xKsef.Infrastructure.Persistence;

namespace xKsef.Tests.Integration;

public sealed partial class BrowserAuthenticationTests
{
    private static readonly string[] AllSourceGroups = ["Name","Identity","Vat","Exemption","Annex15","Price"];
    private static async Task<ProductResult> Product6B(Browser browser,Guid tenant,string name="Canonical",string tax="23")
    {
        using var response=await browser.SendAsync(HttpMethod.Post,"/api/products",new ProductWriteRequest(Guid.NewGuid(),new(name,Unit:"szt.",Description:"Catalog only",DefaultTaxCode:tax),[new("PLN",new(12.34567890m),"Gross")]),tenantId:tenant);
        Assert.True(response.IsSuccessStatusCode,await response.Content.ReadAsStringAsync());return (await response.Content.ReadFromJsonAsync<ProductResult>())!;
    }
    private static async Task<ResolveProductSelectionsResponse> Resolve6B(Browser browser,Guid tenant,ProductResult product,SalesInvoiceLineDto line,string kind="Select",string[]? groups=null,SalesInvoiceDto? invoice=null)
    {
        using var response=await browser.SendAsync(HttpMethod.Post,"/api/sales-invoices/product-selections/resolve",new ResolveProductSelectionsRequest(invoice?.Id,invoice?.Version,"PLN",[new(line.Id,product.Current.Id,product.Current.Version,kind,groups??AllSourceGroups,line,CreationIdentity:product.CreationIdentity)]),tenantId:tenant);
        Assert.True(response.IsSuccessStatusCode,await response.Content.ReadAsStringAsync());Assert.True(response.Headers.CacheControl?.NoStore);return (await response.Content.ReadFromJsonAsync<ResolveProductSelectionsResponse>())!;
    }
    private static SalesInvoiceDraftDto Selected6B(ResolveProductSelectionsResponse resolved,SalesInvoiceDraftDto? draft=null) => (draft??new()) with {ProductSelectionContexts=[resolved.Context],Lines=[resolved.Items[0].Proposal with {SourceSelection=[resolved.Items[0].Selection]}]};
    private static async Task<SalesInvoiceDto> Save6B(Browser browser,Guid tenant,SalesInvoiceDto invoice,SalesInvoiceDraftDto draft)
    {
        using var response=await browser.SendAsync(HttpMethod.Put,$"/api/sales-invoices/{invoice.Id}",new UpdateSalesInvoiceRequest(invoice.Version,draft),tenantId:tenant);
        Assert.True(response.IsSuccessStatusCode,await response.Content.ReadAsStringAsync());return (await response.Content.ReadFromJsonAsync<SalesInvoiceDto>())!;
    }
    [Theory] [InlineData(null)] [InlineData("0")] [InlineData("-1")] [InlineData("0.125")]
    public async Task ProductSources6BSelectApiSqlAndOrdinaryManualEdits(string? quantity)
    {
        await using var f=await Fixture.CreateAsync();var(tenant,browser,_)=await NumberingScenarioAsync(f);var product=await Product6B(browser,tenant);
        var line=new SalesInvoiceLineDto{Id=Guid.NewGuid(),Description="Before",Unit="old",Quantity=quantity is null?null:new(decimal.Parse(quantity,System.Globalization.CultureInfo.InvariantCulture)),UnitPrice=new(99),ProductCode="old",Gtin="old",Discount=new(0,new(1))};
        var resolution=await Resolve6B(browser,tenant,product,line);var proposed=resolution.Items[0].Proposal;
        Assert.Equal(quantity??"1",proposed.Quantity!.Value.Value.ToString(System.Globalization.CultureInfo.InvariantCulture));Assert.Equal("Canonical",proposed.Description);Assert.Null(proposed.ProductCode);Assert.Null(proposed.Gtin);Assert.Equal(12.34567890m,proposed.UnitPrice!.Value.Value);Assert.Equal(1,proposed.PriceBasis);Assert.Equal(line.Discount,proposed.Discount);
        var created=await CreateSalesAsync(browser,tenant,Selected6B(resolution));Assert.Equal(product.Current.Id,created.Draft.Lines[0].SourceProductId);Assert.Null(created.Draft.ProductSelectionContexts);Assert.Null(created.Draft.Lines[0].SourceSelection);
        await OverrideAsync(f,tenant,TenantPermissions.ProductsRead,"Deny");
        var edited=await Save6B(browser,tenant,created,created.Draft with {Notes="Manual edit",Lines=[created.Draft.Lines[0] with {Description="Manual",UnitPrice=new(7),SourceProductId=null,ProductSourceSnapshot=null}]});
        Assert.Equal(product.Current.Id,edited.Draft.Lines[0].SourceProductId);Assert.Equal("Manual",edited.Draft.Lines[0].Description);Assert.Equal(created.Draft.Lines[0].ProductSourceSnapshot,edited.Draft.Lines[0].ProductSourceSnapshot);
        using var scope=f.Scope();var db=scope.ServiceProvider.GetRequiredService<AppDbContext>();var stored=await db.Set<SalesInvoiceLine>().AsNoTracking().SingleAsync(l=>l.Id==line.Id);Assert.Equal(product.Current.Id,stored.SourceProductId);Assert.Equal(7,stored.UnitPrice);
    }
    [Fact] public async Task ProductSources6BRefreshNameCopyRemovedOriginalAndCatalogAutonomy()
    {
        await using var f=await Fixture.CreateAsync();var(tenant,browser,_)=await NumberingScenarioAsync(f);var product=await Product6B(browser,tenant);
        var selected=await Resolve6B(browser,tenant,product,new(){Id=Guid.NewGuid(),Quantity=new(2)});var created=await CreateSalesAsync(browser,tenant,Selected6B(selected));
        using var changed=await browser.SendAsync(HttpMethod.Put,$"/api/products/{product.Current.Id}",new ProductWriteRequest(product.Current.Id,product.Current.Data with {Name="Refreshed"},[new("PLN",new(90),"Net")],product.Current.Version),tenantId:tenant);Assert.True(changed.IsSuccessStatusCode,await changed.Content.ReadAsStringAsync());var current=(await changed.Content.ReadFromJsonAsync<ProductResult>())!;
        var refresh=await Resolve6B(browser,tenant,current,created.Draft.Lines[0],"Refresh",["Name"],created);var refreshed=await Save6B(browser,tenant,created,Selected6B(refresh,created.Draft));
        Assert.Equal("Refreshed",refreshed.Draft.Lines[0].Description);Assert.Equal(12.34567890m,refreshed.Draft.Lines[0].UnitPrice!.Value.Value);Assert.Equal(product.Current.Version,refreshed.Draft.Lines[0].ProductSourceSnapshot!.Price.SourceVersion);Assert.Equal(current.Current.Version,refreshed.Draft.Lines[0].ProductSourceSnapshot!.Name.SourceVersion);
        using var inactive=await browser.SendAsync(HttpMethod.Put,$"/api/products/{product.Current.Id}/active-status",new ProductActiveRequest(false,current.Current.Version),tenantId:tenant);Assert.True(inactive.IsSuccessStatusCode);
        await OverrideAsync(f,tenant,TenantPermissions.ProductsRead,"Deny");
        var copy=refreshed.Draft.Lines[0] with {Id=Guid.NewGuid(),CopySourceLineId=refreshed.Draft.Lines[0].Id,Description="Copied manually"};
        var copied=await Save6B(browser,tenant,refreshed,refreshed.Draft with {Lines=[copy]});Assert.Equal(copy.Description,copied.Draft.Lines[0].Description);Assert.Equal(copy.ProductSourceSnapshot,copied.Draft.Lines[0].ProductSourceSnapshot);
    }
    [Fact] public async Task ProductSources6BContextualCreateRetryAndLinkNeverApplySelectValues()
    {
        await using var f=await Fixture.CreateAsync();var(tenant,browser,_)=await NumberingScenarioAsync(f);var original=await CreateSalesAsync(browser,tenant,new(){Lines=[new(){Id=Guid.NewGuid(),Description="Local",Quantity=null,UnitPrice=new(77),TaxCode="8",Annex15=new(1,null,true)}]});
        var request=new ProductWriteRequest(Guid.NewGuid(),new("Edited prefill",Unit:"different",DefaultTaxCode:"23"),[new("PLN",new(11),"Gross")],CreateSource:new("SavedInvoiceLine",original.Id,original.Draft.Lines[0].Id,original.Version));
        using var created=await browser.SendAsync(HttpMethod.Post,"/api/products",request,tenantId:tenant);Assert.Equal(HttpStatusCode.Created,created.StatusCode);var product=(await created.Content.ReadFromJsonAsync<ProductResult>())!;
        var local=original.Draft.Lines[0];var resolution=await Resolve6B(browser,tenant,product,local,"LinkCreated",invoice:original);var proposal=resolution.Items[0].Proposal;Assert.Equal(local,proposal with {SourceProductId=null,ProductSourceSnapshot=null});
        var linked=await Save6B(browser,tenant,original,Selected6B(resolution,original.Draft));Assert.Equal(local.Description,linked.Draft.Lines[0].Description);Assert.Null(linked.Draft.Lines[0].Quantity);Assert.Equal(local.UnitPrice,linked.Draft.Lines[0].UnitPrice);Assert.Equal(local.TaxCode,linked.Draft.Lines[0].TaxCode);
        Assert.Equal(local,linked.Draft.Lines[0] with {SourceProductId=null,ProductSourceSnapshot=null});
        using var retry=await browser.SendAsync(HttpMethod.Post,"/api/products",request,tenantId:tenant);Assert.Equal(HttpStatusCode.OK,retry.StatusCode);Assert.True((await retry.Content.ReadFromJsonAsync<ProductResult>())!.Replayed);
        await OverrideAsync(f,tenant,TenantPermissions.SalesInvoicesRead,"Deny");using var denied=await browser.SendAsync(HttpMethod.Post,"/api/products",request,tenantId:tenant);Assert.Equal(HttpStatusCode.Forbidden,denied.StatusCode);
        using var scope=f.Scope();var db=scope.ServiceProvider.GetRequiredService<AppDbContext>();Assert.Equal("product-create/v2",(await db.Set<Product>().AsNoTracking().SingleAsync(p=>p.Id==product.Current.Id)).CreationHashVersion);
    }
    [Theory] [InlineData("product")] [InlineData("user")] [InlineData("company")]
    public async Task ProductSources6BChangedPreconditionsConflictWithoutInvoiceEffects(string changedSource)
    {
        await using var f=await Fixture.CreateAsync();var(tenant,browser,_)=await NumberingScenarioAsync(f);var product=await Product6B(browser,tenant);var resolution=await Resolve6B(browser,tenant,product,new(){Id=Guid.NewGuid()});
        if(changedSource=="product") {using var change=await browser.SendAsync(HttpMethod.Put,$"/api/products/{product.Current.Id}",new ProductWriteRequest(product.Current.Id,product.Current.Data with {Name="Other"},product.Current.Prices,product.Current.Version),tenantId:tenant);Assert.True(change.IsSuccessStatusCode);}
        else {using var scope=f.Scope();var service=scope.ServiceProvider.GetRequiredService<xKsef.Application.ReferenceData.IVatSettingsService>();await service.WriteAsync(tenant,f.UserId,changedSource=="company",new(new(null,null,null,"Inherit",null,null),null),default);}
        var id=Guid.NewGuid();using var response=await browser.SendAsync(HttpMethod.Post,"/api/sales-invoices",new CreateSalesInvoiceRequest(id,Guid.NewGuid(),Selected6B(resolution)),tenantId:tenant);Assert.Equal(HttpStatusCode.Conflict,response.StatusCode);
        using var verification=f.Scope();var db=verification.ServiceProvider.GetRequiredService<AppDbContext>();Assert.False(await db.SalesInvoices.AnyAsync(i=>i.Id==id));
    }
    [Theory] [InlineData("Products.Read")] [InlineData("SalesInvoices.Read")] [InlineData("SalesInvoices.EditDraft")]
    public async Task ProductSources6BResolveRequiresBothPermissionBranches(string permission)
    {
        await using var f=await Fixture.CreateAsync();var(tenant,browser,_)=await NumberingScenarioAsync(f);var product=await Product6B(browser,tenant);await OverrideAsync(f,tenant,permission,"Deny");var line=new SalesInvoiceLineDto{Id=Guid.NewGuid()};
        using var response=await browser.SendAsync(HttpMethod.Post,"/api/sales-invoices/product-selections/resolve",new ResolveProductSelectionsRequest(null,null,"PLN",[new(line.Id,product.Current.Id,product.Current.Version,"Select",AllSourceGroups,line)]),tenantId:tenant);Assert.Equal(HttpStatusCode.Forbidden,response.StatusCode);
    }
    [Fact] public async Task ProductSources6BRejectsForgedNewSnapshotAndCopyCycle()
    {
        await using var f=await Fixture.CreateAsync();var(tenant,browser,_)=await NumberingScenarioAsync(f);var product=await Product6B(browser,tenant);var resolution=await Resolve6B(browser,tenant,product,new(){Id=Guid.NewGuid()});var line=resolution.Items[0].Proposal;
        using var forged=await browser.SendAsync(HttpMethod.Post,"/api/sales-invoices",new CreateSalesInvoiceRequest(Guid.NewGuid(),Guid.NewGuid(),new(){Lines=[line]}),tenantId:tenant);Assert.Equal(HttpStatusCode.BadRequest,forged.StatusCode);
        var one=Guid.NewGuid();var two=Guid.NewGuid();using var cycle=await browser.SendAsync(HttpMethod.Post,"/api/sales-invoices",new CreateSalesInvoiceRequest(Guid.NewGuid(),Guid.NewGuid(),new(){Lines=[new(){Id=one,CopySourceLineId=two},new(){Id=two,CopySourceLineId=one}]}),tenantId:tenant);Assert.Equal(HttpStatusCode.BadRequest,cycle.StatusCode);
    }
    [Theory] [InlineData("SelectSelect")] [InlineData("SelectRefresh")] [InlineData("LinkRefresh")]
    public async Task ProductSources6BComposesUnsavedStepsAndKeepsLaterManualValues(string sequence)
    {
        await using var f=await Fixture.CreateAsync();var(tenant,browser,_)=await NumberingScenarioAsync(f);var a=await Product6B(browser,tenant,"A");var b=sequence=="SelectSelect"?await Product6B(browser,tenant,"B"):a;
        var first=await Resolve6B(browser,tenant,a,new(){Id=Guid.NewGuid(),Description="Original",UnitPrice=new(77)},sequence=="LinkRefresh"?"LinkCreated":"Select");
        var line=first.Items[0].Proposal with {SourceSelection=[first.Items[0].Selection]};
        using var next=await browser.SendAsync(HttpMethod.Post,"/api/sales-invoices/product-selections/resolve",new ResolveProductSelectionsRequest(null,null,"PLN",[new(line.Id,b.Current.Id,b.Current.Version,sequence=="SelectSelect"?"Select":"Refresh",sequence=="SelectSelect"?AllSourceGroups:sequence=="LinkRefresh"?["Price"]:["Name"],line)],PriorContexts:[first.Context]),tenantId:tenant);
        Assert.True(next.IsSuccessStatusCode,await next.Content.ReadAsStringAsync());var second=(await next.Content.ReadFromJsonAsync<ResolveProductSelectionsResponse>())!;
        var final=second.Items[0].Proposal with {Description="Later manual name",UnitPrice=new(7),SourceSelection=[first.Items[0].Selection,second.Items[0].Selection]};
        var created=await CreateSalesAsync(browser,tenant,new(){ProductSelectionContexts=[first.Context,second.Context],Lines=[final]});
        Assert.Equal("Later manual name",created.Draft.Lines[0].Description);Assert.Equal(7,created.Draft.Lines[0].UnitPrice!.Value.Value);Assert.Equal(b.Current.Id,created.Draft.Lines[0].SourceProductId);Assert.Equal(sequence=="SelectSelect"?"B":"A",created.Draft.Lines[0].ProductSourceSnapshot!.Name.Value);
    }
    [Fact] public async Task ProductSources6BUnsavedCopySurvivesRemovalOfOriginalBeforeFirstSave()
    {
        await using var f=await Fixture.CreateAsync();var(tenant,browser,_)=await NumberingScenarioAsync(f);var product=await Product6B(browser,tenant);var first=await Resolve6B(browser,tenant,product,new(){Id=Guid.NewGuid(),Quantity=new(0.25m)});
        var original=first.Items[0].Proposal;var copy=original with {Id=Guid.NewGuid(),CopySourceLineId=original.Id};
        var created=await CreateSalesAsync(browser,tenant,new(){ProductSelectionContexts=[first.Context],ProductCopySources=[new(original.Id,null,[first.Items[0].Selection])],Lines=[copy]});
        Assert.Equal(product.Current.Id,created.Draft.Lines[0].SourceProductId);Assert.Equal(0.25m,created.Draft.Lines[0].Quantity!.Value.Value);Assert.Null(created.Draft.ProductCopySources);
    }
    [Fact] public async Task ProductSources6BApprovalHistoryUnapprovalAndCompletedReplayNeverRefreshProduct()
    {
        await using var f=await Fixture.CreateAsync();var(tenant,browser,series)=await NumberingScenarioAsync(f);var product=await Product6B(browser,tenant);var baseline=IssuanceDraft() with {NumberSeriesId=series.Id};var line=baseline.Lines[0] with {Id=Guid.NewGuid()};var selection=await Resolve6B(browser,tenant,product,line);
        var request=new CreateSalesInvoiceRequest(Guid.NewGuid(),Guid.NewGuid(),Selected6B(selection,baseline));
        using var create=await browser.SendAsync(HttpMethod.Post,"/api/sales-invoices",request,tenantId:tenant);Assert.Equal(HttpStatusCode.Created,create.StatusCode);var invoice=(await create.Content.ReadFromJsonAsync<SalesInvoiceOperationResponseDto>())!.Current!;
        using var approve=await browser.SendAsync(HttpMethod.Post,$"/api/sales-invoices/{invoice.Id}/approve",new ApproveSalesInvoiceRequest(invoice.Version,invoice.Revision),tenantId:tenant);Assert.True(approve.IsSuccessStatusCode,await approve.Content.ReadAsStringAsync());var approved=(await approve.Content.ReadFromJsonAsync<SalesInvoiceOperationResponseDto>())!.Current!;
        using(var scope=f.Scope()){var db=scope.ServiceProvider.GetRequiredService<AppDbContext>();var snapshot=await db.Set<SalesInvoiceApproval>().SingleAsync(p=>p.SalesInvoiceId==invoice.Id);Assert.Contains("fa3-model-v3",snapshot.SnapshotJson);Assert.Equal("fa3-model-v3",new xKsef.Application.SalesInvoices.Snapshots.SalesInvoiceApprovalSnapshotReader().Read(snapshot).ProjectionVersion);Assert.True(await db.Set<xKsef.Domain.SalesInvoices.History.SalesInvoiceHistorySnapshot>().AnyAsync(s=>s.InvoiceId==invoice.Id&&s.FormatVersion==2));}
        using var inactive=await browser.SendAsync(HttpMethod.Put,$"/api/products/{product.Current.Id}/active-status",new ProductActiveRequest(false,product.Current.Version),tenantId:tenant);Assert.True(inactive.IsSuccessStatusCode);await OverrideAsync(f,tenant,TenantPermissions.ProductsRead,"Deny");
        using var replay=await browser.SendAsync(HttpMethod.Post,"/api/sales-invoices",request,tenantId:tenant);Assert.Equal(HttpStatusCode.OK,replay.StatusCode);Assert.True((await replay.Content.ReadFromJsonAsync<SalesInvoiceOperationResponseDto>())!.Replayed);
        using var unapprove=await browser.SendAsync(HttpMethod.Post,$"/api/sales-invoices/{invoice.Id}/unapprove",new ApproveSalesInvoiceRequest(approved.Version,approved.Revision),tenantId:tenant);Assert.True(unapprove.IsSuccessStatusCode,await unapprove.Content.ReadAsStringAsync());var draft=(await unapprove.Content.ReadFromJsonAsync<SalesInvoiceOperationResponseDto>())!.Current!;Assert.Equal(invoice.Draft.Lines[0].ProductSourceSnapshot,draft.Draft.Lines[0].ProductSourceSnapshot);
    }
    [Theory] [InlineData("ProductVersion")] [InlineData("Kind")] [InlineData("Groups")] [InlineData("CreationIdentity")]
    public async Task ProductSources6BRejectsMalformedSelectionsAndForgedCreationIdentity(string field)
    {
        await using var f=await Fixture.CreateAsync();var(tenant,browser,_)=await NumberingScenarioAsync(f);var product=await Product6B(browser,tenant);var line=new SalesInvoiceLineDto{Id=Guid.NewGuid()};
        var request=new ResolveProductSelectionsRequest(null,null,"PLN",[new(line.Id,product.Current.Id,field=="ProductVersion"?"AA==":product.Current.Version,field=="Kind"?"select":field=="CreationIdentity"?"LinkCreated":"Select",field=="Groups"?["Name","Name"]:AllSourceGroups,line,CreationIdentity:field=="CreationIdentity"?"forged":null)]);
        using var response=await browser.SendAsync(HttpMethod.Post,"/api/sales-invoices/product-selections/resolve",request,tenantId:tenant);Assert.Equal(field=="CreationIdentity"?HttpStatusCode.Conflict:HttpStatusCode.BadRequest,response.StatusCode);
    }
    [Fact] public async Task ProductSources6BContextualPrefillKeepsActualInheritedBasisProvenance()
    {
        await using var f=await Fixture.CreateAsync();var(tenant,browser,_)=await NumberingScenarioAsync(f);
        using(var scope=f.Scope())await scope.ServiceProvider.GetRequiredService<xKsef.Application.ReferenceData.IVatSettingsService>().WriteAsync(tenant,f.UserId,false,new(new(DefaultCode:"zw",ExemptionMode:"Explicit",Exemption:new(Kind:2,Text:"Historical inherited text")),null),default);
        var source=await CreateSalesAsync(browser,tenant,new(){Lines=[new(){Id=Guid.NewGuid(),TaxCode="zw",ExemptionMode="Inherit",Quantity=new(1),UnitPrice=new(4)}]});var line=source.Draft.Lines[0];Assert.Equal("User",line.ExemptionReference!.Origin);
        using var created=await browser.SendAsync(HttpMethod.Post,"/api/products",new ProductWriteRequest(Guid.NewGuid(),new("Editable prefill",DefaultTaxCode:"zw",ExemptionMode:"Explicit",Exemption:line.ExemptionBasis),[],CreateSource:new("SavedInvoiceLine",source.Id,line.Id,source.Version)),tenantId:tenant);Assert.Equal(HttpStatusCode.Created,created.StatusCode);var product=(await created.Content.ReadFromJsonAsync<ProductResult>())!.Current;
        using var verification=f.Scope();var db=verification.ServiceProvider.GetRequiredService<AppDbContext>();var stored=await db.Set<Product>().AsNoTracking().SingleAsync(p=>p.Id==product.Id);Assert.Equal(line.ExemptionReference.Sequence,stored.Data.ExemptionReference!.Sequence);Assert.Equal(line.ExemptionReference.Origin,stored.Data.ExemptionReference.Origin);Assert.Equal(line.ExemptionBasis!.Text,stored.Data.Exemption!.Text);
    }
    [Fact] public async Task ProductSources6BLinkRejectsEditedProductEvenWhenRetryReturnsCurrentVersion()
    {
        await using var f=await Fixture.CreateAsync();var(tenant,browser,_)=await NumberingScenarioAsync(f);var request=new ProductWriteRequest(Guid.NewGuid(),new("Original"),[]);
        using var first=await browser.SendAsync(HttpMethod.Post,"/api/products",request,tenantId:tenant);Assert.True(first.IsSuccessStatusCode);var original=(await first.Content.ReadFromJsonAsync<ProductResult>())!;
        using var edit=await browser.SendAsync(HttpMethod.Put,$"/api/products/{request.ProductId}",request with {Data=request.Data with {Name="Edited"},Version=original.Current.Version},tenantId:tenant);Assert.True(edit.IsSuccessStatusCode);
        using var retry=await browser.SendAsync(HttpMethod.Post,"/api/products",request,tenantId:tenant);Assert.True(retry.IsSuccessStatusCode);var current=(await retry.Content.ReadFromJsonAsync<ProductResult>())!;Assert.True(current.Replayed);Assert.NotEqual(original.Current.Version,current.Current.Version);
        var line=new SalesInvoiceLineDto{Id=Guid.NewGuid()};using var link=await browser.SendAsync(HttpMethod.Post,"/api/sales-invoices/product-selections/resolve",new ResolveProductSelectionsRequest(null,null,"PLN",[new(line.Id,request.ProductId,current.Current.Version,"LinkCreated",[],line,CreationIdentity:current.CreationIdentity)]),tenantId:tenant);Assert.Equal(HttpStatusCode.Conflict,link.StatusCode);
    }
    [Fact] public async Task ProductSources6BLinkPreservesRepresentableVatWhenProductDefaultIsUnavailable()
    {
        await using var f=await Fixture.CreateAsync();var(tenant,browser,_)=await NumberingScenarioAsync(f);var product=await Product6B(browser,tenant);
        using(var scope=f.Scope())await scope.ServiceProvider.GetRequiredService<xKsef.Application.ReferenceData.IVatSettingsService>().WriteAsync(tenant,f.UserId,true,new(new(EnabledCodes:["8"],DefaultCode:"8"),null),default);
        var link=await Resolve6B(browser,tenant,product,new(){Id=Guid.NewGuid(),TaxCode="8",Quantity=null},"LinkCreated");Assert.False(link.Items[0].RequiresTaxSelection);Assert.Null(link.Items[0].Proposal.ProductSourceSnapshot!.Vat.Value.TaxCode);
        var invoice=await CreateSalesAsync(browser,tenant,Selected6B(link));Assert.Equal("8",invoice.Draft.Lines[0].TaxCode);Assert.Null(invoice.Draft.Lines[0].Quantity);
    }
    [Theory]
    [InlineData("Admin","Inherit",false)] [InlineData("Admin","Allow",false)] [InlineData("Admin","Deny",false)]
    [InlineData("User","Inherit",false)] [InlineData("User","Allow",false)] [InlineData("User","Deny",false)]
    [InlineData("Admin","Inherit",true)] [InlineData("Admin","Allow",true)] [InlineData("Admin","Deny",true)]
    [InlineData("User","Inherit",true)] [InlineData("User","Allow",true)] [InlineData("User","Deny",true)]
    public async Task ProductSources6BRoleOverrideMatrix(string role,string value,bool link)
    {
        await using var f=await Fixture.CreateAsync();var(tenant,browser,_)=await NumberingScenarioAsync(f);var product=await Product6B(browser,tenant);
        await OverrideAsync(f,tenant,TenantPermissions.ProductsRead,value);await OverrideAsync(f,tenant,TenantPermissions.ProductsWrite,value);
        using(var scope=f.Scope()){var db=scope.ServiceProvider.GetRequiredService<AppDbContext>();await TestAuthorizationWrites.UpdateAsync(db,db.UserTenants.Where(u=>u.UserId==f.UserId&&u.TenantId==tenant),u=>u.Role=role);}
        var line=new SalesInvoiceLineDto{Id=Guid.NewGuid()};using var response=await browser.SendAsync(HttpMethod.Post,"/api/sales-invoices/product-selections/resolve",new ResolveProductSelectionsRequest(null,null,"PLN",[new(line.Id,product.Current.Id,product.Current.Version,link?"LinkCreated":"Select",[],line,CreationIdentity:product.CreationIdentity)]),tenantId:tenant);
        var allowed=value!="Deny"&&(!link||role=="Admin"||value=="Allow");Assert.Equal(allowed?HttpStatusCode.OK:HttpStatusCode.Forbidden,response.StatusCode);
    }
    [Theory] [InlineData("UserDelete")] [InlineData("CompanyDelete")] [InlineData("UserReset")] [InlineData("CompanyReset")] [InlineData("Publication")] [InlineData("Digest")]
    public async Task ProductSources6BSameValuePreferenceResetPublicationAndDigestStillConflict(string change)
    {
        await using var f=await Fixture.CreateAsync();var(tenant,browser,_)=await NumberingScenarioAsync(f);var company=change.StartsWith("Company",StringComparison.Ordinal);VatSettingsDto? settings=null;
        if(change.StartsWith("User",StringComparison.Ordinal)||company){using var scope=f.Scope();settings=await scope.ServiceProvider.GetRequiredService<xKsef.Application.ReferenceData.IVatSettingsService>().WriteAsync(tenant,f.UserId,company,new(new(DefaultCode:"23"),null),default);}
        var product=await Product6B(browser,tenant);var resolved=await Resolve6B(browser,tenant,product,new(){Id=Guid.NewGuid()});
        using(var scope=f.Scope())
        {
            if(settings is not null)await scope.ServiceProvider.GetRequiredService<xKsef.Application.ReferenceData.IVatSettingsService>().WriteAsync(tenant,f.UserId,company,new(change.EndsWith("Delete",StringComparison.Ordinal)?null:new(DefaultCode:"23"),company?settings.CompanyVersion:settings.UserVersion),default);
            else if(change=="Publication"){var db=scope.ServiceProvider.GetRequiredService<AppDbContext>();var current=await new xKsef.Infrastructure.ReferenceData.SqlReferenceCatalog(db).ReadAsync()??throw new InvalidOperationException();await new xKsef.Infrastructure.ReferenceData.ReferenceCatalogPublisher(db).PublishAsync(current with {Sequence=current.Sequence+1,Version="same-values-"+Guid.NewGuid().ToString("N")});}
        }
        var data=Selected6B(resolved);if(change=="Digest")data=data with {Lines=[data.Lines[0] with {SourceSelection=[resolved.Items[0].Selection with {ResultDigest=Convert.ToBase64String(new byte[32])}]}]};
        var id=Guid.NewGuid();using var response=await browser.SendAsync(HttpMethod.Post,"/api/sales-invoices",new CreateSalesInvoiceRequest(id,Guid.NewGuid(),data),tenantId:tenant);Assert.Equal(HttpStatusCode.Conflict,response.StatusCode);
        using var check=f.Scope();var verify=check.ServiceProvider.GetRequiredService<AppDbContext>();Assert.False(await verify.SalesInvoices.AnyAsync(i=>i.Id==id));Assert.False(await verify.Set<SalesInvoiceOperation>().AnyAsync(i=>i.InvoiceId==id));
    }
    [Theory] [InlineData(false)] [InlineData(true)]
    public async Task ProductSources6BCurrencyChangeRequiresExplicitPriceGroupAndRetainsManualPrice(bool accept)
    {
        await using var f=await Fixture.CreateAsync();var(tenant,browser,_)=await NumberingScenarioAsync(f);
        using var create=await browser.SendAsync(HttpMethod.Post,"/api/products",new ProductWriteRequest(Guid.NewGuid(),new("Multi currency",DefaultTaxCode:"23"),[new("PLN",new(12),"Net"),new("EUR",new(3),"Gross")]),tenantId:tenant);Assert.True(create.IsSuccessStatusCode);var product=(await create.Content.ReadFromJsonAsync<ProductResult>())!;
        var first=await Resolve6B(browser,tenant,product,new(){Id=Guid.NewGuid()});var invoice=await CreateSalesAsync(browser,tenant,Selected6B(first));var data=invoice.Draft with {Currency="EUR",Lines=[invoice.Draft.Lines[0] with {UnitPrice=new(7)}]};
        if(accept)
        {
            var line=data.Lines[0];using var resolution=await browser.SendAsync(HttpMethod.Post,"/api/sales-invoices/product-selections/resolve",new ResolveProductSelectionsRequest(invoice.Id,invoice.Version,"EUR",[new(line.Id,product.Current.Id,product.Current.Version,"Refresh",["Price"],line)]),tenantId:tenant);Assert.True(resolution.IsSuccessStatusCode,await resolution.Content.ReadAsStringAsync());var result=(await resolution.Content.ReadFromJsonAsync<ResolveProductSelectionsResponse>())!;data=data with {ProductSelectionContexts=[result.Context],Lines=[result.Items[0].Proposal with {UnitPrice=new(7),SourceSelection=[result.Items[0].Selection]}]};
        }
        var saved=await Save6B(browser,tenant,invoice,data);var source=saved.Draft.Lines[0].ProductSourceSnapshot!;Assert.Equal(accept?"EUR":"PLN",source.Price.Value.Currency);Assert.Equal(accept?3:12,source.Price.Value.Amount!.Value.Value);Assert.Equal(7,saved.Draft.Lines[0].UnitPrice!.Value.Value);Assert.Equal(first.Items[0].Proposal.ProductSourceSnapshot!.Name,source.Name);
    }
    [Theory] [InlineData("Invoice")] [InlineData("Line")] [InlineData("Version")]
    public async Task ProductSources6BContextualCreateRejectsMissingSourceAndFirstStaleVersion(string field)
    {
        await using var f=await Fixture.CreateAsync();var(tenant,browser,_)=await NumberingScenarioAsync(f);var invoice=await CreateSalesAsync(browser,tenant,new(){Lines=[new(){Id=Guid.NewGuid(),Description="Original"}]});
        if(field=="Version")await Save6B(browser,tenant,invoice,invoice.Draft with {Notes="Changed before first create"});
        var id=Guid.NewGuid();var request=new ProductWriteRequest(id,new("Editable prefill"),[],CreateSource:new("SavedInvoiceLine",field=="Invoice"?Guid.NewGuid():invoice.Id,field=="Line"?Guid.NewGuid():invoice.Draft.Lines[0].Id,invoice.Version));
        using var response=await browser.SendAsync(HttpMethod.Post,"/api/products",request,tenantId:tenant);Assert.Equal(field=="Version"?HttpStatusCode.Conflict:HttpStatusCode.NotFound,response.StatusCode);
        using var scope=f.Scope();Assert.False(await scope.ServiceProvider.GetRequiredService<AppDbContext>().Set<Product>().AnyAsync(p=>p.Id==id));
    }
    [Fact] public async Task ProductSources6BDeletedDraftPreventsContextualRetryButDoesNotDeleteCreatedProduct()
    {
        await using var f=await Fixture.CreateAsync();var(tenant,browser,_)=await NumberingScenarioAsync(f);var invoice=await CreateSalesAsync(browser,tenant,new(){Lines=[new(){Id=Guid.NewGuid()}]});
        var request=new ProductWriteRequest(Guid.NewGuid(),new("Independent"),[],CreateSource:new("SavedInvoiceLine",invoice.Id,invoice.Draft.Lines[0].Id,invoice.Version));using var created=await browser.SendAsync(HttpMethod.Post,"/api/products",request,tenantId:tenant);Assert.Equal(HttpStatusCode.Created,created.StatusCode);
        using var deleted=await browser.SendAsync(HttpMethod.Delete,$"/api/sales-invoices/{invoice.Id}",new DeleteSalesInvoiceRequest(invoice.Version),tenantId:tenant);Assert.Equal(HttpStatusCode.NoContent,deleted.StatusCode);
        using var retry=await browser.SendAsync(HttpMethod.Post,"/api/products",request,tenantId:tenant);Assert.Equal(HttpStatusCode.NotFound,retry.StatusCode);using var product=await browser.SendAsync(HttpMethod.Get,$"/api/products/{request.ProductId}",tenantId:tenant);Assert.Equal(HttpStatusCode.OK,product.StatusCode);Assert.Equal("Independent",(await product.Content.ReadFromJsonAsync<ProductDto>())!.Data.Name);
    }
    [Fact] public async Task ProductSources6BLocalPrefillRequiresCatalogRightsAndNoFictionalInvoiceAccess()
    {
        await using var f=await Fixture.CreateAsync();var(tenant,browser,_)=await NumberingScenarioAsync(f);await OverrideAsync(f,tenant,TenantPermissions.SalesInvoicesRead,"Deny");
        var line=new SalesInvoiceLineDto{Id=Guid.NewGuid()};var request=new ProductWriteRequest(Guid.NewGuid(),new("Unsaved local prefill"),[],CreateSource:new("LocalLine",null,line.Id,null));using var create=await browser.SendAsync(HttpMethod.Post,"/api/products",request,tenantId:tenant);Assert.Equal(HttpStatusCode.Created,create.StatusCode);var product=(await create.Content.ReadFromJsonAsync<ProductResult>())!;
        using var link=await browser.SendAsync(HttpMethod.Post,"/api/sales-invoices/product-selections/resolve",new ResolveProductSelectionsRequest(null,null,"PLN",[new(line.Id,request.ProductId,product.Current.Version,"LinkCreated",[],line,CreationIdentity:product.CreationIdentity)]),tenantId:tenant);Assert.Equal(HttpStatusCode.Forbidden,link.StatusCode);
        using var scope=f.Scope();var stored=await scope.ServiceProvider.GetRequiredService<AppDbContext>().Set<Product>().AsNoTracking().SingleAsync(p=>p.Id==request.ProductId);Assert.Equal("LocalLine",stored.CreationSource!.Kind);Assert.Null(stored.CreationSource.InvoiceId);Assert.Null(stored.Data.VatReference);
    }
    [Fact] public async Task ProductSources6BSaveAndApproveConsumesSourcesAtomicallyAndReplaysAfterProductChange()
    {
        await using var f=await Fixture.CreateAsync();var(tenant,browser,series)=await NumberingScenarioAsync(f);var product=await Product6B(browser,tenant);var baseline=IssuanceDraft() with {NumberSeriesId=series.Id};var resolved=await Resolve6B(browser,tenant,product,baseline.Lines[0] with {Id=Guid.NewGuid()});
        var id=Guid.NewGuid();var request=new SaveAndApproveSalesInvoiceRequest(Guid.NewGuid(),Selected6B(resolved,baseline));using var response=await browser.SendAsync(HttpMethod.Post,$"/api/sales-invoices/{id}/save-and-approve",request,tenantId:tenant);Assert.True(response.IsSuccessStatusCode,await response.Content.ReadAsStringAsync());var result=(await response.Content.ReadFromJsonAsync<SalesInvoiceOperationResponseDto>())!;Assert.Equal((int)DocumentStatus.Approved,result.Current!.DocumentStatus);Assert.Equal(product.Current.Id,result.Current.Draft.Lines[0].SourceProductId);Assert.Null(result.Current.Draft.Lines[0].SourceSelection);
        using var inactive=await browser.SendAsync(HttpMethod.Put,$"/api/products/{product.Current.Id}/active-status",new ProductActiveRequest(false,product.Current.Version),tenantId:tenant);Assert.True(inactive.IsSuccessStatusCode);await OverrideAsync(f,tenant,TenantPermissions.ProductsRead,"Deny");using var replay=await browser.SendAsync(HttpMethod.Post,$"/api/sales-invoices/{id}/save-and-approve",request,tenantId:tenant);Assert.Equal(HttpStatusCode.OK,replay.StatusCode);Assert.True((await replay.Content.ReadFromJsonAsync<SalesInvoiceOperationResponseDto>())!.Replayed);
    }
}
