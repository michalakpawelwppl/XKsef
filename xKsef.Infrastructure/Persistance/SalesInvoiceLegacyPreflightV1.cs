using Microsoft.Data.SqlClient;

namespace xKsef.Infrastructure.Persistence;

/// <summary>Immutable policy for the pre-3B schema. Only identifiers and reason codes are returned.</summary>
public static class SalesInvoiceLegacyPreflightV1
{
    public const string IssuesSql = """
        SELECT i.TenantId, i.Id AS InvoiceId, i.Status AS LegacyStatus, reason.Code AS Reason
        FROM SalesInvoices i WITH (TABLOCKX,HOLDLOCK)
        CROSS APPLY (VALUES
          (CASE WHEN i.Status NOT IN (0,1) THEN 'UnsupportedLegacyStatus' END),
          (CASE WHEN i.InvoiceNumber IS NOT NULL OR i.KsefNumber IS NOT NULL OR i.FinalNumberReservationId IS NOT NULL OR i.NormalizedInvoiceNumber IS NOT NULL THEN 'NumberingRequiresReconciliation' END),
          (CASE WHEN EXISTS (SELECT 1 FROM InvoiceNumberReservations r WHERE r.TenantId=i.TenantId AND r.InvoiceId=i.Id) THEN 'IssuanceHistoryRequiresReconciliation' END),
          (CASE WHEN i.Status=0 AND EXISTS (SELECT 1 FROM SalesInvoiceApprovals a WHERE a.TenantId=i.TenantId AND a.SalesInvoiceId=i.Id) THEN 'DraftHasApproval' END),
          (CASE WHEN i.Status=1 AND (SELECT COUNT(*) FROM SalesInvoiceApprovals a WHERE a.TenantId=i.TenantId AND a.SalesInvoiceId=i.Id)<>1 THEN 'ApprovedRequiresOneApproval' END),
          (CASE WHEN i.Status=1 AND EXISTS (SELECT 1 FROM SalesInvoiceApprovals a WHERE a.TenantId=i.TenantId AND a.SalesInvoiceId=i.Id AND a.ApprovedRevision<>i.Revision) THEN 'ApprovalRevisionMismatch' END),
          (CASE WHEN EXISTS (SELECT 1 FROM SalesInvoiceApprovals a CROSS APPLY OPENJSON(a.SnapshotJson) m CROSS APPLY OPENJSON(CASE WHEN m.[type]=5 THEN m.[value] ELSE '{}' END) p WHERE a.TenantId=i.TenantId AND a.SalesInvoiceId=i.Id AND LOWER(m.[key])='metadata' AND LOWER(p.[key])='isksefrequired' AND p.[value]='false') THEN 'ContraryKsefRequirementEvidence' END)
        ) reason(Code)
        WHERE reason.Code IS NOT NULL
        """;

    public static string GuardSql => """
        DECLARE @issues TABLE(TenantId uniqueidentifier, InvoiceId uniqueidentifier, LegacyStatus int, Reason nvarchar(100));
        INSERT INTO @issues
        """ + "\n" + IssuesSql + "\n" + """
        ;
        IF EXISTS (SELECT 1 FROM @issues)
        BEGIN
          DECLARE @details nvarchar(max) = (SELECT STRING_AGG(CAST(CONCAT('tenant=',TenantId,', invoice=',InvoiceId,', status=',LegacyStatus,', reason=',Reason) AS nvarchar(max)), '; ') FROM (SELECT TOP(8) * FROM @issues ORDER BY TenantId,InvoiceId,Reason) x);
          DECLARE @message nvarchar(2048)=LEFT(CONCAT('SalesInvoiceMigrationPreflight: ',(SELECT COUNT(*) FROM @issues),' issue(s). ',@details),2048);
          THROW 51031,@message,1;
        END;
        """;

    public static async Task<IReadOnlyList<LegacySalesInvoiceIssue>> InspectAsync(SqlConnection connection, CancellationToken cancellationToken = default)
    {
        // Caller explicitly selects/opens the database; never load runtime configuration or log connection strings.
        using var command = connection.CreateCommand();
        command.CommandText = IssuesSql.Replace("WITH (TABLOCKX,HOLDLOCK)", "") + " ORDER BY TenantId,InvoiceId,Reason";
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        var result = new List<LegacySalesInvoiceIssue>();
        while (await reader.ReadAsync(cancellationToken)) result.Add(new(reader.GetGuid(0), reader.GetGuid(1), reader.GetInt32(2), reader.GetString(3)));
        return result;
    }
}

public sealed record LegacySalesInvoiceIssue(Guid TenantId, Guid InvoiceId, int LegacyStatus, string Reason);
