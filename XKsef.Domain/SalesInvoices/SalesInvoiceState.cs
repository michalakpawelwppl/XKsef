namespace xKsef.Domain.SalesInvoices;

public enum DocumentStatus { Draft = 0, Approved = 1, Issued = 2, Cancelled = 3 }
public enum KsefStatus { NotRequired = 0, Pending = 1, Processing = 2, Accepted = 3, Rejected = 4, ActionRequired = 5 }
public enum InvoiceIssueMode { Online = 0, Offline24 = 1, OfflineMaintenance = 2, OfflineFailure = 3, TotalFailure = 4, OutsideKsef = 5 }
public enum InvoiceResumePolicy { Automatic = 0, UserDecision = 1, ReconcileOutcome = 2 }
public enum InvoiceRetryCause { Technical = 0, NumberConflict = 1, Business = 2, Unknown = 3 }

public sealed record OnlineRetryPermission(InvoiceRetryCause Cause, bool DateRevalidated, bool NumberConflictResolved = false)
{
    public bool Allows => DateRevalidated && (Cause == InvoiceRetryCause.Technical || Cause == InvoiceRetryCause.NumberConflict && NumberConflictResolved);
}

public sealed record InvoiceActionReason(string Code, string Parameters, DateTimeOffset DetectedAt, DateTimeOffset? ResolvedAt, InvoiceResumePolicy ResumePolicy);

/// <summary>Structural matrix, shared by transitions and persistence tests. Business validation is separate.</summary>
public static class SalesInvoiceState
{
    public static bool IsValid(DocumentStatus document, KsefStatus? ksef, InvoiceIssueMode? mode, bool required, string? number, string? ksefNumber)
    {
        if (!Enum.IsDefined(document) || ksef is { } k && !Enum.IsDefined(k) || mode is { } m && !Enum.IsDefined(m)) return false;
        if (ksef == KsefStatus.Accepted ? string.IsNullOrWhiteSpace(ksefNumber) : ksefNumber is not null) return false;
        if (document is DocumentStatus.Draft or DocumentStatus.Approved)
        {
            if (number is not null || ksefNumber is not null) return false;
            if (document == DocumentStatus.Draft) return ksef is null && mode is null;
            return (mode is null && ksef == (required ? KsefStatus.Pending : KsefStatus.NotRequired))
                || (required && mode == InvoiceIssueMode.Online && ksef is KsefStatus.Processing or KsefStatus.Rejected)
                || (ksef == KsefStatus.ActionRequired && (mode is null || required && mode == InvoiceIssueMode.Online));
        }
        if (string.IsNullOrWhiteSpace(number)) return false;
        if (document == DocumentStatus.Cancelled) return mode == InvoiceIssueMode.OutsideKsef && ksef is KsefStatus.NotRequired or KsefStatus.Rejected;
        return mode switch
        {
            InvoiceIssueMode.Online => ksef == KsefStatus.Accepted,
            InvoiceIssueMode.Offline24 or InvoiceIssueMode.OfflineMaintenance or InvoiceIssueMode.OfflineFailure => required && ksef is KsefStatus.Pending or KsefStatus.Processing or KsefStatus.Accepted or KsefStatus.Rejected or KsefStatus.ActionRequired,
            InvoiceIssueMode.TotalFailure => required && ksef == KsefStatus.NotRequired && ksefNumber is null,
            InvoiceIssueMode.OutsideKsef => ksef is KsefStatus.NotRequired or KsefStatus.Pending or KsefStatus.Processing or KsefStatus.Rejected or KsefStatus.ActionRequired,
            _ => false
        };
    }
}

/// <summary>Facts checked by the application before committing a permitted OutsideKsef edit.</summary>
public sealed record OutsideKsefEditPermission(bool TenantAllows, bool UserAllows, bool HasPermission, bool WarningsAccepted, bool FullyValidated, bool NumberingUnchanged = false)
{
    public bool Allows => TenantAllows && UserAllows && HasPermission && WarningsAccepted && FullyValidated;
}
