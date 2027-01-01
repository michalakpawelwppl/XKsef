using xKsef.Application.Contractors;
using xKsef.Application.Tenants;
using xKsef.Domain.SalesInvoices;
using xKsef.Domain.SalesInvoices.Calculation;
using xKsef.Application.SalesInvoices.Snapshots;
using xKsef.Application.InvoiceNumbering;

namespace xKsef.Application.SalesInvoices;

public sealed class SalesInvoiceService(ISalesInvoiceRepository repository, ITenantService tenants, IContractorService contractors, SalesInvoiceCalculator calculator, TimeProvider clock, SalesInvoiceIssuanceValidator issuanceValidator, ITenantPermissionService permissions, IInvoiceNumberSeriesRepository numberSeries, ISalesInvoiceApprovalSnapshotWriter snapshots, xKsef.Application.ReferenceData.IVatSettingsService references, ISalesInvoiceProductSources? productSources = null, ISellerProfileSourceReader? sellerProfiles = null) : ISalesInvoiceService
{
    public async Task<InvoiceCalculationResult> PreviewAsync(Guid tenantId, string userId, SalesInvoiceDraft draft, CancellationToken cancellationToken)
    {
        await AuthorizeAsync(tenantId, userId, TenantPermissions.SalesInvoicesEditDraft, cancellationToken);
        cancellationToken.ThrowIfCancellationRequested();
        var result = calculator.Calculate(draft);
        await AuthorizeAsync(tenantId, userId, TenantPermissions.SalesInvoicesEditDraft, cancellationToken);
        return result;
    }

    public async Task<xKsef.Contracts.SalesInvoices.SalesInvoiceFormOptionsDto> FormOptionsAsync(Guid tenantId, string userId, CancellationToken ct)
    {
        await AuthorizeAsync(tenantId, userId, TenantPermissions.SalesInvoicesRead, ct);
        var rights = await permissions.GetPermissionsAsync(userId, tenantId, ct);
        var settings = await references.ReadAsync(tenantId, userId, ct);
        var seller = await tenants.GetTaxEntityAsync(tenantId, ct) ?? throw new KeyNotFoundException();
        var source = sellerProfiles is null ? new xKsef.Contracts.Tenants.SellerProfileSourceDto("Missing", null, null, seller.Nip) : await sellerProfiles.ReadSourceAsync(tenantId, userId, ct);
        static InvoiceAddress? Address(xKsef.Contracts.Tenants.SellerProfileAddressDto? a) => a is null ? null : new(a.CountryCode, a.Line1!, a.Line2, a.Gln);
        var sellerData = new SalesInvoicePartyData { Name = source.Data?.Name, Identifier = source.Nip, Address = Address(source.Data?.Address), CorrespondenceAddress = Address(source.Data?.CorrespondenceAddress), Contacts = source.Data?.Contacts.Select(x => new InvoiceContact(x.Email, x.Phone)).ToArray() ?? [], Eori = source.Data?.Eori };
        var available = (await numberSeries.ListAsync(tenantId, ct)).Where(x => x.IsActive).Select(x => new xKsef.Contracts.SalesInvoices.SalesInvoiceFormSeriesDto(x.Id, x.Configuration.Name, x.Defaults.Any(d => d.InvoiceKind == SalesInvoiceKind.Vat))).ToArray();
        await AuthorizeAsync(tenantId, userId, TenantPermissions.SalesInvoicesRead, ct);
        return new(SalesInvoiceContractMapper.ToDataDto(new() { Seller = sellerData }).Seller!, available,
            settings.Catalog.Currencies.Where(c => c.IsActive && c.MinorUnits == 2 && c.Fa3Allowed && c.SalesV4Supported).OrderBy(c => c.Code == "PLN" ? 0 : 1).ThenBy(c => c.Code, StringComparer.Ordinal).Select(c => c.Code).ToArray(), settings.EffectiveCodes,
            [new("create", rights.GetValueOrDefault(TenantPermissions.SalesInvoicesEditDraft), [])], settings.DefaultCode, settings.DefaultOrigin, settings.Catalog, settings.DefaultExemption, source);
    }
    public async Task<PriceConversionResult> ConvertPriceAsync(Guid tenantId, string userId, SalesInvoiceDraft draft, Guid lineId, PriceBasis target, CancellationToken cancellationToken = default)
    {
        await AuthorizeAsync(tenantId, userId, TenantPermissions.SalesInvoicesEditDraft, cancellationToken);
        var result = SalesInvoicePriceConversion.Convert(draft, lineId, target, cancellationToken);
        await AuthorizeAsync(tenantId, userId, TenantPermissions.SalesInvoicesEditDraft, cancellationToken);
        return result;
    }

