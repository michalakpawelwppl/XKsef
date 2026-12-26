using System.Security.Cryptography;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using xKsef.Application.SalesInvoices;
using xKsef.Application.Tenants;
using xKsef.Contracts.SalesInvoices;
using xKsef.Domain.Products;
using xKsef.Domain.ReferenceData;
using xKsef.Domain.SalesInvoices;
using xKsef.Infrastructure.Persistence;
using xKsef.Infrastructure.Persistence.Repositories;
using xKsef.Infrastructure.ReferenceData;

namespace xKsef.Infrastructure.Products;

public sealed class SalesInvoiceProductSources(AppDbContext db, ITenantPermissionService permissions) : ISalesInvoiceProductSources
{
    private static readonly System.Diagnostics.ActivitySource Diagnostics = new("xKsef.ProductSources");
    private sealed record Sources(ReferenceCatalogPackage Catalog, EffectiveVatPreferences Effective, string Integrity, string? Company, string? User, IReadOnlyDictionary<Guid, Product> Products);
    private async Task Authorize(Guid tenant, string actor, bool products, bool write, CancellationToken ct)
    {
        foreach (var permission in new[] { TenantPermissions.SalesInvoicesRead, TenantPermissions.SalesInvoicesEditDraft }.Concat(products ? new[] { TenantPermissions.ProductsRead } : []).Concat(write ? new[] { TenantPermissions.ProductsWrite } : []))
            if (!await permissions.HasPermissionAsync(actor, tenant, permission, ct)) throw new TenantPermissionDeniedException(permission);
    }
    private async Task<Sources> Load(Guid tenant, string actor, IEnumerable<Guid> requested, IEnumerable<(Guid ProductId, string Currency)> requestedPrices, CancellationToken ct, Guid? invoice = null)
    {
        // One acquisition point: document/header precede settings, publication and globally ordered product resources.
        var vat = new VatSettingsService(db, permissions);
        var ids = TenantAuthorizationTransactions.OrderIds(requested).ToArray();
        if (invoice is { } document) await SalesInvoiceSourceLocks.AcquireAsync(db, tenant, document, ids, ct);
        else
        {
            await vat.Lock(tenant, false, ct);
            await ReferenceCatalogTransactions.LockAsync(db, "Shared", ct);
            foreach (var batch in ids.Chunk(100)) await ProductWriteGuard.LockReadAsync(db, tenant, batch, ct);
        }
        var (catalog, company, user, effective) = await vat.Load(tenant, actor, ct);
        var products = new Dictionary<Guid, Product>();
        foreach (var batch in ids.Chunk(2000))
            foreach (var product in await db.Set<Product>().TagWith("xKsef:ProductSources:Products").AsNoTracking().Where(p => p.TenantId == tenant && batch.Contains(p.Id)).ToArrayAsync(ct)) products.Add(product.Id, product);
        foreach (var batch in requestedPrices.Distinct().Chunk(2000))
        {
            var json = JsonSerializer.Serialize(batch.Select(p => new { p.ProductId, p.Currency }));
            var prices = await db.Set<ProductPrice>().FromSqlInterpolated($"SELECT p.* FROM ProductPrices p JOIN OPENJSON({json}) WITH (ProductId uniqueidentifier '$.ProductId', Currency nvarchar(3) '$.Currency') requested ON requested.ProductId=p.ProductId AND requested.Currency=p.Currency WHERE p.TenantId={tenant}").TagWith("xKsef:ProductSources:Prices").AsNoTracking().ToArrayAsync(ct);
            foreach (var price in prices) if (products.TryGetValue(price.ProductId, out var product)) product.Prices.Add(price);
        }
        return new(catalog, effective, catalog.ContentHash(), company is null ? null : Convert.ToBase64String(company.RowVersion), user is null ? null : Convert.ToBase64String(user.RowVersion), products);
    }
    private static ProductSelectionContext Context(Guid id, Guid tenant, string actor, Guid? invoice, string? version, string currency, Sources sources)
        => new(id, 1, tenant, actor, invoice, version, currency, sources.Catalog.Sequence, sources.Catalog.Version, sources.Integrity, sources.Company, sources.User);
    private static void CheckContext(ProductSelectionContext expected, Guid tenant, string actor, Guid? invoice, string? version, Sources sources)
    {
        if (expected is null || expected.Id == Guid.Empty || expected.Format != 1 || expected.Currency is not { Length: 3 } || expected.Currency != expected.Currency.Trim().ToUpperInvariant()) throw new ArgumentException("Invalid product selection context.");
        if (expected.InvoiceVersion is not null) ProductSourceSnapshot.ValidateVersion(expected.InvoiceVersion);
        if (expected != Context(expected.Id, tenant, actor, invoice, version, expected.Currency, sources)) throw Conflict();
    }
    private static ProductSourceSnapshot Snapshot(Product product, string currency, string? explicitTaxCode, Sources sources)
    {
        var p = product.Data; var catalog = sources.Catalog;
        var resolved = VatPreferenceResolver.ResolveProduct(sources.Effective, p, explicitTaxCode);
        if (resolved.Code is not null && !catalog.VatRates.Any(v => v.Code == resolved.Code)) throw new ReferenceCatalogException("InvalidVatCode");
        var vat = resolved.Code is null ? null : catalog.VatRates.Single(v => v.Code == resolved.Code);
        var vatReference = vat is null ? null : resolved.Origin == "Product" ? p.VatReference is { } stored ? stored with { Origin = "Product" } : null
            : new ReferenceValueSnapshot(catalog.Sequence, catalog.Version, vat.Id, JsonSerializer.Serialize(vat), resolved.Origin);
        var basisReference = resolved.BasisSource is { } reference ? reference with { Origin = resolved.BasisOrigin } : resolved.Basis is null ? null
            : new ReferenceValueSnapshot(catalog.Sequence, catalog.Version, resolved.BasisId ?? "custom", JsonSerializer.Serialize(resolved.Basis), resolved.BasisOrigin);
        var version = Convert.ToBase64String(product.RowVersion);
        var price = product.Prices.SingleOrDefault(p => p.Currency == currency);
        return new(1, product.Id, new(version, p.Name), new(version, new(p.Code, p.Unit, p.Gtin, p.Pkwiu, p.Cn, p.Pkob, p.Gtu, p.Procedure)),
            new(version, new(p.DefaultTaxCode, resolved.Code, null, vatReference, resolved.Origin, p.VatReference)),
            new(version, new(p.ExemptionMode, resolved.Mode, resolved.Basis, resolved.BasisId, basisReference, resolved.BasisOrigin, p.Exemption, p.ExemptionId, p.ExemptionReference)), new(version, p.Annex15),
            new(version, new(currency, price is not null, price?.Amount, price?.PriceBasis, price?.CurrencyReference)));
    }
    private static ProductSourceGroups Mask(ProductSourceSelection step)
    {
        if (step is null || step.StepId == Guid.Empty || step.ContextId == Guid.Empty || step.ProductId == Guid.Empty || step.Kind is not ("Select" or "LinkCreated" or "Refresh")
            || (step.Groups & ~ProductSourceGroups.All) != 0 || step.Groups.HasFlag(ProductSourceGroups.Vat) != step.Groups.HasFlag(ProductSourceGroups.Exemption)
            || step.Kind != "Refresh" && step.Groups != ProductSourceGroups.All) throw new ArgumentException("Invalid product selection.");
        Span<byte> digest = stackalloc byte[32];
        if (step.ResultDigest is null || !Convert.TryFromBase64String(step.ResultDigest, digest, out var length) || length != 32) throw new ArgumentException("Invalid source digest.");
        ProductSourceSnapshot.ValidateVersion(step.ProductVersion);
        return step.Kind == "Refresh" ? step.Groups : ProductSourceGroups.All;
    }
    private static string Digest(Guid line, ProductSourceSelection step, ProductSelectionContext context, ProductSourceSnapshot source)
    {
        var groups = Mask(step);
        return Convert.ToBase64String(SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(new { Format = 1, LineId = line, step.Kind, step.ProductId, step.ProductVersion, step.Groups, step.ExplicitTaxCode, step.CreationIdentity, Context = context,
            Name = groups.HasFlag(ProductSourceGroups.Name) ? source.Name : null, Identity = groups.HasFlag(ProductSourceGroups.Identity) ? source.Identity : null,
            Vat = groups.HasFlag(ProductSourceGroups.Vat) ? source.Vat : null, Exemption = groups.HasFlag(ProductSourceGroups.Exemption) ? source.Exemption : null,
            Annex15 = groups.HasFlag(ProductSourceGroups.Annex15) ? source.Annex15 : null, Price = groups.HasFlag(ProductSourceGroups.Price) ? source.Price : null })));
    }
    // Both frozen hash preimages already contain their version; the immutable record binds it to this product.
    internal static string CreationIdentity(Product p) => Convert.ToBase64String(p.CreationPayloadHash);
    private static void CheckProduct(Product p, ProductSourceSelection step, string actor, Guid? invoice, Guid line)
    {
        if (!p.IsActive) throw new ProductException("ProductInactive", conflict: true);
        if (Convert.ToBase64String(p.RowVersion) != step.ProductVersion) throw Conflict();
        if (step.Kind == "LinkCreated" && (p.CreatedBy != actor || p.UpdatedAt != p.CreatedAt || step.CreationIdentity != CreationIdentity(p) || p.CreationSource is { } origin && (origin.Kind == "SavedInvoiceLine" && origin.InvoiceId != invoice || origin.LineId != line))) throw Conflict();
    }
    private static Dictionary<Guid, ProductSourceGroups[]> Surviving(SalesInvoiceDraft draft)
    {
        if (draft.Lines is null || draft.Lines.Count > 20000 || draft.Lines.Any(l => l is null || l.Id == Guid.Empty) || draft.Lines.Select(l => l.Id).Distinct().Count() != draft.Lines.Count) throw new ArgumentException("Invalid lines.");
        var ids = new HashSet<Guid>(); var result = new Dictionary<Guid, ProductSourceGroups[]>();
        foreach (var line in draft.Lines)
        {
            var steps = line.SourceSelection ?? [];
            if (steps.Count > 32) throw new ArgumentException("Too many source steps.");
            var masks = new ProductSourceGroups[steps.Count]; var replaced = ProductSourceGroups.None;
            for (var i = steps.Count - 1; i >= 0; i--) { var mask = Mask(steps[i]); if (!ids.Add(steps[i].StepId)) throw new ArgumentException("Duplicate source step ID."); masks[i] = mask & ~replaced; replaced |= mask; }
            result[line.Id] = masks;
        }
        return result;
    }
    private sealed record CopyExpansion(SalesInvoiceDraft Draft, IReadOnlyDictionary<Guid, Guid> Origins, IReadOnlyList<Guid> Order, Dictionary<Guid, ProductSourceGroups[]> Masks);
    private static CopyExpansion WithCopySources(SalesInvoiceDraft draft, SalesInvoiceDraft? previous)
    {
        var copies = draft.ProductCopySources ?? [];
        if (draft.Lines is null || draft.Lines.Count > 10000 || draft.Lines.Any(l => l is null || l.Id == Guid.Empty) || draft.Lines.Select(l => l.Id).Distinct().Count() != draft.Lines.Count) throw new ArgumentException("Invalid lines.");
        var actual = draft.Lines.Select(l => l.Id).ToHashSet();
        if (copies.Count > 10000 || copies.Any(c => c is null || c.Steps is null || c.LineId == Guid.Empty || c.OriginLineId == Guid.Empty) || copies.Select(c => c.LineId).Distinct().Count() != copies.Count || copies.Any(c => actual.Contains(c.LineId))) throw new ArgumentException("Invalid copy definitions.");
        var origins = copies.ToDictionary(c => c.LineId, c => c.OriginLineId ?? c.LineId);
        var expanded = draft with { Lines = draft.Lines.Concat(copies.Select(c => new SalesInvoiceLineInput { Id = c.LineId, CopySourceLineId = c.CopySourceLineId, SourceSelection = c.Steps })).ToArray(), ProductCopySources = null };
        // Validate every declaration before pruning. Unused valid history is not a request to refresh its sources.
        var masks = Surviving(expanded);
        var contextArray = draft.ProductSelectionContexts ?? [];
        if (contextArray.Count > 2000 || contextArray.Any(c => c is null || c.Id == Guid.Empty || c.Format != 1 || string.IsNullOrWhiteSpace(c.ActorId) || c.TenantId == Guid.Empty || c.Currency is not { Length: 3 } || c.Currency != c.Currency.Trim().ToUpperInvariant()) || contextArray.Select(c => c.Id).Distinct().Count() != contextArray.Count) throw new ArgumentException("Invalid selection contexts.");
        foreach (var context in contextArray)
            foreach (var version in new[] { context.InvoiceVersion, context.CompanyVersion, context.UserVersion }) if (version is not null) ProductSourceSnapshot.ValidateVersion(version);
        var contexts = contextArray.Select(c => c.Id).ToHashSet();
        var old = previous?.Lines.Select(l => l.Id).ToHashSet() ?? [];
        var parents = new Dictionary<Guid, Guid>();
        foreach (var line in expanded.Lines)
        {
            if ((line.SourceSelection ?? []).Any(s => !contexts.Contains(s.ContextId))) throw new ArgumentException("Unknown selection context.");
            var origin = origins.GetValueOrDefault(line.Id, line.Id);
            if (line.CopySourceLineId is { } copy)
            {
                if (old.Contains(origin) || copy == line.Id) throw new ArgumentException("Invalid copy source.");
                if (origins.ContainsKey(copy)) parents.Add(line.Id, copy);
                else if (!old.Contains(copy)) throw new ArgumentException("Unsaved copies require a frozen copy definition.");
            }
            else if (origins.ContainsKey(line.Id) && !old.Contains(origin) && (line.SourceSelection?.Count ?? 0) == 0) throw new ArgumentException("Unknown copy origin.");
        }
        // Iterative validation also covers unreachable cycles and avoids a stack proportional to the document size.
        var colors = new Dictionary<Guid, int>(); var order = new List<Guid>();
        foreach (var line in expanded.Lines)
        {
            if (colors.GetValueOrDefault(line.Id) == 2) continue;
            var chain = new List<Guid>(); Guid? current = line.Id;
            while (current is { } id && colors.GetValueOrDefault(id) == 0)
            {
                colors[id] = 1; chain.Add(id); current = parents.TryGetValue(id, out var parent) ? parent : null;
            }
            if (current is { } repeated && colors.GetValueOrDefault(repeated) == 1) throw new ArgumentException("Cyclic line copy.");
            for (var i = chain.Count - 1; i >= 0; i--) { colors[chain[i]] = 2; order.Add(chain[i]); }
        }
        var savedProducts = previous?.Lines.ToDictionary(l => l.Id, l => l.SourceProductId) ?? [];
        var products = new Dictionary<Guid, Guid?>(); var inputs = expanded.Lines.ToDictionary(l => l.Id);
        foreach (var id in order)
        {
            var line = inputs[id]; var product = savedProducts.GetValueOrDefault(origins.GetValueOrDefault(id, id));
            if (line.CopySourceLineId is { } copy) product = origins.ContainsKey(copy) ? products[copy] : savedProducts.GetValueOrDefault(copy);
            foreach (var step in line.SourceSelection ?? [])
            {
                if (step.Kind == "Refresh" && product != step.ProductId) throw new ArgumentException("Refresh requires the linked product.");
                product = step.ProductId;
            }
            products[id] = product;
        }
        var needed = new HashSet<Guid>(actual);
        foreach (var start in actual)
        {
            var current = start;
            while (parents.TryGetValue(current, out var parent) && needed.Add(parent)) current = parent;
        }
        return new(expanded with { Lines = expanded.Lines.Where(l => needed.Contains(l.Id)).ToArray() }, origins, order.Where(needed.Contains).ToArray(), masks);
    }
    private static SalesInvoiceDraft Canonicalize(Guid tenant, string actor, Guid? invoice, string? version, CopyExpansion expansion, SalesInvoiceDraft? previous, Sources sources, IReadOnlySet<Guid>? actual = null)
    {
        var draft = expansion.Draft; var masks = expansion.Masks;
        var contextArray = draft.ProductSelectionContexts ?? [];
        if (contextArray.Count > 2000 || contextArray.Any(c => c is null) || contextArray.Select(c => c.Id).Distinct().Count() != contextArray.Count) throw new ArgumentException("Invalid selection contexts.");
        var contexts = contextArray.ToDictionary(c => c.Id); var old = previous?.Lines.ToDictionary(l => l.Id) ?? [];
        var inputs = draft.Lines.ToDictionary(l => l.Id); var resolved = new Dictionary<Guid, SalesInvoiceLineInput>();
        foreach (var id in expansion.Order)
        {
            var line = inputs[id]; var origin = expansion.Origins.GetValueOrDefault(id, id); old.TryGetValue(origin, out var saved);
            var source = saved?.ProductSourceSnapshot;
            if (line.CopySourceLineId is { } copy)
            {
                if (saved is not null || copy == id) throw new ArgumentException("Invalid copy source.");
                source = expansion.Origins.ContainsKey(copy) ? resolved[copy].ProductSourceSnapshot : old.TryGetValue(copy, out var original) ? original.ProductSourceSnapshot : throw new ArgumentException("Unknown copy source.");
            }
            var steps = line.SourceSelection ?? []; var surviving = masks[id];
            var semanticProduct = source?.ProductId;
            for (var i = 0; i < steps.Count; i++)
            {
                var step = steps[i];
                if (!contexts.TryGetValue(step.ContextId, out var context)) throw new ArgumentException("Unknown selection context.");
                if (step.Kind == "Refresh" && semanticProduct != step.ProductId) throw new ArgumentException("Refresh requires the linked product.");
                semanticProduct = step.ProductId;
                if (surviving[i] == ProductSourceGroups.None) continue;
                CheckContext(context, tenant, actor, invoice, version, sources);
                if (!sources.Products.TryGetValue(step.ProductId, out var product)) throw new KeyNotFoundException();
                CheckProduct(product, step, actor, invoice, origin);
                var candidate = Snapshot(product, context.Currency, step.ExplicitTaxCode, sources);
                if (Digest(origin, step, context, candidate) != step.ResultDigest) throw Conflict();
                if (step.Kind != "LinkCreated" && candidate.Vat.Value.TaxCode is null && surviving[i].HasFlag(ProductSourceGroups.Vat)) throw new ReferenceCatalogException("VatCodeUnavailable");
                // A later step may replace every group of an earlier product. Never reconstruct old versions from client JSON.
                source = source is null || source.ProductId != candidate.ProductId ? candidate : source.Merge(candidate, surviving[i]);
            }
            if (line.SourceProductId is { } supplied && supplied != source?.ProductId || line.ProductSourceSnapshot is { } claimed && claimed != source) throw new ArgumentException("Untrusted product source metadata.");
            var result = line with { SourceProductId = source?.ProductId, ProductSourceSnapshot = source, SourceSelection = null, CopySourceLineId = null };
            resolved.Add(id, result);
        }
        var lines = draft.Lines.Select(l => resolved[l.Id]).ToArray();
        // Use the canonical source only for matching actual values; later manual VAT/basis choices follow the existing resolver.
        var referencePrevious = previous?.Lines.ToDictionary(l => l.Id) ?? [];
        var referenceBaselines = new Dictionary<Guid, SalesInvoiceLineInput?>();
        foreach (var id in expansion.Order)
        {
            var input = inputs[id]; var line = resolved[id];
            var taxSelection = (input.SourceSelection ?? []).Where((s, i) => s.Kind != "LinkCreated" && masks[id][i].HasFlag(ProductSourceGroups.Vat)).Any();
            SalesInvoiceLineInput? baseline = old.GetValueOrDefault(expansion.Origins.GetValueOrDefault(id, id));
            if (input.CopySourceLineId is { } copy) baseline = expansion.Origins.ContainsKey(copy) ? referenceBaselines[copy] : old.GetValueOrDefault(copy);
            if (taxSelection && line.ProductSourceSnapshot is { } source)
            {
                var basis = source.Exemption.Value; var vat = source.Vat.Value;
                baseline = line with { TaxCode = vat.TaxCode ?? "", VatReference = vat.Reference, ExemptionMode = basis.Mode, ExemptionReferenceId = basis.ReferenceId, ExemptionBasis = basis.Basis, ExemptionReference = basis.Reference };
            }
            referenceBaselines[id] = baseline is null ? null : baseline with { Id = id };
        }
        foreach (var line in lines) if (referenceBaselines[line.Id] is { } baseline) referencePrevious[line.Id] = baseline;
        var referenceDraft = referencePrevious.Count == 0 && previous is null ? null : (previous ?? draft with { Currency = "", CurrencyReference = null }) with { Lines = referencePrevious.Values.ToArray() };
        return VatSettingsService.ResolveLoaded(draft with { Lines = actual is null ? lines : lines.Where(l => actual.Contains(l.Id)).ToArray(), ProductSelectionContexts = null }, referenceDraft, sources.Catalog, sources.Effective);
    }
    public async Task<SalesInvoiceDraft> PrepareAsync(Guid tenant, string actor, Guid invoice, byte[]? version, SalesInvoiceDraft draft, SalesInvoiceDraft? previous, CancellationToken ct)
    {
        using var activity = Diagnostics.StartActivity("prepare");
        activity?.SetTag("tenant.id", tenant.ToString()); activity?.SetTag("invoice.id", invoice.ToString());
        draft = draft with { Currency = (draft.Currency ?? "").Trim().ToUpperInvariant() };
        if (!TenantAuthorizationTransactions.IsProtected(db)) throw new InvalidOperationException("Prepare sources after acquiring document locks.");
        if (draft.Lines.Count > 10000) throw new ArgumentException("Too many invoice lines.");
        var actualIds = draft.Lines.Select(l => l.Id).ToHashSet();
        var expansion = WithCopySources(draft, previous); draft = expansion.Draft; var masks = expansion.Masks;
        if (expansion.Origins.Count > 0 && await new SalesInvoiceRepository(db).HasForeignIdsAsync(tenant, previous is null ? null : invoice, expansion.Origins.Values.Distinct().ToArray(), [], ct)) throw new ArgumentException("Foreign copy origin.");
        var used = draft.Lines.SelectMany(l => (l.SourceSelection ?? []).Where((_, i) => masks[l.Id][i] != ProductSourceGroups.None)).ToArray();
        var declared = draft.Lines.SelectMany(l => l.SourceSelection ?? []).ToArray();
        await Authorize(tenant, actor, declared.Length > 0, declared.Any(s => s.Kind == "LinkCreated"), ct);
        var contexts = (draft.ProductSelectionContexts ?? []).ToDictionary(c => c.Id);
        var prices = used.Where(s => s.Groups.HasFlag(ProductSourceGroups.Price)).Select(s => (s.ProductId, contexts.TryGetValue(s.ContextId, out var context) ? context.Currency : throw new ArgumentException("Unknown selection context.")));
        var sources = await Load(tenant, actor, used.Select(s => s.ProductId), prices, ct, invoice);
        var result = Canonicalize(tenant, actor, previous is null ? null : invoice, version is null ? null : Convert.ToBase64String(version), expansion, previous, sources, actualIds);
        result = result with { Lines = result.Lines.Where(l => actualIds.Contains(l.Id)).ToArray(), ProductCopySources = null };
        ProductSourceWriteGuard.Authorize(db, tenant, invoice, result.Lines);
        return result;
    }
    public async Task<ResolveProductSelectionsResponse> ResolveAsync(Guid tenant, string actor, ResolveProductSelectionsRequest request, CancellationToken ct)
    {
        request = request with { Currency = (request.Currency ?? "").Trim().ToUpperInvariant() };
        if (request.Items is null || request.Items.Count is < 1 or > 200 || request.Items.Any(i => i is null || i.Line is null || i.LineId == Guid.Empty || i.Line.Id != i.LineId || i.ProductId == Guid.Empty)
            || request.Items.Select(i => i.LineId).Distinct().Count() != request.Items.Count || request.Currency is not { Length: 3 } || request.InvoiceId is null && request.InvoiceVersion is not null) throw new ArgumentException("Invalid selection batch.");
        if (request.InvoiceId is not null) ProductSourceSnapshot.ValidateVersion(request.InvoiceVersion);
        await using var tx = await TenantAuthorizationTransactions.BeginBusinessAsync(db, tenant, request.InvoiceId is { } id ? [id] : [], cancellationToken: ct);
        await Authorize(tenant, actor, true, request.Items.Any(i => i.Kind == "LinkCreated"), ct);
        if (await new SalesInvoiceRepository(db).HasForeignIdsAsync(tenant, request.InvoiceId, request.Items.Select(i => i.LineId).ToArray(), [], ct)) throw new ArgumentException("Foreign line ID.");
        SalesInvoiceDraft? previous = null;
        if (request.InvoiceId is { } invoice)
        {
            var header = await db.SalesInvoices.AsNoTracking().Where(i => i.TenantId == tenant && i.Id == invoice).Select(i => new { i.RowVersion, i.DocumentStatus, i.ActiveOperationId, i.HasUncertainOutcome, i.Currency, i.CurrencyReference }).SingleOrDefaultAsync(ct) ?? throw new KeyNotFoundException();
            if (header.DocumentStatus != DocumentStatus.Draft || header.ActiveOperationId is not null || header.HasUncertainOutcome || Convert.ToBase64String(header.RowVersion) != request.InvoiceVersion) throw Conflict();
            var copySources = request.PriorCopySources ?? [];
            if (copySources.Count > 10000 || copySources.Any(c => c is null)) throw new ArgumentException("Invalid copy definitions.");
            var ids = request.Items.Select(i => i.LineId).Concat(request.Items.Where(i => i.Line.CopySourceLineId is not null).Select(i => i.Line.CopySourceLineId!.Value)).Concat(copySources.Select(c => c.OriginLineId ?? c.LineId)).Concat(copySources.Where(c => c.CopySourceLineId is not null).Select(c => c.CopySourceLineId!.Value)).Distinct().ToArray();
            var savedLines = await db.Set<SalesInvoiceLine>().TagWith("xKsef:OPT1:ProductSelectionLines").AsNoTracking().Where(l => l.TenantId == tenant && l.SalesInvoiceId == invoice && ids.Contains(l.Id)).ToArrayAsync(ct);
            previous = new() { Currency = header.Currency, CurrencyReference = header.CurrencyReference, Lines = savedLines.Select(l => l.ToInput()).ToArray() };
        }
        var inputs = SalesInvoiceContractMapper.ToDomain(new() { Lines = request.Items.Select(i => i.Line).ToArray(), ProductSelectionContexts = request.PriorContexts, ProductCopySources = request.PriorCopySources });
        var expansion = WithCopySources(inputs with { Currency = request.Currency }, previous); var priorDraft = expansion.Draft;
        if (expansion.Origins.Count > 0 && await new SalesInvoiceRepository(db).HasForeignIdsAsync(tenant, request.InvoiceId, expansion.Origins.Values.Distinct().ToArray(), [], ct)) throw new ArgumentException("Foreign copy origin.");
        var lines = priorDraft.Lines;
        var masks = expansion.Masks;
        var priorUsed = lines.SelectMany(l => (l.SourceSelection ?? []).Where((_, i) => masks[l.Id][i] != ProductSourceGroups.None)).ToArray();
        var write = request.Items.Any(i => i.Kind == "LinkCreated") || lines.Any(l => (l.SourceSelection ?? []).Any(s => s.Kind == "LinkCreated"));
        if (write) await Authorize(tenant, actor, true, true, ct);
        var priorContexts = (priorDraft.ProductSelectionContexts ?? []).ToDictionary(c => c.Id);
        var prices = request.Items.Where(i => SalesInvoiceContractMapper.SelectionGroups(i.Kind, i.Groups).HasFlag(ProductSourceGroups.Price)).Select(i => (i.ProductId, request.Currency))
            .Concat(priorUsed.Where(s => s.Groups.HasFlag(ProductSourceGroups.Price)).Select(s => (s.ProductId, priorContexts.TryGetValue(s.ContextId, out var prior) ? prior.Currency : throw new ArgumentException("Unknown selection context."))));
        var sources = await Load(tenant, actor, request.Items.Select(i => i.ProductId).Concat(priorUsed.Select(s => s.ProductId)), prices, ct, request.InvoiceId);
        var context = Context(Guid.NewGuid(), tenant, actor, request.InvoiceId, request.InvoiceVersion, request.Currency, sources);
        var canonicalPrior = request.Items.Any(i => i.Kind == "Refresh") ? Canonicalize(tenant, actor, request.InvoiceId, request.InvoiceVersion, expansion, previous, sources, request.Items.Select(i => i.LineId).ToHashSet()) : priorDraft;
        var results = new List<ResolvedProductSelectionDto>();
        foreach (var item in request.Items)
        {
            var groups = SalesInvoiceContractMapper.SelectionGroups(item.Kind, item.Groups);
            var step = new ProductSourceSelection(Guid.NewGuid(), context.Id, item.Kind, item.ProductId, item.ProductVersion, groups, Convert.ToBase64String(new byte[32]), item.ExplicitTaxCode, item.CreationIdentity);
            _ = Mask(step);
            if (!sources.Products.TryGetValue(item.ProductId, out var product)) throw new KeyNotFoundException();
            CheckProduct(product, step, actor, request.InvoiceId, item.LineId);
            var line = canonicalPrior.Lines.Single(l => l.Id == item.LineId);
            if (item.Kind == "Refresh" && line.SourceProductId != item.ProductId) throw new ArgumentException("Refresh requires the linked product.");
            var snapshot = Snapshot(product, request.Currency, item.ExplicitTaxCode, sources);
            step = step with { ResultDigest = Digest(item.LineId, step, context, snapshot) };
            var proposal = ProductSourceMapping.Propose(line, snapshot, item.Kind, groups);
            results.Add(new(SalesInvoiceContractMapper.ToDataDto(new() { Lines = [proposal] }).Lines[0], SalesInvoiceContractMapper.Selection(step), item.Kind != "LinkCreated" && groups.HasFlag(ProductSourceGroups.Vat) && snapshot.Vat.Value.TaxCode is null));
        }
        await Authorize(tenant, actor, true, write, ct);
        await tx.CommitAsync(ct);
        return new(SalesInvoiceContractMapper.Context(context), results);
    }
    private static ProductException Conflict() => new("ProductSourceConflict", conflict: true);

    public async Task<CompareProductSourcesResponse> CompareAsync(Guid tenant, string actor, CompareProductSourcesRequest request, CancellationToken ct)
    {
        var currency = (request.Currency ?? "").Trim().ToUpperInvariant();
        if (request.ProductIds is null || request.ProductIds.Count is < 1 or > 200 || request.ProductIds.Any(id => id == Guid.Empty)
            || request.ProductIds.Distinct().Count() != request.ProductIds.Count || currency.Length != 3 || currency.Any(c => c is < 'A' or > 'Z')
            || request.InvoiceId == Guid.Empty || request.InvoiceId is null && request.InvoiceVersion is not null) throw new ArgumentException("Invalid comparison batch.");
        if (request.InvoiceId is not null) ProductSourceSnapshot.ValidateVersion(request.InvoiceVersion);
        async Task AuthorizeComparison()
        {
            foreach (var permission in new[] { TenantPermissions.SalesInvoicesRead, TenantPermissions.ProductsRead }.Concat(request.InvoiceId is null ? new[] { TenantPermissions.SalesInvoicesEditDraft } : []))
                if (!await permissions.HasPermissionAsync(actor, tenant, permission, ct)) throw new TenantPermissionDeniedException(permission);
        }
        await using var tx = await TenantAuthorizationTransactions.BeginBusinessAsync(db, tenant, request.InvoiceId is { } document ? [document] : [], cancellationToken: ct);
        await AuthorizeComparison();
        if (request.InvoiceId is { } invoice)
        {
            var version = await db.SalesInvoices.AsNoTracking().Where(i => i.TenantId == tenant && i.Id == invoice).Select(i => i.RowVersion).SingleOrDefaultAsync(ct) ?? throw new KeyNotFoundException();
            if (Convert.ToBase64String(version) != request.InvoiceVersion) throw Conflict();
        }
        var sources = await Load(tenant, actor, request.ProductIds, request.ProductIds.Select(id => (id, currency)), ct, request.InvoiceId);
        var items = request.ProductIds.Select(id =>
        {
            if (!sources.Products.TryGetValue(id, out var product)) return new ComparedProductSourceDto(id, "Unavailable", null, null, false);
            var snapshot = Snapshot(product, currency, null, sources);
            return new ComparedProductSourceDto(id, product.IsActive ? "Active" : "Inactive", Convert.ToBase64String(product.RowVersion), SalesInvoiceContractMapper.Source(snapshot), snapshot.Vat.Value.TaxCode is null);
        }).ToArray();
        await AuthorizeComparison();
        await tx.CommitAsync(ct);
        return new(SalesInvoiceContractMapper.Context(Context(Guid.NewGuid(), tenant, actor, request.InvoiceId, request.InvoiceVersion, currency, sources)), TimeProvider.System.GetUtcNow(), items);
    }
}
