using xKsef.Domain.InvoiceNumberSeries;
using System.Text.Json;
using xKsef.Domain.SalesInvoices.History;
using xKsef.Domain.SalesInvoices.Calculation;
using KsefState = xKsef.Domain.SalesInvoices.KsefStatus;
using IssueMode = xKsef.Domain.SalesInvoices.InvoiceIssueMode;

namespace xKsef.Domain.SalesInvoices;

public sealed partial class SalesInvoice
{
    public KsefStatus? KsefStatus { get; private set; }
    public InvoiceIssueMode? InvoiceIssueMode { get; private set; }
    public InvoiceIssueMode? OriginalIssueMode { get; private set; }
    public bool IsKsefRequired { get; private set; } = true;
    public Guid? CurrentApprovalId { get; private set; }
    public Guid? ActiveOperationId { get; private set; }
    public Guid? LastCompletedOperationId { get; private set; }
    public string? PendingInvoiceNumber { get; private set; }
    public Guid? PendingNumberReservationId { get; private set; }
    public InvoiceIssueMode? SubmissionMode { get; private set; }
    public KsefStatus? ResumeKsefStatus { get; private set; }
    public bool HasUncertainOutcome { get; private set; }
    public IReadOnlyList<InvoiceActionReason> ActionReasons { get; private set; } = Array.Empty<InvoiceActionReason>();

    public void SetKsefRequired(bool required, string actor, DateTimeOffset now)
    {
        if (DocumentStatus != DocumentStatus.Draft) throw new SalesInvoiceConflictException();
        var revision = NextRevision(actor);
        IsKsefRequired = required; Touch(revision, actor, now);
    }

    public void BeginOnline(InvoiceNumberReservation reservation, string actor, DateTimeOffset now, OnlineRetryPermission? retry = null)
    {
        CheckReservation(reservation);
        if (DocumentStatus != DocumentStatus.Approved || !IsKsefRequired || ActiveOperationId is not null || HasUncertainOutcome || reservation.OperationId == LastCompletedOperationId
            || !(KsefStatus == KsefState.Pending || KsefStatus == KsefState.Rejected && retry is { Allows: true })) throw new SalesInvoiceConflictException();
        var revision = NextRevision(actor);
        EnsureState(DocumentStatus.Approved, KsefState.Processing, IssueMode.Online, null, null);
        ActiveOperationId = reservation.OperationId; PendingNumberReservationId = reservation.Id; PendingInvoiceNumber = reservation.FullNumber; SubmissionMode = IssueMode.Online;
        KsefStatus = KsefState.Processing; InvoiceIssueMode = IssueMode.Online; Touch(revision, actor, now);
    }

    /// <summary>The surrounding unit of work persists the invoice, counter and reservation together; no HTTP is performed here.</summary>
    public void IssueLocally(InvoiceNumberReservation reservation, InvoiceIssueMode mode, string actor, DateTimeOffset now)
    {
        CheckReservation(reservation);
        if (DocumentStatus != DocumentStatus.Approved || ActiveOperationId is not null || HasUncertainOutcome || InvoiceIssueMode is not null
            || mode is not (IssueMode.Offline24 or IssueMode.OfflineMaintenance or IssueMode.OfflineFailure or IssueMode.TotalFailure or IssueMode.OutsideKsef)
            || (mode == IssueMode.OutsideKsef ? IsKsefRequired || KsefStatus != KsefState.NotRequired : !IsKsefRequired || KsefStatus != KsefState.Pending)) throw new SalesInvoiceConflictException();
        var ksef = mode is IssueMode.OutsideKsef or IssueMode.TotalFailure ? KsefState.NotRequired : KsefState.Pending;
        EnsureState(DocumentStatus.Issued, ksef, mode, reservation.FullNumber, null);
        var revision = NextRevision(actor);
        reservation.FinalizeLocally(mode, actor, now);
        FinalNumberReservationId = reservation.Id; InvoiceNumber = reservation.FullNumber; NormalizedInvoiceNumber = reservation.NormalizedNumber;
        DocumentStatus = DocumentStatus.Issued; KsefStatus = ksef; InvoiceIssueMode = mode; OriginalIssueMode = mode; Touch(revision, actor, now);
        RecordHistory(SalesInvoiceEventKind.Issued, actor, now, snapshot: true, operationId: reservation.OperationId);
    }

