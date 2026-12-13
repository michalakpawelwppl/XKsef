using System.Net;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using xKsef.Contracts.ReferenceData;
using xKsef.Contracts.SalesInvoices;
using xKsef.Domain.ReferenceData;
using xKsef.Infrastructure.Persistence;
using xKsef.Infrastructure.ReferenceData;

namespace xKsef.Tests.Integration;

public sealed partial class BrowserAuthenticationTests
{
    [Theory]
    [InlineData(true, false, false)] [InlineData(true, false, true)]
    [InlineData(false, false, false)] [InlineData(false, false, true)]
    [InlineData(true, true, false)] [InlineData(true, true, true)]
    [InlineData(false, true, false)] [InlineData(false, true, true)]
    public async Task Stage5ReauditFix_HistoricalPreferenceSurvivesMissingIdAndUnrelatedSave(bool company, bool legacy, bool replace)
    {
        await using var f = await Fixture.CreateAsync(); var (tenant, browser, series) = await NumberingScenarioAsync(f);
        var initial = await VatRead(browser, tenant); var chosen = initial.Catalog.Exemptions[0]; var key = company ? "" : f.UserId;
        await VatWrite(browser, tenant, company, new(ExemptionMode: "Explicit", ExemptionId: chosen.Id), null);
        VatPreferences frozen;
        using (var scope = f.Scope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            if (legacy) await db.Database.ExecuteSqlInterpolatedAsync($"UPDATE VatPreferences SET SettingsJson=JSON_MODIFY(SettingsJson,'$.ExemptionSource',NULL) WHERE TenantId={tenant} AND UserId={key}");
            frozen = JsonSerializer.Deserialize<VatPreferences>((await db.Set<VatPreferenceRow>().SingleAsync(x => x.TenantId == tenant && x.UserId == key)).SettingsJson)!;
            var p = (await new SqlReferenceCatalog(db).ReadAsync())!;
            await new ReferenceCatalogPublisher(db).PublishAsync(p with { Sequence = p.Sequence + 1, Version = "reaudit-missing-" + Guid.NewGuid().ToString("N"), Exemptions = replace ? p.Exemptions.Select(e => e.Id == chosen.Id ? e with { Id = e.Id + "-new", Text = "New edition text" } : e).ToArray() : p.Exemptions.Where(e => e.Id != chosen.Id).ToArray() });
        }
        var read = await VatRead(browser, tenant); var stored = (company ? read.Company : read.User)!;
        Assert.DoesNotContain(read.Catalog.Exemptions, e => e.Id == chosen.Id);
        Assert.Equal(chosen.Id, stored.ExemptionId); Assert.Equal(chosen.Text, stored.Exemption!.Text); Assert.Equal((int)Enum.Parse<xKsef.Domain.SalesInvoices.ExemptionBasisKind>(chosen.Kind), stored.Exemption.Kind);
        // Client-supplied content must not rewrite a frozen catalog selection, even after its ID disappears.
        var saved = await VatWrite(browser, tenant, company, stored with { DefaultCode = "8", Exemption = new(Kind: 2, Text: "Forged replacement") }, company ? read.CompanyVersion : read.UserVersion);
        Assert.Equal("8", saved.DefaultCode); Assert.Equal(chosen.Text, saved.DefaultExemption!.Text);
        using (var scope = f.Scope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var persisted = JsonSerializer.Deserialize<VatPreferences>((await db.Set<VatPreferenceRow>().SingleAsync(x => x.TenantId == tenant && x.UserId == key)).SettingsJson)!;
            Assert.Equal(frozen.Exemption, persisted.Exemption); Assert.Equal(frozen.ExemptionSource, persisted.ExemptionSource); Assert.Equal(frozen.ExemptionId, persisted.ExemptionId);
        }
        var source = IssuanceDraft();
        var draft = source with { NumberSeriesId = series.Id, Fa3 = source.Fa3 with { Qualifications = source.Fa3.Qualifications with { HasExemptSales = new(2, null, true) } }, Lines = [source.Lines[0] with { TaxCode = "zw", ExemptionMode = "Inherit" }] };
        var command = new CreateSalesInvoiceRequest(Guid.NewGuid(), Guid.NewGuid(), draft);
        using var create = await browser.SendAsync(HttpMethod.Post, "/api/sales-invoices", command, tenantId: tenant);
        Assert.True(create.IsSuccessStatusCode, await create.Content.ReadAsStringAsync()); var invoice = (await ReadSalesDocumentAsync(create.Content))!;
        var line = invoice.Draft.Lines[0]; Assert.Equal(chosen.Text, line.ExemptionBasis!.Text); Assert.Equal(stored.Exemption.Kind, line.ExemptionBasis.Kind);
        if (legacy) Assert.Null(line.ExemptionReference);
        else
        {
            Assert.Equal(initial.Catalog.Version, line.ExemptionReference!.Version); Assert.Equal(initial.Catalog.Sequence, line.ExemptionReference.Sequence);
            Assert.Equal(chosen.Id, line.ExemptionReference.EntryId); Assert.Equal(company ? "Company" : "User", line.ExemptionReference.Origin); Assert.Equal(frozen.ExemptionSource!.Value, line.ExemptionReference.Value);
        }
        var approval = new ApproveSalesInvoiceRequest(invoice.Version, invoice.Revision, Guid.NewGuid());
        using var approve = await browser.SendAsync(HttpMethod.Post, $"/api/sales-invoices/{invoice.Id}/approve", approval, tenantId: tenant); Assert.True(approve.IsSuccessStatusCode, await approve.Content.ReadAsStringAsync());
        using var replay = await browser.SendAsync(HttpMethod.Post, "/api/sales-invoices", command, tenantId: tenant); Assert.True(replay.IsSuccessStatusCode, await replay.Content.ReadAsStringAsync());
        using var replayApprove = await browser.SendAsync(HttpMethod.Post, $"/api/sales-invoices/{invoice.Id}/approve", approval, tenantId: tenant); Assert.True(replayApprove.IsSuccessStatusCode, await replayApprove.Content.ReadAsStringAsync());
        using var get = await browser.SendAsync(HttpMethod.Get, $"/api/sales-invoices/{invoice.Id}", tenantId: tenant); var reread = (await ReadSalesDocumentAsync(get.Content))!;
        Assert.Equal(line.ExemptionReference, reread.Draft.Lines[0].ExemptionReference); Assert.Equal(line.ExemptionBasis, reread.Draft.Lines[0].ExemptionBasis);
        using (var scope = f.Scope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var row = await db.Set<xKsef.Domain.SalesInvoices.SalesInvoiceApproval>().SingleAsync(x => x.SalesInvoiceId == invoice.Id);
            var captured = new xKsef.Application.SalesInvoices.Snapshots.SalesInvoiceApprovalSnapshotReader().Read(row).Input!.Lines![0];
            if (legacy) Assert.Null(captured.ExemptionReference);
            else
            {
                var reference = line.ExemptionReference!; var storedReference = captured.ExemptionReference!;
                Assert.Equal(reference.Sequence, storedReference.Sequence); Assert.Equal(reference.Version, storedReference.Version); Assert.Equal(reference.EntryId, storedReference.EntryId); Assert.Equal(reference.Value, storedReference.Value); Assert.Equal(reference.Origin, storedReference.Origin);
            }
            Assert.Equal(line.ExemptionBasis!.Version, captured.ExemptionBasis!.Version); Assert.Equal(line.ExemptionBasis.Kind, captured.ExemptionBasis.Kind); Assert.Equal(line.ExemptionBasis.Text, captured.ExemptionBasis.Text);
        }
        // An unknown ID is not a new selection, and a historical ID cannot be copied to another preference row.
        foreach (var target in new[] { (company, "unknown-new-id", company ? saved.CompanyVersion : saved.UserVersion), (!company, chosen.Id, company ? saved.UserVersion : saved.CompanyVersion) })
        {
            using var invalid = await browser.SendAsync(HttpMethod.Put, "/api/vat-settings/" + (target.Item1 ? "company" : "user"), new VatSettingsWriteRequest(new(ExemptionMode: "Explicit", ExemptionId: target.Item2), target.Item3), tenantId: tenant);
            Assert.Equal(HttpStatusCode.BadRequest, invalid.StatusCode); Assert.Contains("InvalidExemptionReference", await invalid.Content.ReadAsStringAsync());
        }
        var unchanged = await VatRead(browser, tenant); Assert.Equal(saved.CompanyVersion, unchanged.CompanyVersion); Assert.Equal(saved.UserVersion, unchanged.UserVersion);
    }

