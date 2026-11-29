using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using xKsef.Domain.SalesInvoices;
using xKsef.Infrastructure.Persistence;

namespace xKsef.Tests.Infrastructure;

public sealed class SalesInvoiceStateModelTests
{
    [Fact]
    public void IndependentStateAndOperationFactsArePersistedWithoutLegacyStatusConversion()
    {
        using var db = new AppDbContextFactory().CreateDbContext([]);
        var model = db.GetService<IDesignTimeModel>().Model;
        var invoice = model.FindEntityType(typeof(SalesInvoice))!;
        Assert.Null(invoice.FindProperty("Status"));
        foreach (var name in new[] { "DocumentStatus", "KsefStatus", "InvoiceIssueMode", "IsKsefRequired", "CurrentApprovalId", "ActiveOperationId", "PendingNumberReservationId", "PendingInvoiceNumber", "SubmissionMode", "HasUncertainOutcome", "ResumeKsefStatus", "ActionReasons" })
            Assert.NotNull(invoice.FindProperty(name));
        Assert.True(invoice.FindProperty("KsefStatus")!.IsNullable); Assert.True(invoice.FindProperty("InvoiceIssueMode")!.IsNullable);
        Assert.Contains(invoice.GetForeignKeys(), x => x.Properties.Select(p => p.Name).SequenceEqual(new[] { "TenantId", "Id", "PendingNumberReservationId" }));
        Assert.Contains(invoice.GetCheckConstraints(), x => x.Name == "CK_SalesInvoices_StateMatrix" && x.Sql.Contains("[KsefStatus] IS NOT NULL", StringComparison.Ordinal));
        Assert.Contains(invoice.GetCheckConstraints(), x => x.Name == "CK_SalesInvoices_AcceptedNumber");
        var approval = model.FindEntityType(typeof(SalesInvoiceApproval))!;
        Assert.DoesNotContain(approval.GetIndexes(), x => x.IsUnique && x.Properties.Select(p => p.Name).SequenceEqual(new[] { "TenantId", "SalesInvoiceId" }));
        Assert.Contains(approval.GetIndexes(), x => x.IsUnique && x.Properties.Select(p => p.Name).SequenceEqual(new[] { "TenantId", "SalesInvoiceId", "ApprovedRevision" }));
        Assert.True(db.Database.HasPendingModelChanges()); // Required 3C migration has deliberately not been created.
        Assert.Equal(System.Data.ConnectionState.Closed, db.Database.GetDbConnection().State);
    }

    [Fact]
    public void DraftSelectionUsesNewStatusColumnAndTenantPredicateWithoutOpeningConnection()
    {
        using var db = new AppDbContextFactory().CreateDbContext([]);
        var tenant = Guid.NewGuid();
        var sql = db.SalesInvoices.Where(x => x.TenantId == tenant && x.DocumentStatus == DocumentStatus.Draft).ToQueryString();
        Assert.Contains("[DocumentStatus]", sql); Assert.Contains("[TenantId]", sql); Assert.DoesNotContain("[Status]", sql);
        Assert.Equal(System.Data.ConnectionState.Closed, db.Database.GetDbConnection().State);
    }
}