    public async Task<SalesInvoiceListPage> ListAsync(Guid tenantId, string userId, SalesInvoiceListQuery query, CancellationToken cancellationToken = default)
    {
        await AuthorizeAsync(tenantId, userId, TenantPermissions.SalesInvoicesRead, cancellationToken);
        if (query.Page is < 1 or > 1000000 || query.PageSize is < 1 or > 100 || query.Sort is not ("updatedAt" or "plannedIssueDate" or "revision")
            || query.Status is { } status && !Enum.IsDefined(status) || query.Currency is { Length: not 3 }) throw Invalid("query", "Niepoprawne filtrowanie lub stronicowanie.");
        var page = await repository.ListAsync(tenantId, query, cancellationToken);
        await AuthorizeAsync(tenantId, userId, TenantPermissions.SalesInvoicesRead, cancellationToken); return page;
    }

    public async Task DeleteAsync(Guid tenantId, Guid id, string userId, byte[] expectedVersion, CancellationToken cancellationToken = default)
    {
        await AuthorizeAsync(tenantId, userId, TenantPermissions.SalesInvoicesDeleteDraft, cancellationToken);
        if (expectedVersion is not { Length: 8 }) throw Invalid("version", "Wymagana wersja dokumentu.");
        await repository.DeleteAsync(tenantId, id, expectedVersion, cancellationToken, ct => AuthorizeAsync(tenantId, userId, TenantPermissions.SalesInvoicesDeleteDraft, ct));
    }

    public async Task<SalesInvoice> CreateAsync(Guid tenantId, string userId, SalesInvoiceDraft draft, CancellationToken cancellationToken = default, Guid? invoiceId = null)
    {
        await AuthorizeAsync(tenantId, userId, TenantPermissions.SalesInvoicesEditDraft, cancellationToken);
        var id = invoiceId ?? Guid.NewGuid();
        return await repository.WriteDraftAsync(tenantId, id, null, async (_, ct) =>
        {
            var prepared = await PrepareAsync(tenantId, draft, null, ct);
            prepared = productSources is null ? await references.ResolveAsync(tenantId, userId, prepared, null, ct) : await productSources.PrepareAsync(tenantId, userId, id, null, prepared, null, ct);
            if (productSources is null) await references.VerifyWriteAsync(tenantId, userId, prepared, null, ct);
            var required = await tenants.GetDefaultIsKsefRequiredAsync(tenantId, ct);
            return SalesInvoice.Create(tenantId, prepared, userId, clock.GetUtcNow(), calculator, required, id);
        }, cancellationToken, ct => AuthorizeAsync(tenantId, userId, TenantPermissions.SalesInvoicesEditDraft, ct));
    }

    public async Task<SalesInvoice?> GetAsync(Guid tenantId, Guid id, string userId, CancellationToken cancellationToken = default)
    {
        await AuthorizeAsync(tenantId, userId, TenantPermissions.SalesInvoicesRead, cancellationToken);
        var invoice = await repository.GetAsync(tenantId, id, false, cancellationToken);
        await AuthorizeAsync(tenantId, userId, TenantPermissions.SalesInvoicesRead, cancellationToken); return invoice;
    }

    public async Task<SalesInvoiceIssuanceValidationResult> ValidateIssuanceAsync(Guid tenantId, Guid id, string userId, CancellationToken cancellationToken = default)
    {
        await AuthorizeAsync(tenantId, userId, TenantPermissions.SalesInvoicesRead, cancellationToken);
        var invoice = await repository.GetAsync(tenantId, id, false, cancellationToken) ?? throw new KeyNotFoundException();
        return await ValidateForIssuanceAsync(invoice, cancellationToken);
    }