    /// <summary>For an already issued document. The legal timing of IsKsefRequired remains the responsibility of the future issuing workflow.</summary>
    public void BeginLaterSubmission(Guid operationId, InvoiceIssueMode targetMode, string actor, DateTimeOffset now)
    {
        if (DocumentStatus != DocumentStatus.Issued || ActiveOperationId is not null || HasUncertainOutcome || operationId == Guid.Empty || operationId == LastCompletedOperationId
            || KsefStatus is not (KsefState.Pending or KsefState.NotRequired or KsefState.Rejected)
            || InvoiceIssueMode == IssueMode.TotalFailure || InvoiceIssueMode == IssueMode.Online
            || targetMode is not (IssueMode.Online or IssueMode.Offline24 or IssueMode.OfflineMaintenance or IssueMode.OfflineFailure)
            || InvoiceIssueMode != IssueMode.OutsideKsef && targetMode != InvoiceIssueMode) throw new SalesInvoiceConflictException();
        var revision = NextRevision(actor);
        EnsureState(DocumentStatus, KsefState.Processing, InvoiceIssueMode, InvoiceNumber, null);
        ActiveOperationId = operationId; SubmissionMode = targetMode; KsefStatus = KsefState.Processing; Touch(revision, actor, now);
    }

    public void MarkUncertain(Guid operationId, string actor, DateTimeOffset now)
    {
        RequireOperation(operationId);
        var revision = NextRevision(actor);
        HasUncertainOutcome = true; KsefStatus = KsefState.Processing; Touch(revision, actor, now);
    }

    public void ConfirmOutcome(VerifiedInvoiceIssuanceOutcome evidence, string actor, DateTimeOffset now)
    {
        RequireOperation(evidence.OperationId);
        var reservationId = PendingNumberReservationId ?? FinalNumberReservationId;
        if (evidence.TenantId != TenantId || evidence.InvoiceId != Id || evidence.ReservationId != reservationId || evidence.ApprovalId != CurrentApprovalId
            || string.IsNullOrWhiteSpace(evidence.EvidenceId) || evidence.EvidenceId.Length > 256 || evidence.ConfirmedAt == default
            || evidence.Kind == InvoiceIssuanceOutcomeKind.Uncertain || !Enum.IsDefined(evidence.Kind)
            || string.IsNullOrWhiteSpace(evidence.InvoiceNumber) || evidence.InvoiceNumber.Length > 100
            || evidence.InvoiceNumber != (InvoiceNumber ?? PendingInvoiceNumber)) throw new SalesInvoiceConflictException();
        var wasIssued = DocumentStatus == DocumentStatus.Issued;
        var originalMode = InvoiceIssueMode;
        var beforeModeChange = wasIssued && originalMode == IssueMode.OutsideKsef ? SalesInvoiceHistoryJson.Capture(this) : null;
        var accepted = evidence.Kind == InvoiceIssuanceOutcomeKind.Accepted;
        if (accepted ? string.IsNullOrWhiteSpace(evidence.KsefNumber) || evidence.KsefNumber.Length > 100 : evidence.KsefNumber is not null) throw new SalesInvoiceConflictException();
        var document = accepted ? DocumentStatus.Issued : DocumentStatus;
        var ksef = accepted ? KsefState.Accepted : KsefState.Rejected;
        var mode = accepted ? SubmissionMode : InvoiceIssueMode;
        var number = document == DocumentStatus.Issued ? evidence.InvoiceNumber : null;
        EnsureState(document, ksef, mode, number, evidence.KsefNumber);
        var revision = NextRevision(actor);
        if (accepted)
        {
            InvoiceNumber = number; NormalizedInvoiceNumber = number!.ToUpperInvariant(); KsefNumber = evidence.KsefNumber;
            FinalNumberReservationId = reservationId;
            OriginalIssueMode ??= mode;
        }
        DocumentStatus = document; KsefStatus = ksef; InvoiceIssueMode = mode;
        LastCompletedOperationId = ActiveOperationId;
        ActiveOperationId = null; PendingNumberReservationId = null; PendingInvoiceNumber = null; SubmissionMode = null; ResumeKsefStatus = null; HasUncertainOutcome = false;
        Touch(revision, actor, now);
        if (accepted && !wasIssued) RecordHistory(SalesInvoiceEventKind.Issued, actor, now, snapshot: true, operationId: evidence.OperationId);
        else if (accepted && originalMode != InvoiceIssueMode) RecordHistory(SalesInvoiceEventKind.IssueModeChanged, actor, now, snapshot: true, before: beforeModeChange, operationId: evidence.OperationId);
    }

