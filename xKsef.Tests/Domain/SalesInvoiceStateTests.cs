using System.Text.Json;
using xKsef.Domain.InvoiceNumberSeries;
using xKsef.Domain.SalesInvoices;

namespace xKsef.Tests.Domain;

public sealed class SalesInvoiceStateTests
{
    private static readonly DateTimeOffset Now = new(2026, 11, 29, 12, 0, 0, TimeSpan.Zero);
    private static readonly OutsideKsefEditPermission Edit = new(true, true, true, true, true);

    private static SalesInvoice Approved(bool required = true)
    {
        var invoice = SalesInvoice.Create(Guid.NewGuid(), new()
        {
            NumberSeriesId = Guid.NewGuid(), PlannedIssueDate = new(2026, 11, 29),
            Lines = [new() { Id = Guid.NewGuid(), Description = "Test", Quantity = 1, UnitPrice = 10 }]
        }, "creator", Now, new());
        invoice.SetKsefRequired(required, "creator", Now);
        invoice.Approve(invoice.Revision, "approver", Now, "{}");
        return invoice;
    }

    private static InvoiceNumberReservation Reservation(SalesInvoice invoice) => new(invoice.TenantId, invoice.Id, invoice.CurrentApprovalId!.Value,
        invoice.Approvals.Last().ApprovedRevision, "AAAAAAAAAAA=", invoice.NumberSeriesId!.Value, 1, 2026, 1, "FV/1/2026", invoice.PlannedIssueDate!.Value, Guid.NewGuid(), "worker", Now, "test");
    private static VerifiedInvoiceIssuanceOutcome Evidence(SalesInvoice invoice, InvoiceNumberReservation reservation, bool accepted, Guid? operation = null) =>
        new(invoice.TenantId, invoice.Id, operation ?? reservation.OperationId, reservation.Id, invoice.CurrentApprovalId!.Value, reservation.FullNumber,
            accepted ? InvoiceIssuanceOutcomeKind.Accepted : InvoiceIssuanceOutcomeKind.DefinitelyNotAccepted, "test-only", accepted ? "TEST-KSEF" : null, Now);
    private static string Snapshot(object value) => JsonSerializer.Serialize(value);
    private static void Denied(SalesInvoice invoice, Action action)
    {
        var before = Snapshot(invoice);
        Assert.Throws<SalesInvoiceConflictException>(action);
        Assert.Equal(before, Snapshot(invoice));
    }

    public static IEnumerable<object?[]> Matrix()
    {
        foreach (var document in Enum.GetValues<DocumentStatus>())
        foreach (var ksef in new KsefStatus?[] { null }.Concat(Enum.GetValues<KsefStatus>().Select(x => (KsefStatus?)x)))
        foreach (var mode in new InvoiceIssueMode?[] { null }.Concat(Enum.GetValues<InvoiceIssueMode>().Select(x => (InvoiceIssueMode?)x)))
        foreach (var required in new[] { false, true })
        foreach (var numbered in new[] { false, true })
        foreach (var acceptedNumber in new[] { false, true })
            yield return [document, ksef, mode, required, numbered, acceptedNumber];
    }