    public async Task<SalesInvoice> ApproveAsync(Guid tenantId, Guid id, string userId, byte[] expectedVersion, int expectedRevision, CancellationToken cancellationToken = default)
    {
        if (!await permissions.HasPermissionAsync(userId, tenantId, TenantPermissions.SalesInvoicesApprove, cancellationToken))
            throw new TenantPermissionDeniedException(TenantPermissions.SalesInvoicesApprove);
        var invoice = await LoadAsync(tenantId, id, expectedVersion, cancellationToken);
        if (invoice.Revision != expectedRevision) throw new SalesInvoiceConflictException();
        var validation = await ValidateForIssuanceAsync(invoice, cancellationToken);
        if (!validation.IsReadyForIssuance) throw new SalesInvoiceValidationException(validation.Errors);
        // No await or reload between validation, snapshot capture and transition.
        var approvalId = Guid.NewGuid(); var approvedAt = clock.GetUtcNow();
        var snapshot = snapshots.Write(invoice, approvalId, userId, approvedAt, validation.Calculations);
        invoice.Approve(expectedRevision, userId, approvedAt, snapshot, approvalId);
        await repository.SaveAsync(invoice, expectedVersion, cancellationToken, ct => AuthorizeAsync(tenantId, userId, TenantPermissions.SalesInvoicesApprove, ct));
        return invoice;
    }

    public async Task<SalesInvoice> UnapproveAsync(Guid tenantId, Guid id, string userId, byte[] expectedVersion, int expectedRevision, CancellationToken cancellationToken = default)
    {
        if (!await permissions.HasPermissionAsync(userId, tenantId, TenantPermissions.SalesInvoicesUnapprove, cancellationToken))
            throw new TenantPermissionDeniedException(TenantPermissions.SalesInvoicesUnapprove);
        return await repository.UnapproveAsync(tenantId, id, expectedVersion, expectedRevision, userId, clock.GetUtcNow(), cancellationToken, ct => AuthorizeAsync(tenantId, userId, TenantPermissions.SalesInvoicesUnapprove, ct));
    }

    public async Task<SalesInvoice> UpdateAsync(Guid tenantId, Guid id, string userId, byte[] expectedVersion, SalesInvoiceDraft draft, CancellationToken cancellationToken = default)
    {
        await AuthorizeAsync(tenantId, userId, TenantPermissions.SalesInvoicesEditDraft, cancellationToken);
        if (expectedVersion is not { Length: 8 }) throw Invalid("version", "Wymagana wersja dokumentu.");
        return await repository.WriteDraftAsync(tenantId, id, expectedVersion, async (existing, ct) =>
        {
            var invoice = existing ?? throw new KeyNotFoundException();
            if (!invoice.RowVersion.SequenceEqual(expectedVersion) || !invoice.CanEditDraft) throw new SalesInvoiceConflictException();
            var previous = invoice.ToDraft();
            var prepared = await PrepareAsync(tenantId, draft, invoice, ct);
            prepared = productSources is null ? await references.ResolveAsync(tenantId, userId, prepared, previous, ct) : await productSources.PrepareAsync(tenantId, userId, id, expectedVersion, prepared, previous, ct);
            if (productSources is null) await references.VerifyWriteAsync(tenantId, userId, prepared, previous, ct);
            invoice.UpdateDraft(prepared, userId, clock.GetUtcNow(), calculator);
            return invoice;
        }, cancellationToken, ct => AuthorizeAsync(tenantId, userId, TenantPermissions.SalesInvoicesEditDraft, ct));
    }

    public async Task<SalesInvoice> RecalculateAsync(Guid tenantId, Guid id, string userId, byte[] expectedVersion, CancellationToken cancellationToken = default)
    {
        await AuthorizeAsync(tenantId, userId, TenantPermissions.SalesInvoicesEditDraft, cancellationToken);
        var invoice = await LoadAsync(tenantId, id, expectedVersion, cancellationToken);
        invoice.UpdateDraft(invoice.ToDraft(), userId, clock.GetUtcNow(), calculator);
        await repository.SaveAsync(invoice, expectedVersion, cancellationToken, ct => AuthorizeAsync(tenantId, userId, TenantPermissions.SalesInvoicesEditDraft, ct));
        return invoice;
    }

    public async Task<SalesInvoiceListPage> ListDraftsAsync(Guid tenantId, string userId, int page, int pageSize, CancellationToken cancellationToken = default)
    {
        await AuthorizeAsync(tenantId, userId, TenantPermissions.SalesInvoicesRead, cancellationToken);
        if (page < 1 || page > 1000000 || pageSize is < 1 or > 100) throw Invalid("pagination", "Strona musi być dodatnia, rozmiar 1–100.");
        return await repository.ListDraftsAsync(tenantId, page, pageSize, cancellationToken);
    }

    private async Task AuthorizeAsync(Guid tenant, string user, string permission, CancellationToken cancellationToken)
    {
        if (!await permissions.HasPermissionAsync(user, tenant, permission, cancellationToken)) throw new TenantPermissionDeniedException(permission);
    }