    public void RequireAction(InvoiceActionReason reason, string actor, DateTimeOffset now)
    {
        if (reason is null || string.IsNullOrWhiteSpace(reason.Code) || reason.Code.Length > 100 || reason.Parameters is null || reason.Parameters.Length > 4000
            || reason.DetectedAt == default || reason.ResolvedAt is not null || !Enum.IsDefined(reason.ResumePolicy)
            || ActionReasons.Any(x => x.Code == reason.Code && x.ResolvedAt is null)) throw new ArgumentException("Nieprawidłowa przyczyna interwencji.");
        try
        {
            using var parameters = JsonDocument.Parse(reason.Parameters);
            if (parameters.RootElement.ValueKind != JsonValueKind.Object) throw new ArgumentException("Parametry przyczyny muszą być obiektem JSON.");
        }
        catch (JsonException exception) { throw new ArgumentException("Nieprawidłowe parametry przyczyny.", nameof(reason), exception); }
        EnsureState(DocumentStatus, KsefState.ActionRequired, InvoiceIssueMode, InvoiceNumber, KsefNumber);
        if (DocumentStatus is DocumentStatus.Draft or DocumentStatus.Cancelled || KsefStatus == KsefState.Accepted) throw new SalesInvoiceConflictException();
        var revision = NextRevision(actor);
        ActionReasons = Array.AsReadOnly(ActionReasons.Append(reason with { DetectedAt = reason.DetectedAt.ToUniversalTime() }).ToArray());
        if (KsefStatus != KsefState.ActionRequired) ResumeKsefStatus = KsefStatus;
        KsefStatus = KsefState.ActionRequired; Touch(revision, actor, now);
    }

    public void ResolveAction(string code, string actor, DateTimeOffset now)
    {
        if (KsefStatus != KsefState.ActionRequired || !ActionReasons.Any(x => x.Code == code && x.ResolvedAt is null)
            || ActionReasons.Any(x => x.Code == code && x.ResolvedAt is null && x.DetectedAt > now)) throw new SalesInvoiceConflictException();
        var revision = NextRevision(actor);
        ActionReasons = Array.AsReadOnly(ActionReasons.Select(x => x.Code == code && x.ResolvedAt is null ? x with { ResolvedAt = now.ToUniversalTime() } : x).ToArray());
        Touch(revision, actor, now);
    }

    /// <param name="businessDate">Europe/Warsaw date supplied by the caller using TimeProvider.</param>
    public void Resume(DateOnly businessDate, bool automatic, bool revalidated, string actor, DateTimeOffset now)
    {
        if (KsefStatus != KsefState.ActionRequired || !revalidated || ActionReasons.Count == 0 || ActionReasons.Any(x => x.ResolvedAt is null)
            || automatic && !HasUncertainOutcome && ActionReasons.Any(x => x.ResumePolicy != InvoiceResumePolicy.Automatic)
            || automatic && DocumentStatus == DocumentStatus.Approved && !HasUncertainOutcome && PlannedIssueDate != businessDate) throw new SalesInvoiceConflictException();
        var next = ActiveOperationId is not null ? KsefState.Processing : ResumeKsefStatus ?? throw new SalesInvoiceConflictException();
        var mode = DocumentStatus == DocumentStatus.Approved && next != KsefState.Processing ? null : InvoiceIssueMode;
        EnsureState(DocumentStatus, next, mode, InvoiceNumber, KsefNumber);
        var revision = NextRevision(actor);
        KsefStatus = next; InvoiceIssueMode = mode; ResumeKsefStatus = null; Touch(revision, actor, now);
    }

