using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using xKsef.Application.ReferenceData;
using xKsef.Application.Tenants;
using xKsef.Contracts.ReferenceData;
using xKsef.Contracts.SalesInvoices;
using xKsef.Domain.ReferenceData;
using xKsef.Domain.SalesInvoices;
using xKsef.Infrastructure.Persistence;

namespace xKsef.Infrastructure.ReferenceData;

public sealed class VatSettingsService(AppDbContext db, ITenantPermissionService permissions) : IVatSettingsService
{
    private async Task Authorize(Guid tenant, string user, bool manage, CancellationToken ct)
    {
        var permission = manage ? TenantPermissions.PermissionsManage : TenantPermissions.SalesInvoicesRead;
        if (!await permissions.HasPermissionAsync(user, tenant, permission, ct)) throw new TenantPermissionDeniedException(permission);
    }
    internal async Task Lock(Guid tenant, bool write, CancellationToken ct)
    {
        var key = $"xKsef:vat-settings:{tenant:N}";
        if (!(write ? await SqlTransactionLocks.AcquireAsync(db, key, 10000, ct) : await SqlTransactionLocks.AcquireSharedAsync(db, key, 10000, ct))) throw new SalesInvoiceConflictException();
    }
    internal async Task<(ReferenceCatalogPackage Catalog, VatPreferenceRow? Company, VatPreferenceRow? User, EffectiveVatPreferences Effective)> Load(Guid tenant, string user, CancellationToken ct)
    {
        var p = await new SqlReferenceCatalog(db).ReadAsync(ct) ?? throw new ReferenceCatalogException("ReferenceCatalogNotPublished");
        var rows = await db.Set<VatPreferenceRow>().AsNoTracking().Where(x => x.TenantId == tenant && (x.UserId == "" || x.UserId == user)).ToArrayAsync(ct);
        var company = rows.SingleOrDefault(x => x.UserId == ""); var own = rows.SingleOrDefault(x => x.UserId == user);
        var effective = VatPreferenceResolver.Resolve(p.VatRates.Select(x => x.Code).ToArray(), Read(company), Read(own));
        return (p, company, own, effective);
    }
    private static VatPreferences? Read(VatPreferenceRow? row) => row is null ? null : JsonSerializer.Deserialize<VatPreferences>(row.SettingsJson)!;
    private static InvoiceExemptionBasisDto? BasisDto(InvoiceExemptionBasisData? b) => b is null ? null : new(b.Version, (int?)b.Kind, b.Text);
    private static VatPreferencesDto? Dto(VatPreferences? p) => p is null ? null : new(p.EnabledCodes, p.Order, p.DefaultCode, p.ExemptionMode, BasisDto(p.Exemption), p.ExemptionId);
    private async Task<VatSettingsDto> Result(Guid tenant, string user, CancellationToken ct)
    {
        var (p, company, own, e) = await Load(tenant, user, ct);
        return new(ReferenceCatalogReadService.ToDto(p), Dto(Read(company)), company is null ? null : Convert.ToBase64String(company.RowVersion), Dto(Read(own)), own is null ? null : Convert.ToBase64String(own.RowVersion),
            e.Codes, e.DefaultCode, e.DefaultOrigin, BasisDto(e.Exemption), e.ExemptionOrigin, await permissions.HasPermissionAsync(user, tenant, TenantPermissions.PermissionsManage, ct));
    }
    public async Task<VatSettingsDto> ReadAsync(Guid tenant, string user, CancellationToken ct)
    {
        await using var tx = db.Database.CurrentTransaction is null ? await TenantAuthorizationTransactions.BeginBusinessAsync(db, tenant, [], cancellationToken: ct) : null;
        await Authorize(tenant, user, false, ct); await Lock(tenant, false, ct);
        var result = await Result(tenant, user, ct); await Authorize(tenant, user, false, ct);
        if (tx is not null) await tx.CommitAsync(ct); return result;
    }
    public async Task<VatSettingsDto> WriteAsync(Guid tenant, string user, bool company, VatSettingsWriteRequest request, CancellationToken ct)
    {
        await using var tx = await TenantAuthorizationTransactions.BeginBusinessAsync(db, tenant, [], cancellationToken: ct);
        await Authorize(tenant, user, false, ct); await Authorize(tenant, user, company, ct); await Lock(tenant, true, ct);
        var (p, _, _, _) = await Load(tenant, user, ct);
        var key = company ? "" : user;
        var row = await db.Set<VatPreferenceRow>().SingleOrDefaultAsync(x => x.TenantId == tenant && x.UserId == key, ct);
        if (request.Version != (row is null ? null : Convert.ToBase64String(row.RowVersion))) throw new SalesInvoiceConflictException();
        if (request.Settings is { } dto)
        {
            var input = new VatPreferences(dto.EnabledCodes, dto.Order, dto.DefaultCode, dto.ExemptionMode, dto.Exemption is null ? null : new() { Kind = (ExemptionBasisKind?)dto.Exemption.Kind, Text = dto.Exemption.Text }, dto.ExemptionId);
            if (input.ExemptionId is { } id)
            {
                var old = Read(row);
                // Keeping an existing selection does not select from the current edition.
                // Its stored content and provenance (including unknown legacy provenance) stay frozen.
                if (old?.ExemptionId == id) input = input with { Exemption = old.Exemption, ExemptionSource = old.ExemptionSource };
                else
                {
                    var b = p.Exemptions.SingleOrDefault(x => x.Id == id) ?? throw new ReferenceCatalogException("InvalidExemptionReference");
                    input = input with { Exemption = new() { Kind = b.Kind, Text = b.Text }, ExemptionSource = new(p.Sequence, p.Version, b.Id, JsonSerializer.Serialize(new InvoiceExemptionBasisData { Kind = b.Kind, Text = b.Text }), "Catalog") };
                }
            }
            VatPreferenceResolver.Validate(input, p.VatRates.Select(x => x.Code).ToArray(), company);
            if (row is null) { row = new() { TenantId = tenant, UserId = key }; db.Add(row); }
            row.SettingsJson = JsonSerializer.Serialize(input);
            // An explicit settings write/reset is a new selection context even when its effective values are unchanged.
            if (db.Entry(row).State != EntityState.Added) db.Entry(row).Property(x => x.SettingsJson).IsModified = true;
        }
        else if (row is not null) db.Remove(row);
        await db.SaveChangesAsync(ct); await Authorize(tenant, user, false, ct); await Authorize(tenant, user, company, ct);
        var result = await Result(tenant, user, ct); await tx.CommitAsync(ct); return result;
    }
    public async Task<SalesInvoiceDraft> ResolveAsync(Guid tenant, string user, SalesInvoiceDraft draft, SalesInvoiceDraft? previous, CancellationToken ct)
    {
        // Resolve catalog values without promoting an invalid input model version before domain validation.
        draft = draft with { Currency = (draft.Currency ?? "").Trim().ToUpperInvariant() };
        await using var tx = db.Database.CurrentTransaction is null ? await TenantAuthorizationTransactions.BeginBusinessAsync(db, tenant, [], cancellationToken: ct) : null;
        await Authorize(tenant, user, false, ct); await Lock(tenant, false, ct);
        var (p, _, _, effective) = await Load(tenant, user, ct);
        var resolved = ResolveLoaded(draft, previous, p, effective);
        if (tx is not null) await tx.CommitAsync(ct);
        return resolved;
    }
    internal static SalesInvoiceDraft ResolveLoaded(SalesInvoiceDraft draft, SalesInvoiceDraft? previous, ReferenceCatalogPackage p, EffectiveVatPreferences effective)
    {
        ReferenceValueSnapshot Snapshot(string id, string value, string origin) => new(p.Sequence, p.Version, id, value, origin);
        var currency = previous?.Currency == draft.Currency ? previous.CurrencyReference : null;
        if (previous?.Currency != draft.Currency)
        {
            var c = p.Currencies.SingleOrDefault(x => x.Code == draft.Currency && x.IsActive && x.MinorUnits == 2 && Fa3ReferenceVocabulary.AllowsCurrency(x.Code) && xKsef.Domain.SalesInvoices.Calculation.SalesInvoiceCurrencies.Supports(x.Code)) ?? throw new ReferenceCatalogException("UnsupportedCurrencySelection");
            currency = Snapshot(c.Code, JsonSerializer.Serialize(new { Format = "technical-v1", c.Code, c.Name, c.Symbol, c.MinorUnits }), previous is null && c.Code == "PLN" ? "System" : "Explicit");
        }
        var oldLines = previous?.Lines.ToDictionary(x => x.Id) ?? [];
        var lines = draft.Lines.Select(line =>
        {
            oldLines.TryGetValue(line.Id, out var old);
            if (old is null || old.TaxCode != line.TaxCode) line = line with { ExemptionMode = line.ExemptionMode ?? (line.ExemptionBasis is null ? "Inherit" : "Explicit") };
            if (line.ExemptionMode is not (null or "Inherit" or "None" or "Explicit") || line.ExemptionReferenceId is { Length: > 80 } || line.TaxSelectionOrigin is not (null or "Default" or "Explicit")) throw new ReferenceCatalogException("InvalidReferenceSelection");
            var unchanged = old?.TaxCode == line.TaxCode;
            var vat = p.VatRates.SingleOrDefault(x => x.Code == line.TaxCode) ?? throw new ReferenceCatalogException("InvalidVatCode");
            if (!unchanged && !effective.Codes.Contains(line.TaxCode)) throw new ReferenceCatalogException("VatCodeUnavailable");
            var origin = line.TaxSelectionOrigin == "Default" && effective.DefaultCode == line.TaxCode ? effective.DefaultOrigin : "Explicit";
            var snapshot = unchanged ? old!.VatReference : Snapshot(vat.Id, JsonSerializer.Serialize(new { Format = "technical-v1", vat.Code, vat.Value, vat.NumericRateValue, vat.Treatment, vat.Description }), origin);
            // Legacy metadata stays unknown. Client-supplied snapshot contents never establish provenance.
            var basis = line.ExemptionBasis; var basisSnapshot = unchanged && old?.ExemptionBasis == basis && old?.ExemptionMode == line.ExemptionMode ? old!.ExemptionReference : null;
            if (old?.TaxCode == "zw" && line.TaxCode != "zw") { basis = null; basisSnapshot = null; line = line with { ExemptionMode = "Inherit", ExemptionReferenceId = null }; }
            if (line.TaxCode == "zw" && (old is null || !unchanged || old.ExemptionMode != line.ExemptionMode || old.ExemptionBasis != basis || old.ExemptionReferenceId != line.ExemptionReferenceId))
            {
                if (line.ExemptionMode == "Inherit") basis = effective.Exemption;
                else if (line.ExemptionMode == "None") basis = null;
                else if (line.ExemptionMode != "Explicit") throw new ReferenceCatalogException("InvalidExemptionMode");
                if (line.ExemptionMode == "Explicit" && line.ExemptionReferenceId is { } id)
                {
                    var b = p.Exemptions.SingleOrDefault(x => x.Id == id) ?? throw new ReferenceCatalogException("InvalidExemptionReference");
                    basis = new() { Kind = b.Kind, Text = b.Text };
                }
                if (basis is not null) basisSnapshot = Snapshot(line.ExemptionMode == "Inherit" ? effective.ExemptionId ?? "custom" : line.ExemptionReferenceId ?? "custom", JsonSerializer.Serialize(basis), line.ExemptionMode == "Inherit" ? effective.ExemptionOrigin : "Explicit");
                else basisSnapshot = Snapshot("none", "null", line.ExemptionMode == "Inherit" ? effective.ExemptionOrigin : "Explicit");
                if (line.ExemptionMode == "Inherit" && effective.ExemptionId is not null) basisSnapshot = effective.ExemptionSource is { } source ? source with { Origin = effective.ExemptionOrigin } : null;
            }
            return line with { VatReference = snapshot, ExemptionReference = basisSnapshot, ExemptionBasis = basis };
        }).ToArray();
        return draft with { CurrencyReference = currency, Lines = lines };
    }
    public async Task VerifyWriteAsync(Guid tenant, string user, SalesInvoiceDraft draft, SalesInvoiceDraft? previous, CancellationToken ct)
    {
        var resolved = await ResolveAsync(tenant, user, draft, previous, ct);
        if (resolved.CurrencyReference != draft.CurrencyReference || !resolved.Lines.Select(x => (x.VatReference, x.ExemptionReference, x.ExemptionBasis)).SequenceEqual(draft.Lines.Select(x => (x.VatReference, x.ExemptionReference, x.ExemptionBasis)))) throw new SalesInvoiceConflictException();
    }
}