    private async Task<SalesInvoice> LoadAsync(Guid tenantId, Guid id, byte[] version, CancellationToken cancellationToken)
    {
        var invoice = await repository.GetAsync(tenantId, id, true, cancellationToken) ?? throw new KeyNotFoundException();
        if (version is null || version.Length != 8) throw Invalid("version", "Podaj wersję dokumentu (8 bajtów, Base64).");
        if (!invoice.RowVersion.SequenceEqual(version) || invoice.DocumentStatus != DocumentStatus.Draft) throw new SalesInvoiceConflictException();
        return invoice;
    }

    private Task<SalesInvoiceIssuanceValidationResult> ValidateForIssuanceAsync(SalesInvoice invoice, CancellationToken cancellationToken)
        => SalesInvoiceIssuanceRules.ValidateAsync(invoice, issuanceValidator, numberSeries, cancellationToken);

    private async Task<SalesInvoiceDraft> PrepareAsync(Guid tenantId, SalesInvoiceDraft draft, SalesInvoice? existing, CancellationToken cancellationToken)
    {
        if (tenantId == Guid.Empty) throw Invalid("tenantId", "Nieprawidłowy tenant.");
        if (draft is null || draft.Lines is null || draft.ExchangeRates is null || draft.Participants is null || draft.Fa3 is null) throw Invalid("draft", "Nieprawidłowa struktura projektu.");
        var taxEntity = await tenants.GetTaxEntityAsync(tenantId, cancellationToken) ?? throw new KeyNotFoundException();
        var selectedSeriesId = draft.NumberSeriesId ?? existing?.NumberSeriesId;
        if (selectedSeriesId is null && existing is null) selectedSeriesId = (await numberSeries.GetDefaultAsync(tenantId, draft.Kind, cancellationToken))?.SeriesId;
        if (selectedSeriesId is { } selectedId)
        {
            if (!await numberSeries.IsActiveAsync(tenantId, selectedId, cancellationToken)) throw Invalid("numberSeriesId", "Wybierz aktywną serię numeracyjną tego tenanta.");
        }
        var suppliedLines = draft.Lines.Where(x => x is not null && x.Id != Guid.Empty).Select(x => x.Id).ToArray();
        var suppliedParticipants = draft.Participants.Where(x => x is not null && x.Id != Guid.Empty).Select(x => x.Id).ToArray();
        if (await repository.HasForeignIdsAsync(tenantId, existing?.Id, suppliedLines, suppliedParticipants, cancellationToken)) throw Invalid("identifiers", "Identifier does not belong to this document.");
        var lines = new List<SalesInvoiceLineInput>();
        foreach (var line in draft.Lines)
        {
            if (line is null) throw Invalid("lines", "Pozycja nie może być null.");
            lines.Add(line with { Id = line.Id == Guid.Empty ? Guid.NewGuid() : line.Id });
        }
        var oldSeller = existing?.ToDraft().Seller;
        var seller = draft.Seller ?? oldSeller ?? new SalesInvoicePartyData { Name = taxEntity.Name, Identifier = taxEntity.Nip };
        var expectedNip = oldSeller?.Identifier ?? taxEntity.Nip;
        if (seller.SourceContractorId is not null || seller.IdentifierKind != TaxIdentifierKind.Nip || seller.Identifier is not null && NormalizeNip(seller.Identifier) != expectedNip)
            throw Invalid("seller.identifier", "Sprzedawca musi należeć do podmiotu podatkowego tenanta.");
        seller = seller with { IdentifierKind = TaxIdentifierKind.Nip, Identifier = expectedNip };
        async Task<SalesInvoicePartyData?> PrepareParty(SalesInvoicePartyData? party, SalesInvoicePartyData? old, string path)
        {
            if (party?.SourceContractorId is { } contractorId)
            {
                var contractor = await contractors.GetByIdAsync(tenantId, contractorId, cancellationToken) ?? throw Invalid(path + ".sourceContractorId", "Kontrahent nie istnieje w tenantcie.");
                // A supplied snapshot can contain intentional local edits. Resolve only an ID-only selection.
                if (old?.SourceContractorId != contractorId && party.Name is null && party.Identifier is null && party.Address is null)
                {
                    var data = contractor.ContractorData;
                    var address = contractor.Addresses.FirstOrDefault()?.AddressData;
                    var eu = data.EuVatNumber;
                    party = party with
                    {
                        Name = data.FullName,
                        IdentifierKind = data.Nip is not null ? TaxIdentifierKind.Nip : eu is not null ? TaxIdentifierKind.EuVat : data.OtherTaxNumber is not null ? TaxIdentifierKind.Other : TaxIdentifierKind.None,
                        Identifier = data.Nip is not null ? NormalizeNip(data.Nip) : eu is not null && eu.Length >= 3 ? eu[2..] : data.OtherTaxNumber,
                        IdentifierCountryCode = eu is not null && eu.Length >= 3 ? eu[..2] : null,
                        Address = address is null ? null : new InvoiceAddress(address.CountryCode, string.Join(" ", new[] { address.Street, address.BuildingNumber, address.ApartmentNumber is null ? null : "/" + address.ApartmentNumber }.Where(x => !string.IsNullOrWhiteSpace(x))), address.PostalCode + " " + address.City)
                    };
                }
            }
            return ValidateIdentifier(party, path);
        }
        var oldDraft = existing?.ToDraft();
        var buyer = await PrepareParty(draft.Buyer, oldDraft?.Buyer, "buyer");
        var participants = new List<InvoiceParticipantData>();
        foreach (var participant in draft.Participants)
        {
            if (participant is null) throw Invalid("participants", "Uczestnik nie może być null.");
            var old = oldDraft?.Participants.SingleOrDefault(x => x.Id == participant.Id);
            participants.Add(participant with { Id = participant.Id == Guid.Empty ? Guid.NewGuid() : participant.Id,
                Party = await PrepareParty(participant.Party, old?.Party, "participants.party") ?? throw Invalid("participants.party", "Brak danych uczestnika.") });
        }
        var fa3 = draft.Fa3;
        if (fa3.AuthorizedParty is { } authorized)
            fa3 = fa3 with { AuthorizedParty = authorized with { Party = await PrepareParty(authorized.Party, oldDraft?.Fa3.AuthorizedParty?.Party, "fa3.authorizedParty.party") ?? throw Invalid("fa3.authorizedParty.party", "Brak danych podmiotu.") } };
        var rates = draft.ExchangeRates.Select(x => x is null ? throw Invalid("exchangeRates", "Kurs nie może być null.") : x with { Id = x.Id == Guid.Empty ? Guid.NewGuid() : x.Id }).ToArray();
        return draft with { NumberSeriesId = selectedSeriesId, Seller = seller, Buyer = buyer, Lines = lines, ExchangeRates = rates, Participants = participants, Fa3 = fa3 };
    }