    [Theory]
    [InlineData(true, "catalog")] [InlineData(true, "custom")] [InlineData(true, "none")]
    [InlineData(false, "catalog")] [InlineData(false, "custom")] [InlineData(false, "none")]
    public async Task Stage5ReauditFix_HistoricalPreferenceCanBeConsciouslyReplaced(bool company, string choice)
    {
        await using var f = await Fixture.CreateAsync(); var (tenant, browser, _) = await NumberingScenarioAsync(f);
        var initial = await VatRead(browser, tenant); var chosen = initial.Catalog.Exemptions[0];
        await VatWrite(browser, tenant, company, new(ExemptionMode: "Explicit", ExemptionId: chosen.Id), null);
        using (var scope = f.Scope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>(); var p = (await new SqlReferenceCatalog(db).ReadAsync())!;
            await new ReferenceCatalogPublisher(db).PublishAsync(p with { Sequence = p.Sequence + 1, Version = "reaudit-change-" + Guid.NewGuid().ToString("N"), Exemptions = p.Exemptions.Select(e => e.Id == chosen.Id ? e with { Id = e.Id + "-new", Text = "Current proposal" } : e).ToArray() });
        }
        var read = await VatRead(browser, tenant); var current = read.Catalog.Exemptions.Single(e => e.Id == chosen.Id + "-new");
        VatPreferencesDto input = choice switch { "catalog" => new(ExemptionMode: "Explicit", ExemptionId: current.Id), "custom" => new(ExemptionMode: "Explicit", Exemption: new(Kind: 1, Text: "Own historical-independent text")), _ => new(ExemptionMode: "None") };
        var saved = await VatWrite(browser, tenant, company, input, company ? read.CompanyVersion : read.UserVersion);
        using var finalScope = f.Scope(); var finalDb = finalScope.ServiceProvider.GetRequiredService<AppDbContext>(); var key = company ? "" : f.UserId;
        var persisted = JsonSerializer.Deserialize<VatPreferences>((await finalDb.Set<VatPreferenceRow>().SingleAsync(x => x.TenantId == tenant && x.UserId == key)).SettingsJson)!;
        Assert.Equal(company ? "Company" : "User", saved.ExemptionOrigin);
        if (choice == "catalog")
        {
            Assert.Equal(current.Id, persisted.ExemptionId); Assert.Equal(current.Text, saved.DefaultExemption!.Text); Assert.Equal(read.Catalog.Version, persisted.ExemptionSource!.Version); Assert.Equal(read.Catalog.Sequence, persisted.ExemptionSource.Sequence);
        }
        else
        {
            Assert.Null(persisted.ExemptionId); Assert.Null(persisted.ExemptionSource);
            if (choice == "custom") { Assert.Equal(input.Exemption!.Text, saved.DefaultExemption!.Text); Assert.Equal(input.Exemption.Kind, saved.DefaultExemption.Kind); }
            else { Assert.Null(saved.DefaultExemption); Assert.Equal("None", persisted.ExemptionMode); }
        }
    }
}
