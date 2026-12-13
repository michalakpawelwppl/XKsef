using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using xKsef.Contracts.ReferenceData;
using xKsef.Contracts.SalesInvoices;
using xKsef.Infrastructure.Persistence;
using xKsef.Infrastructure.ReferenceData;
namespace xKsef.Tests.Integration;
public sealed partial class BrowserAuthenticationTests
{
    [Fact] public async Task Stage5AuditFix_CatalogBasisSnapshotNamesTheEditionContainingItsText()
    {
        await using var f=await Fixture.CreateAsync(); var (tenant,browser,series)=await NumberingScenarioAsync(f);
        var settings=await VatRead(browser,tenant); var selected=settings.Catalog.Exemptions[0];
        await VatWrite(browser,tenant,true,new(ExemptionMode:"Explicit",ExemptionId:selected.Id),settings.CompanyVersion);
        string nextVersion;
        using(var scope=f.Scope())
        {
            var db=scope.ServiceProvider.GetRequiredService<AppDbContext>(); var p=(await new SqlReferenceCatalog(db).ReadAsync())!;
            nextVersion="audit-basis-"+Guid.NewGuid().ToString("N");
            await new ReferenceCatalogPublisher(db).PublishAsync(p with {Sequence=p.Sequence+1,Version=nextVersion,Exemptions=p.Exemptions.Select(x=>x.Id==selected.Id?x with{Text="AUDIT updated catalog basis"}:x).ToArray()});
        }
        var original=IssuanceDraft(); var input=original with{Fa3=original.Fa3 with{Qualifications=original.Fa3.Qualifications with{HasExemptSales=new(2,null,true)}},NumberSeriesId=series.Id,Lines=[IssuanceDraft().Lines[0] with{TaxCode="zw",ExemptionMode="Inherit"}]};
        using var created=await browser.SendAsync(HttpMethod.Post,"/api/sales-invoices",new CreateSalesInvoiceRequest(Guid.NewGuid(),Guid.NewGuid(),input),tenantId:tenant);
        Assert.True(created.IsSuccessStatusCode,await created.Content.ReadAsStringAsync());var invoice=(await ReadSalesDocumentAsync(created.Content))!;
        var line=invoice.Draft.Lines[0];var snapshot=line.ExemptionReference!;
        var expected=snapshot.Version==nextVersion?"AUDIT updated catalog basis":selected.Text;
        Assert.Equal(expected,line.ExemptionBasis!.Text); Assert.Equal(selected.Text,line.ExemptionBasis.Text); Assert.Equal(settings.Catalog.Version,snapshot.Version); Assert.Equal(settings.Catalog.Sequence,snapshot.Sequence); Assert.Equal(selected.Id,snapshot.EntryId);
        using var approve=await browser.SendAsync(HttpMethod.Post,$"/api/sales-invoices/{invoice.Id}/approve",new ApproveSalesInvoiceRequest(invoice.Version,invoice.Revision),tenantId:tenant); Assert.True(approve.IsSuccessStatusCode,await approve.Content.ReadAsStringAsync());
    }
    [Fact] public async Task Stage5AuditFix_TwoRealConcurrentPreferenceWritesHaveExactlyOneWinner()
    {
        await using var f=await Fixture.CreateAsync(); var (tenant,browser,_)=await NumberingScenarioAsync(f);
        var settings=await VatRead(browser,tenant);var start=new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        async Task<HttpStatusCode> Write(string code){await start.Task; using var response=await browser.Clone().SendAsync(HttpMethod.Put,"/api/vat-settings/company",new VatSettingsWriteRequest(new(DefaultCode:code),settings.CompanyVersion),tenantId:tenant);return response.StatusCode;}
        var one=Write("5");var two=Write("8");start.SetResult();var results=await Task.WhenAll(one,two);
        Assert.Equal(1,results.Count(x=>x==HttpStatusCode.OK));Assert.Equal(1,results.Count(x=>x==HttpStatusCode.Conflict));
        Assert.Contains((await VatRead(browser,tenant)).DefaultCode,new[]{"5","8"});
    }
    [Fact] public async Task Stage5AuditFix_CsrfAndCrossTenantWritesDoNotChangePreferences()
    {
        await using var f=await Fixture.CreateAsync();var (tenant,browser,_)=await NumberingScenarioAsync(f);var original=await VatRead(browser,tenant);
        var missing=browser.Clone();missing.Token=null;using var noCsrf=await missing.SendAsync(HttpMethod.Put,"/api/vat-settings/company",new VatSettingsWriteRequest(new(DefaultCode:"5"),original.CompanyVersion),tenantId:tenant);
        Assert.Equal(HttpStatusCode.BadRequest,noCsrf.StatusCode);
        using var wrongTenant=await browser.SendAsync(HttpMethod.Put,"/api/vat-settings/company",new VatSettingsWriteRequest(new(DefaultCode:"5"),null),tenantId:Guid.NewGuid());Assert.Equal(HttpStatusCode.Forbidden,wrongTenant.StatusCode);
        Assert.Equal(original.CompanyVersion,(await VatRead(browser,tenant)).CompanyVersion);
    }
    [Theory][InlineData("null")][InlineData("future-mode")][InlineData("duplicate")][InlineData("unknown")]
    public async Task Stage5AuditFix_InvalidSettingsReturn400WithoutDataChange(string fault)
    {
        await using var f=await Fixture.CreateAsync();var (tenant,browser,_)=await NumberingScenarioAsync(f);var original=await VatRead(browser,tenant);
        var p=fault switch{"null"=>new VatPreferencesDto(ExemptionMode:null!),"future-mode"=>new(ExemptionMode:"Future"),"duplicate"=>new(EnabledCodes:["23","23"]),_=>new(EnabledCodes:["invalid"])};
        using var response=await browser.SendAsync(HttpMethod.Put,"/api/vat-settings/company",new VatSettingsWriteRequest(p,original.CompanyVersion),tenantId:tenant);Assert.Equal(HttpStatusCode.BadRequest,response.StatusCode);Assert.Equal(original.CompanyVersion,(await VatRead(browser,tenant)).CompanyVersion);
    }
    [Theory][InlineData("currency")][InlineData("vat")]
    public async Task Stage5AuditFix_SnapshotsContainRequiredTechnicalFields(string kind)
    {
        await using var f=await Fixture.CreateAsync();var (tenant,browser,series)=await NumberingScenarioAsync(f);
        using var created=await browser.SendAsync(HttpMethod.Post,"/api/sales-invoices",new CreateSalesInvoiceRequest(Guid.NewGuid(),Guid.NewGuid(),IssuanceDraft() with{NumberSeriesId=series.Id}),tenantId:tenant);
        Assert.True(created.IsSuccessStatusCode,await created.Content.ReadAsStringAsync());var invoice=(await ReadSalesDocumentAsync(created.Content))!;
        var snapshot=kind=="currency"?invoice.Draft.CurrencyReference!:invoice.Draft.Lines[0].VatReference!;
        JsonElement payload;try{using var doc=JsonDocument.Parse(snapshot.Value);payload=doc.RootElement.Clone();}catch(JsonException){payload=JsonSerializer.SerializeToElement(snapshot);}
        var field=kind=="currency"?"MinorUnits":"Description";
        Assert.True(payload.ValueKind==JsonValueKind.Object&&(payload.TryGetProperty(field,out _)||payload.TryGetProperty(char.ToLowerInvariant(field[0])+field[1..],out _)),$"Missing required {field}; persisted Value={snapshot.Value}");
    }    [Fact] public async Task Stage5AuditFix_LegacyPreferenceDoesNotInventSourceVersion()
    {
        await using var f=await Fixture.CreateAsync();var (tenant,browser,series)=await NumberingScenarioAsync(f);var settings=await VatRead(browser,tenant);var basis=settings.Catalog.Exemptions[0];
        await VatWrite(browser,tenant,true,new(ExemptionMode:"Explicit",ExemptionId:basis.Id),settings.CompanyVersion);
        using(var scope=f.Scope()){var db=scope.ServiceProvider.GetRequiredService<AppDbContext>();await db.Database.ExecuteSqlInterpolatedAsync($"UPDATE VatPreferences SET SettingsJson=JSON_MODIFY(SettingsJson,'$.ExemptionSource',NULL) WHERE TenantId={tenant} AND UserId='' ");}
        var command=new CreateSalesInvoiceRequest(Guid.NewGuid(),Guid.NewGuid(),IssuanceDraft() with{NumberSeriesId=series.Id,Lines=[IssuanceDraft().Lines[0] with{TaxCode="zw",ExemptionMode="Inherit"}]});
        using var created=await browser.SendAsync(HttpMethod.Post,"/api/sales-invoices",command,tenantId:tenant);Assert.True(created.IsSuccessStatusCode,await created.Content.ReadAsStringAsync());var invoice=(await ReadSalesDocumentAsync(created.Content))!;
        Assert.Equal(basis.Text,invoice.Draft.Lines[0].ExemptionBasis!.Text);Assert.Null(invoice.Draft.Lines[0].ExemptionReference);
        using var replay=await browser.SendAsync(HttpMethod.Post,"/api/sales-invoices",command,tenantId:tenant);Assert.True(replay.IsSuccessStatusCode,await replay.Content.ReadAsStringAsync());
    }
    [Fact] public async Task Stage5AuditFix_CompleteSnapshotsRemainIndependentAfterPublicationAndReplay()
    {
        await using var f=await Fixture.CreateAsync();var (tenant,browser,series)=await NumberingScenarioAsync(f);var command=new CreateSalesInvoiceRequest(Guid.NewGuid(),Guid.NewGuid(),IssuanceDraft() with{NumberSeriesId=series.Id});
        using var create=await browser.SendAsync(HttpMethod.Post,"/api/sales-invoices",command,tenantId:tenant);Assert.True(create.IsSuccessStatusCode,await create.Content.ReadAsStringAsync());var original=(await ReadSalesDocumentAsync(create.Content))!;
        using(var scope=f.Scope()){var db=scope.ServiceProvider.GetRequiredService<AppDbContext>();var p=(await new SqlReferenceCatalog(db).ReadAsync())!;await new ReferenceCatalogPublisher(db).PublishAsync(p with{Sequence=p.Sequence+1,Version="fix-snapshot-"+Guid.NewGuid().ToString("N"),VatRates=p.VatRates.Select(v=>v with{Description="Updated VAT"}).ToArray(),Currencies=p.Currencies.Select(c=>c with{Name="Updated currency"}).ToArray()});}
        using var update=await browser.SendAsync(HttpMethod.Put,$"/api/sales-invoices/{original.Id}",new UpdateSalesInvoiceRequest(original.Version,original.Draft with{Notes="unrelated edit"}),tenantId:tenant);Assert.True(update.IsSuccessStatusCode,await update.Content.ReadAsStringAsync());var edited=(await ReadSalesDocumentAsync(update.Content))!;
        Assert.Equal(original.Draft.CurrencyReference,edited.Draft.CurrencyReference);Assert.Equal(original.Draft.Lines[0].VatReference,edited.Draft.Lines[0].VatReference);Assert.DoesNotContain("Updated",edited.Draft.CurrencyReference!.Value);Assert.DoesNotContain("Updated",edited.Draft.Lines[0].VatReference!.Value);
        using var confirm=await browser.SendAsync(HttpMethod.Put,$"/api/sales-invoices/{edited.Id}",new UpdateSalesInvoiceRequest(edited.Version,edited.Draft with{Fa3=edited.Draft.Fa3 with{Qualifications=SalesInvoiceSnapshotTestData.ConfirmedQualificationsDto()}}),tenantId:tenant); Assert.True(confirm.IsSuccessStatusCode,await confirm.Content.ReadAsStringAsync()); edited=(await ReadSalesDocumentAsync(confirm.Content))!;
        using var approve=await browser.SendAsync(HttpMethod.Post,$"/api/sales-invoices/{edited.Id}/approve",new ApproveSalesInvoiceRequest(edited.Version,edited.Revision),tenantId:tenant);Assert.True(approve.IsSuccessStatusCode,await approve.Content.ReadAsStringAsync());
        using var replay=await browser.SendAsync(HttpMethod.Post,"/api/sales-invoices",command,tenantId:tenant);Assert.True(replay.IsSuccessStatusCode,await replay.Content.ReadAsStringAsync());
        using var history=await browser.SendAsync(HttpMethod.Get,$"/api/sales-invoices/{edited.Id}/history",tenantId:tenant);Assert.Equal(HttpStatusCode.OK,history.StatusCode);
    }}