    internal static SalesInvoicePartyData? ValidateIdentifier(SalesInvoicePartyData? party, string path)
    {
        if (party is null || string.IsNullOrWhiteSpace(party.Identifier)) return party;
        try
        {
            if (party.IdentifierKind == TaxIdentifierKind.Nip)
            {
                ContractorIdentifierValidator.NormalizeAndValidateNip(party.Identifier);
                return party with { Identifier = NormalizeNip(party.Identifier) };
            }
            if (party.IdentifierKind == TaxIdentifierKind.InternalId && !System.Text.RegularExpressions.Regex.IsMatch(party.Identifier, @"^[1-9]((\d[1-9])|([1-9]\d))\d{7}-\d{5}$")) throw new ArgumentException();
            if (party.IdentifierKind == TaxIdentifierKind.EuVat && (party.Identifier.Length > 12 || party.IdentifierCountryCode is null || !System.Text.RegularExpressions.Regex.IsMatch(party.IdentifierCountryCode, "^(AT|BE|BG|CY|CZ|DE|DK|EE|EL|ES|FI|FR|HR|HU|IE|IT|LT|LU|LV|MT|NL|PL|PT|RO|SE|SI|SK|XI)$") || !System.Text.RegularExpressions.Regex.IsMatch(party.Identifier, "^[A-Z0-9+*]{1,12}$")))
                throw new ArgumentException();
            if (party.IdentifierKind == TaxIdentifierKind.None) throw new ArgumentException();
        }
        catch (ArgumentException) { throw Invalid(path + ".identifier", "Nieprawidłowy identyfikator podatkowy."); }
        return party;
    }
    private static string NormalizeNip(string value) => value.Replace(" ", "", StringComparison.Ordinal).Replace("-", "", StringComparison.Ordinal);
    private static SalesInvoiceValidationException Invalid(string path, string message) => new([new(path, "Invalid", message)]);
}
