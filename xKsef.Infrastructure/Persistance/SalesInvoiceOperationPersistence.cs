using Microsoft.EntityFrameworkCore;
using xKsef.Domain.SalesInvoices.Operations;

namespace xKsef.Infrastructure.Persistence;

public sealed partial class AppDbContext
{
    internal (Guid Tenant, Guid Invoice, Guid Operation)? LocalSalesInvoiceOperation { get; set; }
    private void GuardSalesInvoiceOperations()
    {
        ChangeTracker.DetectChanges();
        foreach (var entry in ChangeTracker.Entries<SalesInvoiceOperation>())
        {
            if (entry.State == EntityState.Deleted) throw new InvalidOperationException("Nie wolno usuwać rejestru operacji.");
            if (entry.State != EntityState.Modified) continue;
            var allowed = new[] { "Status", "CompletedAt", "ResultCode", "ResultInvoiceId", "ReservationId", "ResultRevision", "ResultVersion", "ResultDocumentStatus", "ResultKsefStatus", "ResultIssueMode", "ResultInvoiceNumber", "ResultKsefNumber" };
            if (entry.Property(x => x.Status).OriginalValue != SalesInvoiceOperationStatus.InProgress || entry.Properties.Any(x => x.IsModified && !allowed.Contains(x.Metadata.Name)))
                throw new InvalidOperationException("Tożsamość, wejście i zakończony wynik operacji są niezmienne.");
        }
    }
}
