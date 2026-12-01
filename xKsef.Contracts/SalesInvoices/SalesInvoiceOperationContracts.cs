using System.Text.Json.Serialization;

namespace xKsef.Contracts.SalesInvoices;

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record CreateSalesInvoiceRequest(Guid InvoiceId, Guid OperationId, SalesInvoiceDraftDto Data);
[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record SaveAndApproveSalesInvoiceRequest(Guid OperationId, SalesInvoiceDraftDto Data, string? Version = null, int Revision = 0);
public sealed record SalesInvoiceActionDto(string Action, bool Allowed, IReadOnlyList<string> Reasons);
public sealed record SalesInvoiceOperationOutcomeDto(Guid OperationId, string Status, string Code, Guid? InvoiceId, int? Revision, string? Version,
    string? DocumentStatus, string? KsefStatus, string? IssueMode, string? InvoiceNumber, string? KsefNumber, Guid? ReservationId);
public sealed record SalesInvoiceOperationResponseDto(Guid OperationId, bool Replayed, bool InProgress, SalesInvoiceOperationOutcomeDto? Original, SalesInvoiceDto? Current);
public sealed record SalesInvoiceStatusDto(Guid Id, string DocumentStatus, string? KsefStatus, string? IssueMode, string? InvoiceNumber, string? KsefNumber, string Version,
    Guid? ActiveOperationId, IReadOnlyList<SalesInvoiceActionReasonDto> BlockingReasons);
public sealed record SalesInvoiceActionReasonDto(string Code, string Parameters, DateTimeOffset DetectedAt, DateTimeOffset? ResolvedAt, string ResumePolicy);
public sealed record SalesInvoiceHistoryEntryDto(Guid Id, string Kind, int Revision, DateTimeOffset At, string? ActorUserId, string ActorDisplayName, bool ActorIsSystem, bool ActorNameIsIdentifier,
    string? InitiatorUserId, string? InitiatorDisplayName, Guid? OperationId, Guid? BeforeSnapshotId, Guid? AfterSnapshotId);
public sealed record SalesInvoiceHistorySnapshotDto(int Version, Guid InvoiceId, int Revision, SalesInvoiceDraftDto Data, string DocumentStatus, string? KsefStatus, string? IssueMode,
    string? InvoiceNumber, string? KsefNumber, string CalculationVersion, bool CalculationComplete, ExactDecimal? Net, ExactDecimal? Vat, ExactDecimal? Gross, ExactDecimal? VatPln,
    bool IsKsefRequired, string? OriginalIssueMode, Guid? ReservationId, Guid? ApprovalId, ExactDecimal GlobalDiscount,
    IReadOnlyList<SalesInvoiceHistoryLineDto> Lines, IReadOnlyList<SalesInvoiceHistoryTaxDto> Taxes, InvoiceSettlementAmountsDto? Settlement,
    IReadOnlyList<QualificationDecisionStateDto> QualificationDecisions, IReadOnlyList<string>? AcceptedWarnings, IReadOnlyList<SalesInvoiceActionReasonDto> ActionReasons,
    Guid? ActiveOperationId, Guid? LastCompletedOperationId, Guid? PendingReservationId, string? PendingNumber, string? SubmissionMode, bool HasUncertainOutcome);
public sealed record SalesInvoiceHistoryLineDto(Guid Id, int Ordinal, ExactDecimal? Net, ExactDecimal? Vat, ExactDecimal? Gross, ExactDecimal? VatPln,
    ExactDecimal DiscountAllocation, ExactDecimal RoundingAdjustment, string? VatOrigin, ExactDecimal? BaseAdjustment);
public sealed record SalesInvoiceHistoryTaxDto(string TaxCode, ExactDecimal Net, ExactDecimal Vat, ExactDecimal Gross, ExactDecimal VatPln, VatCalculationDetailsDto? Details);

public sealed record SalesInvoiceOperationStatusDto(Guid OperationId, bool InProgress, SalesInvoiceOperationOutcomeDto Original, SalesInvoiceStatusDto? Current);

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record DeleteSalesInvoiceRequest(string Version);

public sealed record SalesInvoiceSnapshotDifferenceDto(Guid Before, Guid After, IReadOnlyList<string> ChangedFields, IReadOnlyList<SalesInvoiceLineDifferenceDto> Lines);
public sealed record SalesInvoiceLineDifferenceDto(Guid Id, string Kind, int? BeforeOrdinal, int? AfterOrdinal, bool DataChanged);
