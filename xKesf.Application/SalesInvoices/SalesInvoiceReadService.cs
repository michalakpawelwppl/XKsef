using xKsef.Application.SalesInvoices.History;
using xKsef.Application.SalesInvoices.Operations;
using xKsef.Application.Tenants;
using xKsef.Contracts.SalesInvoices;
using xKsef.Domain.SalesInvoices;

namespace xKsef.Application.SalesInvoices;

public sealed class SalesInvoiceReadService(ISalesInvoiceService invoices, ISalesInvoiceReadRepository repository, ISalesInvoiceHistoryReader history, ITenantPermissionService permissions, SalesInvoiceIssuanceValidator validator, xKsef.Application.InvoiceNumbering.IInvoiceNumberSeriesRepository series)
{
    private async Task Authorize(Guid tenant, string actor, CancellationToken ct)
    {
        if (!await permissions.HasPermissionAsync(actor, tenant, TenantPermissions.SalesInvoicesRead, ct)) throw new TenantPermissionDeniedException(TenantPermissions.SalesInvoicesRead);
    }
    public async Task<SalesInvoiceListDto> ListAsync(Guid tenant, string actor, SalesInvoiceListQuery query, CancellationToken ct = default)
    {
        var page = await invoices.ListAsync(tenant, actor, query, ct);
        var rights = await permissions.GetPermissionsAsync(actor, tenant, ct);
        if (!rights.GetValueOrDefault(TenantPermissions.SalesInvoicesRead)) throw new TenantPermissionDeniedException(TenantPermissions.SalesInvoicesRead);
        var create = rights.GetValueOrDefault(TenantPermissions.SalesInvoicesEditDraft);
        return SalesInvoiceContractMapper.ToDto(page) with { AllowedActions = [new("create", create, create ? [] : ["PermissionDenied"])] };
    }
    public async Task<SalesInvoiceDto?> GetAsync(Guid tenant, Guid invoice, string actor, CancellationToken ct = default)
    {
        var current = await invoices.GetAsync(tenant, invoice, actor, ct);
        return current is null ? null : await ToDtoAsync(current, actor, ct);
    }
    public async Task<SalesInvoiceDto> ToDtoAsync(SalesInvoice invoice, string actor, CancellationToken ct = default)
    {
        var actions = new List<SalesInvoiceActionDto>();
        var rights = await permissions.GetPermissionsAsync(actor, invoice.TenantId, ct);
        if (!rights.GetValueOrDefault(TenantPermissions.SalesInvoicesRead)) throw new TenantPermissionDeniedException(TenantPermissions.SalesInvoicesRead);
        var held = await repository.HoldsNumberAsync(invoice.TenantId, invoice.Id, ct);
        var ready = invoice.CanEditDraft && (await SalesInvoiceIssuanceRules.ValidateAsync(invoice, validator, series, ct)).IsReadyForIssuance;
        Task Add(string action, string permission, bool state, string reason)
        {
            var reasons = new List<string>();
            if (!rights.GetValueOrDefault(permission)) reasons.Add("PermissionDenied");
            if (!state) reasons.Add(reason);
            actions.Add(new(action, reasons.Count == 0, reasons)); return Task.CompletedTask;
        }
        await Add("read", TenantPermissions.SalesInvoicesRead, true, "");
        await Add("updateDraft", TenantPermissions.SalesInvoicesEditDraft, invoice.CanEditDraft, "DocumentStateConflict");
        await Add("recalculate", TenantPermissions.SalesInvoicesEditDraft, invoice.CanEditDraft, "DocumentStateConflict");
        await Add("validateIssuance", TenantPermissions.SalesInvoicesRead, true, "");
        await Add("deleteDraft", TenantPermissions.SalesInvoicesDeleteDraft, invoice.CanEditDraft && invoice.ActiveOperationId is null && !held, held ? "NumberReservationActive" : "DocumentStateConflict");
        await Add("approve", TenantPermissions.SalesInvoicesApprove, invoice.CanEditDraft && ready, invoice.CanEditDraft ? "ValidationFailed" : "DocumentStateConflict");
        var combinedReasons = new List<string>();
        if (!rights.GetValueOrDefault(TenantPermissions.SalesInvoicesEditDraft) || !rights.GetValueOrDefault(TenantPermissions.SalesInvoicesApprove)) combinedReasons.Add("PermissionDenied");
        if (!invoice.CanEditDraft) combinedReasons.Add("DocumentStateConflict");
        actions.Add(new("saveAndApprove", combinedReasons.Count == 0, combinedReasons));
        await Add("unapprove", TenantPermissions.SalesInvoicesUnapprove, invoice.CanUnapprove && !held, held ? "NumberReservationActive" : "DocumentStateConflict");
        // Future processes are explicitly unavailable; permission alone never simulates issuing/cancelling.
        await Add("issue", TenantPermissions.SalesInvoicesIssue, false, "ProcessNotImplemented");
        await Add("cancel", TenantPermissions.SalesInvoicesCancel, false, "ProcessNotImplemented");
        await Add("editOutsideKsef", TenantPermissions.SalesInvoicesEditOutsideKsef, false, "ProcessNotImplemented");
        await Add("marginSettlement", TenantPermissions.SalesInvoicesMarginSettlement, false, "ProcessNotImplemented");
        await Authorize(invoice.TenantId, actor, ct);
        return SalesInvoiceContractMapper.ToDto(invoice) with { AllowedActions = actions };
    }
    public async Task<SalesInvoiceOperationResponseDto> ToDtoAsync(Guid tenant, string actor, Guid operation, SalesInvoiceOperationResult result, CancellationToken ct = default)
    {
        await Authorize(tenant, actor, ct);
        var original = result.Original;
        return new(operation, result.Replayed, result.InProgress, original is null ? null : new(original.OperationId, original.Status.ToString(), original.Code, original.InvoiceId, original.Revision,
            original.Version, original.DocumentStatus?.ToString(), original.KsefStatus?.ToString(), original.IssueMode?.ToString(), original.InvoiceNumber, original.KsefNumber, original.ReservationId),
            result.Current is null ? null : await ToDtoAsync(result.Current, actor, ct));
    }
    public async Task<SalesInvoiceOperationStatusDto> OperationAsync(Guid tenant, Guid invoice, Guid operation, string actor, CancellationToken ct = default)
    {
        await Authorize(tenant, actor, ct);
        var result = await repository.ReadOperationAsync(tenant, invoice, operation, ct) ?? throw new KeyNotFoundException();
        var response = await ToDtoAsync(tenant, actor, operation, result, ct);
        return new(operation, result.InProgress, response.Original!, await repository.ReadStatusAsync(tenant, invoice, ct));
    }
    public async Task<SalesInvoiceStatusDto> StatusAsync(Guid tenant, Guid invoice, string actor, CancellationToken ct = default)
    {
        await Authorize(tenant, actor, ct);
        return await repository.ReadStatusAsync(tenant, invoice, ct) ?? throw new KeyNotFoundException();
    }
    public async Task<IReadOnlyList<SalesInvoiceHistoryEntryDto>> HistoryAsync(Guid tenant, Guid invoice, string actor, int skip, int take, CancellationToken ct = default)
    {
        await Authorize(tenant, actor, ct);
        if (skip < 0 || take is < 1 or > 100) throw new SalesInvoiceValidationException([new("pagination", "InvalidPagination", "Niepoprawne stronicowanie.")]);
        if (!await repository.IdentityExistsAsync(tenant, invoice, ct)) throw new KeyNotFoundException();
        return (await history.ListAsync(tenant, invoice, skip, take, ct)).Select(x => new SalesInvoiceHistoryEntryDto(x.Id, x.Kind.ToString(), x.Revision, x.At, x.ActorUserId,
            x.ActorDisplayName, x.ActorIsSystem, x.ActorNameIsIdentifier, x.InitiatorUserId, x.InitiatorDisplayName, x.OperationId, x.BeforeSnapshotId, x.AfterSnapshotId)).ToArray();
    }
    public async Task<SalesInvoiceHistorySnapshotDto> SnapshotAsync(Guid tenant, Guid invoice, Guid snapshot, string actor, CancellationToken ct = default)
    {
        await Authorize(tenant, actor, ct);
        var image = await history.ReadSnapshotAsync(tenant, invoice, snapshot, ct) ?? throw new KeyNotFoundException();
        return new(image.Version, image.InvoiceId, image.Revision, SalesInvoiceContractMapper.ToDataDto(image.Data), image.DocumentStatus.ToString(), image.KsefStatus?.ToString(), image.IssueMode?.ToString(),
            image.InvoiceNumber, image.KsefNumber, image.CalculationVersion, image.CalculationComplete, Money(image.Net), Money(image.Vat), Money(image.Gross), Money(image.VatPln), image.IsKsefRequired,
            image.OriginalIssueMode?.ToString(), image.ReservationId, image.ApprovalId, new(image.GlobalDiscount),
            image.Lines.Select(x => new SalesInvoiceHistoryLineDto(x.Id, x.Ordinal, Money(x.Net), Money(x.Vat), Money(x.Gross), Money(x.VatPln), new(x.DiscountAllocation), new(x.RoundingAdjustment), x.VatOrigin?.ToString(), Money(x.BaseAdjustment))).ToArray(),
            image.Taxes.Select(x => new SalesInvoiceHistoryTaxDto(x.TaxCode, new(x.Net), new(x.Vat), new(x.Gross), new(x.VatPln), x.Details is { } d ? new(d.Version, (int)d.Method, (int)d.Basis, new(d.TaxBase), new(d.Rate)) : null)).ToArray(),
            image.Settlement is { } settlement ? new(Money(settlement.ChargesTotal), Money(settlement.DeductionsTotal), Money(settlement.AmountDue), Money(settlement.Overpayment)) : null,
            SalesInvoiceContractMapper.ToQualificationStates(image.Data), image.AcceptedWarnings,
            (image.ActionReasons ?? []).Select(x => new SalesInvoiceActionReasonDto(x.Code, x.Parameters, x.DetectedAt, x.ResolvedAt, x.ResumePolicy.ToString())).ToArray(),
            image.ActiveOperationId, image.LastCompletedOperationId, image.PendingReservationId, image.PendingNumber, image.SubmissionMode?.ToString(), image.HasUncertainOutcome);
    }
    public async Task<SalesInvoiceSnapshotDifferenceDto> CompareAsync(Guid tenant, Guid invoice, Guid before, Guid after, string actor, CancellationToken ct = default)
    {
        await Authorize(tenant, actor, ct);
        var left = await history.ReadSnapshotJsonAsync(tenant, invoice, before, ct) ?? throw new KeyNotFoundException();
        var right = await history.ReadSnapshotJsonAsync(tenant, invoice, after, ct) ?? throw new KeyNotFoundException();
        var difference = SalesInvoiceSnapshotComparison.Compare(left, right); await Authorize(tenant, actor, ct);
        return new(before, after, difference.ChangedFields, difference.Lines.Select(x => new SalesInvoiceLineDifferenceDto(x.Id, x.Kind, x.BeforeOrdinal, x.AfterOrdinal, x.DataChanged)).ToArray());
    }
    private static ExactDecimal? Money(decimal? value) => value is { } amount ? new(amount) : null;
}