    public void CancelOutsideKsef(OutsideKsefEditPermission permission, string actor, DateTimeOffset now)
    {
        // Cancellation is independent of the editing preference, but requires its own permission and legal acknowledgement.
        if (permission is null || !permission.HasPermission || !permission.WarningsAccepted || DocumentStatus != DocumentStatus.Issued
            || InvoiceIssueMode != IssueMode.OutsideKsef || ActiveOperationId is not null || HasUncertainOutcome) throw new SalesInvoiceConflictException();
        EnsureState(DocumentStatus.Cancelled, KsefStatus, InvoiceIssueMode, InvoiceNumber, KsefNumber);
        var revision = NextRevision(actor);
        DocumentStatus = DocumentStatus.Cancelled; Touch(revision, actor, now);
        RecordHistory(SalesInvoiceEventKind.Cancelled, actor, now, snapshot: true);
    }

    public void UpdateOutsideKsef(SalesInvoiceDraft draft, OutsideKsefEditPermission permission, string actor, DateTimeOffset now, SalesInvoiceCalculator calculator, bool? isKsefRequired = null)
    {
        if (permission is null || !permission.Allows || DocumentStatus != DocumentStatus.Issued || InvoiceIssueMode != IssueMode.OutsideKsef
            || ActiveOperationId is not null || HasUncertainOutcome || KsefStatus is not (KsefState.NotRequired or KsefState.Rejected)) throw new SalesInvoiceConflictException();
        // A change affecting numbering must be implemented by the future atomic predecessor/successor workflow.
        if (draft.NumberSeriesId != NumberSeriesId || draft.PlannedIssueDate != PlannedIssueDate && !permission.NumberingUnchanged) throw new SalesInvoiceConflictException();
        var preview = Create(TenantId, draft, actor, now, calculator);
        if (!preview.CalculationComplete) throw new SalesInvoiceConflictException();
        var before = SalesInvoiceHistoryJson.Capture(this);
        ApplyBusinessData(draft, actor, now, calculator);
        IsKsefRequired = isKsefRequired ?? IsKsefRequired;
        RecordHistory(SalesInvoiceEventKind.IssuedEdited, actor, now, snapshot: true, before: before);
    }

    private void CheckReservation(InvoiceNumberReservation reservation)
    {
        if (reservation is null || reservation.TenantId != TenantId || reservation.InvoiceId != Id || reservation.ApprovalId != CurrentApprovalId
            || reservation.SeriesId != NumberSeriesId || reservation.IssueDate != PlannedIssueDate || reservation.State != InvoiceNumberReservationState.Active
            || reservation.ApprovedRevision != _approvals.SingleOrDefault(x => x.Id == CurrentApprovalId)?.ApprovedRevision) throw new SalesInvoiceConflictException();
    }

    private void RequireOperation(Guid operationId)
    {
        if (operationId == Guid.Empty || ActiveOperationId != operationId || KsefStatus is not (KsefState.Processing or KsefState.ActionRequired)
            || DocumentStatus is DocumentStatus.Draft or DocumentStatus.Cancelled) throw new SalesInvoiceConflictException();
    }

    private void EnsureState(DocumentStatus document, KsefStatus? ksef, InvoiceIssueMode? mode, string? number, string? ksefNumber)
    {
        if (!SalesInvoiceState.IsValid(document, ksef, mode, IsKsefRequired, number, ksefNumber)) throw new SalesInvoiceConflictException();
    }

    private int NextRevision(string actor)
    {
        if (string.IsNullOrWhiteSpace(actor) || actor.Length > 450) throw new ArgumentException("Nieprawidłowy użytkownik.");
        return checked(Revision + 1);
    }

    private void Touch(int revision, string actor, DateTimeOffset now) { Revision = revision; UpdatedBy = actor; UpdatedAt = now.ToUniversalTime(); }
}