    [Theory]
    [MemberData(nameof(Matrix))]
    public void CompleteStructuralMatrix(DocumentStatus document, KsefStatus? ksef, InvoiceIssueMode? mode, bool required, bool numbered, bool acceptedNumber)
    {
        // Independent table of expected combinations, including nullable values and both number-presence dimensions.
        var expected = document switch
        {
            DocumentStatus.Draft => ksef is null && mode is null,
            DocumentStatus.Approved => mode is null && ksef == (required ? KsefStatus.Pending : KsefStatus.NotRequired)
                || required && mode == InvoiceIssueMode.Online && ksef is KsefStatus.Processing or KsefStatus.Rejected
                || ksef == KsefStatus.ActionRequired && (mode is null || required && mode == InvoiceIssueMode.Online),
            DocumentStatus.Issued => mode switch
            {
                InvoiceIssueMode.Online => ksef == KsefStatus.Accepted,
                InvoiceIssueMode.OutsideKsef => ksef is KsefStatus.NotRequired or KsefStatus.Pending or KsefStatus.Processing or KsefStatus.Rejected or KsefStatus.ActionRequired,
                InvoiceIssueMode.TotalFailure => required && ksef == KsefStatus.NotRequired,
                InvoiceIssueMode.Offline24 or InvoiceIssueMode.OfflineMaintenance or InvoiceIssueMode.OfflineFailure => required && ksef is KsefStatus.Pending or KsefStatus.Processing or KsefStatus.Accepted or KsefStatus.Rejected or KsefStatus.ActionRequired,
                _ => false
            },
            DocumentStatus.Cancelled => mode == InvoiceIssueMode.OutsideKsef && ksef is KsefStatus.NotRequired or KsefStatus.Rejected,
            _ => false
        };
        expected &= numbered == (document is DocumentStatus.Issued or DocumentStatus.Cancelled) && acceptedNumber == (ksef == KsefStatus.Accepted);
        Assert.Equal(expected, SalesInvoiceState.IsValid(document, ksef, mode, required, numbered ? "FV/1" : null, acceptedNumber ? "TEST-KSEF" : null));
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void NewDraftCopiesTenantDefaultWithoutLinkingExistingDocuments(bool required)
    {
        var tenant = new xKsef.Domain.Tenants.Tenant(); Assert.True(tenant.DefaultIsKsefRequired);
        tenant.DefaultIsKsefRequired = required;
        var invoice = SalesInvoice.Create(tenant.Id, new(), "creator", Now, new(), tenant.DefaultIsKsefRequired);
        tenant.DefaultIsKsefRequired = !required;
        Assert.Equal(required, invoice.IsKsefRequired); Assert.Equal(DocumentStatus.Draft, invoice.DocumentStatus);
        Assert.Null(invoice.KsefStatus); Assert.Null(invoice.InvoiceIssueMode); Assert.Null(invoice.InvoiceNumber); Assert.Null(invoice.KsefNumber);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void ApprovalCanBeRevokedAndRepeatedWithoutDeletingHistory(bool required)
    {
        var invoice = Approved(required); var first = Snapshot(invoice.Approvals.Single());
        invoice.Unapprove(invoice.Revision, "user", Now);
        Assert.Null(invoice.KsefStatus); Assert.Null(invoice.InvoiceIssueMode); Assert.Null(invoice.CurrentApprovalId);
        Assert.Equal(first, Snapshot(invoice.Approvals.Single()));
        invoice.Approve(invoice.Revision, "other", Now, "{\"second\":true}");
        Assert.Equal(2, invoice.Approvals.Count); Assert.Equal(invoice.Approvals.Last().Id, invoice.CurrentApprovalId);
        Assert.Equal(required ? KsefStatus.Pending : KsefStatus.NotRequired, invoice.KsefStatus);
        Assert.Equal(first, Snapshot(invoice.Approvals.First()));
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void OnlineResultAndUnknownOutcomeAreDistinct(bool accepted)
    {
        var invoice = Approved(); var reservation = Reservation(invoice);
        invoice.BeginOnline(reservation, "worker", Now);
        invoice.MarkUncertain(reservation.OperationId, "worker", Now);
        Denied(invoice, () => invoice.Unapprove(invoice.Revision, "user", Now));
        Denied(invoice, () => invoice.BeginOnline(Reservation(invoice), "worker", Now));
        Denied(invoice, () => invoice.ConfirmOutcome(Evidence(invoice, reservation, false) with { Kind = InvoiceIssuanceOutcomeKind.Uncertain }, "worker", Now));
        invoice.ConfirmOutcome(Evidence(invoice, reservation, accepted), "worker", Now);
        Assert.Equal(accepted ? DocumentStatus.Issued : DocumentStatus.Approved, invoice.DocumentStatus);
        Assert.Equal(accepted ? KsefStatus.Accepted : KsefStatus.Rejected, invoice.KsefStatus);
        Assert.Equal(accepted ? reservation.FullNumber : null, invoice.InvoiceNumber);
        Assert.False(invoice.HasUncertainOutcome);
        Denied(invoice, () => invoice.ConfirmOutcome(Evidence(invoice, reservation, !accepted), "worker", Now));
        if (accepted) Denied(invoice, () => invoice.Unapprove(invoice.Revision, "user", Now));
        else { invoice.Unapprove(invoice.Revision, "user", Now); Assert.Single(invoice.Approvals); }
    }

    [Theory]
    [InlineData(InvoiceIssueMode.Offline24)]
    [InlineData(InvoiceIssueMode.OfflineMaintenance)]
    [InlineData(InvoiceIssueMode.OfflineFailure)]
    [InlineData(InvoiceIssueMode.TotalFailure)]
    [InlineData(InvoiceIssueMode.OutsideKsef)]
    public void LocalIssuanceConsumesNumberWithoutKsefNumber(InvoiceIssueMode mode)
    {
        var invoice = Approved(mode != InvoiceIssueMode.OutsideKsef); var reservation = Reservation(invoice);
        invoice.IssueLocally(reservation, mode, "worker", Now);
        Assert.Equal(DocumentStatus.Issued, invoice.DocumentStatus); Assert.Null(invoice.KsefNumber);
        Assert.Equal(reservation.FullNumber, invoice.InvoiceNumber); Assert.True(reservation.HoldsNumber);
        Assert.Equal(InvoiceNumberReservationState.Finalized, reservation.State);
        Denied(invoice, () => invoice.UpdateDraft(invoice.ToDraft(), "user", Now, new()));
        Assert.Throws<InvoiceNumberingConflictException>(() => reservation.Resolve(Evidence(invoice, reservation, false), false, "worker", Now));
        if (mode != InvoiceIssueMode.OutsideKsef)
        {
            Denied(invoice, () => invoice.CancelOutsideKsef(Edit, "user", Now));
            Denied(invoice, () => invoice.UpdateOutsideKsef(invoice.ToDraft(), Edit, "user", Now, new()));
        }
        if (mode == InvoiceIssueMode.TotalFailure)
            Denied(invoice, () => invoice.BeginLaterSubmission(Guid.NewGuid(), InvoiceIssueMode.Online, "worker", Now));
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void LaterOutsideSubmissionPreservesFinalNumberAndOriginalModeUntilAcceptance(bool accepted)
    {
        var invoice = Approved(false); var reservation = Reservation(invoice);
        invoice.IssueLocally(reservation, InvoiceIssueMode.OutsideKsef, "worker", Now);
        var op = Guid.NewGuid(); invoice.BeginLaterSubmission(op, InvoiceIssueMode.Online, "worker", Now);
        Assert.Equal(InvoiceIssueMode.OutsideKsef, invoice.InvoiceIssueMode);
        Denied(invoice, () => invoice.UpdateOutsideKsef(invoice.ToDraft(), Edit, "user", Now, new()));
        invoice.ConfirmOutcome(Evidence(invoice, reservation, accepted, op), "worker", Now);
        Assert.Equal(DocumentStatus.Issued, invoice.DocumentStatus); Assert.Equal(reservation.FullNumber, invoice.InvoiceNumber);
        Assert.Equal(accepted ? InvoiceIssueMode.Online : InvoiceIssueMode.OutsideKsef, invoice.InvoiceIssueMode);
        Assert.Equal(InvoiceIssueMode.OutsideKsef, invoice.OriginalIssueMode);
        Assert.True(reservation.HoldsNumber);
    }

    [Theory]
    [InlineData(InvoiceIssueMode.Offline24, true)]
    [InlineData(InvoiceIssueMode.Offline24, false)]
    [InlineData(InvoiceIssueMode.OfflineMaintenance, true)]
    [InlineData(InvoiceIssueMode.OfflineMaintenance, false)]
    [InlineData(InvoiceIssueMode.OfflineFailure, true)]
    [InlineData(InvoiceIssueMode.OfflineFailure, false)]
    public void OfflineRegistrationNeverChangesIssuedStatusOrReleasesFinalNumber(InvoiceIssueMode mode, bool accepted)
    {
        var invoice = Approved(); var reservation = Reservation(invoice); invoice.IssueLocally(reservation, mode, "worker", Now);
        var operation = Guid.NewGuid(); invoice.BeginLaterSubmission(operation, mode, "worker", Now);
        invoice.ConfirmOutcome(Evidence(invoice, reservation, accepted, operation), "worker", Now);
        Assert.Equal(DocumentStatus.Issued, invoice.DocumentStatus); Assert.Equal(mode, invoice.InvoiceIssueMode);
        Assert.Equal(accepted ? KsefStatus.Accepted : KsefStatus.Rejected, invoice.KsefStatus);
        Assert.Equal(reservation.FullNumber, invoice.InvoiceNumber); Assert.True(reservation.HoldsNumber);
        Denied(invoice, () => invoice.UpdateDraft(invoice.ToDraft(), "user", Now, new()));
        Denied(invoice, () => invoice.CancelOutsideKsef(Edit, "user", Now));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void FailedLocalIssuanceDoesNotPartiallyFinalizeReservation(bool overflow)
    {
        var invoice = Approved(); var reservation = Reservation(invoice);
        if (overflow) typeof(SalesInvoice).GetProperty(nameof(SalesInvoice.Revision))!.SetValue(invoice, int.MaxValue);
        var before = Snapshot(invoice); var numberBefore = Snapshot(reservation);
        if (overflow) Assert.Throws<OverflowException>(() => invoice.IssueLocally(reservation, InvoiceIssueMode.Offline24, "worker", Now));
        else Assert.Throws<ArgumentException>(() => invoice.IssueLocally(reservation, InvoiceIssueMode.Offline24, "", Now));
        Assert.Equal(before, Snapshot(invoice)); Assert.Equal(numberBefore, Snapshot(reservation));
    }

    [Fact]
    public void TechnicalRetryRequiresExplicitRevalidationAndNewReservation()
    {
        var invoice = Approved(); var first = Reservation(invoice); invoice.BeginOnline(first, "worker", Now);
        invoice.ConfirmOutcome(Evidence(invoice, first, false), "worker", Now);
        first.Resolve(Evidence(invoice, first, false), false, "worker", Now);
        Denied(invoice, () => invoice.BeginOnline(Reservation(invoice), "worker", Now));
        Denied(invoice, () => invoice.BeginOnline(first, "worker", Now, new(InvoiceRetryCause.Technical, true)));
        var retry = Reservation(invoice); invoice.BeginOnline(retry, "worker", Now, new(InvoiceRetryCause.Technical, true));
        Denied(invoice, () => invoice.ConfirmOutcome(Evidence(invoice, first, true), "worker", Now));
        invoice.ConfirmOutcome(Evidence(invoice, retry, true), "worker", Now);
        Assert.Equal(KsefStatus.Accepted, invoice.KsefStatus);
    }

    [Theory]
    [InlineData(InvoiceRetryCause.Technical, true, false, true)]
    [InlineData(InvoiceRetryCause.Technical, false, false, false)]
    [InlineData(InvoiceRetryCause.NumberConflict, true, false, false)]
    [InlineData(InvoiceRetryCause.NumberConflict, true, true, true)]
    [InlineData(InvoiceRetryCause.NumberConflict, false, true, false)]
    [InlineData(InvoiceRetryCause.Business, true, true, false)]
    [InlineData(InvoiceRetryCause.Unknown, true, true, false)]
    public void RejectedOnlineCanOnlyRetryRecognizedTechnicalCauses(InvoiceRetryCause cause, bool dateRevalidated, bool conflictResolved, bool allowed)
    {
        var invoice = Approved(); var first = Reservation(invoice); invoice.BeginOnline(first, "worker", Now);
        invoice.ConfirmOutcome(Evidence(invoice, first, false), "worker", Now);
        first.Resolve(Evidence(invoice, first, false), false, "worker", Now);
        var next = Reservation(invoice); var permission = new OnlineRetryPermission(cause, dateRevalidated, conflictResolved);
        if (allowed) { invoice.BeginOnline(next, "worker", Now, permission); Assert.Equal(next.OperationId, invoice.ActiveOperationId); }
        else Denied(invoice, () => invoice.BeginOnline(next, "worker", Now, permission));
    }

    [Fact]
    public void OutsideEditAndCancellationEnforceGatesAndTerminalState()
    {
        var invoice = Approved(false); invoice.IssueLocally(Reservation(invoice), InvoiceIssueMode.OutsideKsef, "user", Now);
        Denied(invoice, () => invoice.UpdateOutsideKsef(invoice.ToDraft(), Edit with { TenantAllows = false }, "user", Now, new()));
        Denied(invoice, () => invoice.UpdateOutsideKsef(invoice.ToDraft() with { NumberSeriesId = Guid.NewGuid() }, Edit, "user", Now, new()));
        var id = invoice.Id; var line = invoice.Lines[0].Id;
        invoice.UpdateOutsideKsef(invoice.ToDraft() with { Notes = "local edit" }, Edit, "user", Now, new(), isKsefRequired: true);
        Assert.True(invoice.IsKsefRequired);
        Assert.Equal(id, invoice.Id); Assert.Equal(line, invoice.Lines[0].Id);
        invoice.CancelOutsideKsef(Edit with { TenantAllows = false, UserAllows = false }, "user", Now);
        Assert.Equal(DocumentStatus.Cancelled, invoice.DocumentStatus); Assert.NotNull(invoice.InvoiceNumber);
        Denied(invoice, () => invoice.CancelOutsideKsef(Edit, "user", Now));
        Denied(invoice, () => invoice.UpdateOutsideKsef(invoice.ToDraft(), Edit, "user", Now, new()));
        Denied(invoice, () => invoice.BeginLaterSubmission(Guid.NewGuid(), InvoiceIssueMode.Online, "user", Now));
    }

    [Fact]
    public void TenantAndReservationIdentityAreCheckedBeforeMutation()
    {
        var invoice = Approved(); var other = Approved(); var otherReservation = Reservation(other); var original = Snapshot(otherReservation);
        Denied(invoice, () => invoice.BeginOnline(otherReservation, "worker", Now));
        Denied(invoice, () => invoice.IssueLocally(otherReservation, InvoiceIssueMode.Offline24, "worker", Now));
        Assert.Equal(original, Snapshot(otherReservation));
        var reservation = Reservation(invoice); invoice.BeginOnline(reservation, "worker", Now);
        Denied(invoice, () => invoice.ConfirmOutcome(Evidence(invoice, reservation, true) with { TenantId = other.TenantId }, "worker", Now));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void AutomaticResumeRequiresAllReasonsAndRespectsOnlineBusinessDate(bool offline)
    {
        var invoice = Approved();
        if (offline) invoice.IssueLocally(Reservation(invoice), InvoiceIssueMode.Offline24, "worker", Now);
        invoice.RequireAction(new("Credentials", "{}", Now, null, InvoiceResumePolicy.Automatic), "worker", Now);
        invoice.RequireAction(new("Rate", "{}", Now, null, InvoiceResumePolicy.Automatic), "worker", Now);
        invoice.ResolveAction("Credentials", "worker", Now);
        Denied(invoice, () => invoice.Resume(new(2026, 11, 29), true, true, "worker", Now));
        invoice.ResolveAction("Rate", "worker", Now);
        if (!offline) Denied(invoice, () => invoice.Resume(new(2026, 11, 30), true, true, "worker", Now));
        invoice.Resume(offline ? new(2026, 12, 1) : new(2026, 11, 29), true, true, "worker", Now);
        Assert.Equal(KsefStatus.Pending, invoice.KsefStatus); Assert.Equal(2, invoice.ActionReasons.Count);
    }

    [Fact]
    public void ReconciliationCanResumeAfterPlannedDayWithoutStartingNewSubmission()
    {
        var invoice = Approved(); var reservation = Reservation(invoice); invoice.BeginOnline(reservation, "worker", Now);
        invoice.MarkUncertain(reservation.OperationId, "worker", Now);
        invoice.RequireAction(new("UnknownOutcome", "{}", Now, null, InvoiceResumePolicy.ReconcileOutcome), "worker", Now);
        invoice.ResolveAction("UnknownOutcome", "worker", Now);
        invoice.Resume(new(2026, 12, 1), true, true, "worker", Now);
        Assert.True(invoice.HasUncertainOutcome); Assert.Equal(reservation.OperationId, invoice.ActiveOperationId);
        Assert.Equal(KsefStatus.Processing, invoice.KsefStatus);
        Denied(invoice, () => invoice.BeginOnline(Reservation(invoice), "worker", Now));
    }

    [Theory]
    [InlineData(InvoiceResumePolicy.UserDecision)]
    [InlineData(InvoiceResumePolicy.ReconcileOutcome)]
    public void NewWarningsAndBusinessIssuesDoNotAutomaticallyResume(InvoiceResumePolicy policy)
    {
        var invoice = Approved(); invoice.RequireAction(new("Review", "{}", Now, null, policy), "worker", Now);
        invoice.ResolveAction("Review", "user", Now);
        Denied(invoice, () => invoice.Resume(new(2026, 11, 29), true, true, "worker", Now));
        invoice.Resume(new(2026, 11, 29), false, true, "user", Now);
        Assert.Equal(KsefStatus.Pending, invoice.KsefStatus);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void TerminalAcceptedAndCancelledRejectEveryMutation(bool accepted)
    {
        var invoice = Approved(accepted); var reservation = Reservation(invoice);
        if (accepted) { invoice.BeginOnline(reservation, "worker", Now); invoice.ConfirmOutcome(Evidence(invoice, reservation, true), "worker", Now); }
        else { invoice.IssueLocally(reservation, InvoiceIssueMode.OutsideKsef, "worker", Now); invoice.CancelOutsideKsef(Edit, "user", Now); }
        var history = Snapshot(invoice.Approvals);
        foreach (var operation in new Action[] {
            () => invoice.SetKsefRequired(false, "user", Now),
            () => invoice.Approve(invoice.Revision, "user", Now, "{}"),
            () => invoice.Unapprove(invoice.Revision, "user", Now),
            () => invoice.UpdateDraft(invoice.ToDraft(), "user", Now, new()),
            () => invoice.BeginOnline(reservation, "worker", Now),
            () => invoice.IssueLocally(reservation, InvoiceIssueMode.Offline24, "worker", Now),
            () => invoice.MarkUncertain(reservation.OperationId, "worker", Now),
            () => invoice.RequireAction(new("late", "{}", Now, null, InvoiceResumePolicy.UserDecision), "worker", Now),
            () => invoice.CancelOutsideKsef(Edit, "user", Now),
            () => invoice.UpdateOutsideKsef(invoice.ToDraft(), Edit, "user", Now, new()) }) Denied(invoice, operation);
        Assert.Equal(history, Snapshot(invoice.Approvals));
    }
}
