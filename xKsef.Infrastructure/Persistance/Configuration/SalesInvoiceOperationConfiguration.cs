using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using xKsef.Domain.SalesInvoices.History;
using xKsef.Domain.SalesInvoices.Operations;
using xKsef.Domain.Tenants;
using xKsef.Domain.InvoiceNumberSeries;

namespace xKsef.Infrastructure.Persistence.Configuration;

public sealed class SalesInvoiceOperationConfiguration : IEntityTypeConfiguration<SalesInvoiceOperation>
{
    public void Configure(EntityTypeBuilder<SalesInvoiceOperation> builder)
    {
        builder.ToTable("SalesInvoiceOperations", table =>
        {
            table.HasCheckConstraint("CK_SalesInvoiceOperations_Kind", "[Kind] BETWEEN 0 AND 3");
            table.HasCheckConstraint("CK_SalesInvoiceOperations_ResultKsefStatus", "[ResultKsefStatus] IS NULL OR [ResultKsefStatus] BETWEEN 0 AND 5");
            table.HasCheckConstraint("CK_SalesInvoiceOperations_ResultIssueMode", "[ResultIssueMode] IS NULL OR [ResultIssueMode] BETWEEN 0 AND 5");
            table.HasCheckConstraint("CK_SalesInvoiceOperations_Status", "([Status]=0 AND [CompletedAt] IS NULL) OR ([Status] IN (1,2) AND [CompletedAt] IS NOT NULL AND [CompletedAt]>=[CreatedAt])");
            table.HasCheckConstraint("CK_SalesInvoiceOperations_Result", "([ResultInvoiceId] IS NULL AND [ResultRevision] IS NULL AND [ResultVersion] IS NULL AND [ResultDocumentStatus] IS NULL AND [ResultKsefStatus] IS NULL AND [ResultIssueMode] IS NULL AND [ResultInvoiceNumber] IS NULL AND [ResultKsefNumber] IS NULL) OR ([ResultInvoiceId] IS NOT NULL AND [ResultInvoiceId]=[InvoiceId] AND [ResultRevision] IS NOT NULL AND [ResultRevision]>0 AND [ResultVersion] IS NOT NULL AND [ResultDocumentStatus] IS NOT NULL AND [ResultDocumentStatus] BETWEEN 0 AND 3)");
            table.HasCheckConstraint("CK_SalesInvoiceOperations_CompletedResult", "[Status]<>1 OR [ResultInvoiceId] IS NOT NULL");
        });
        builder.HasKey(x => new { x.TenantId, x.OperationId });
        builder.Property(x => x.InitiatorId).HasMaxLength(450).IsRequired(); builder.Property(x => x.InitiatorName).HasMaxLength(450).IsRequired();
        builder.Property(x => x.HashVersion).HasMaxLength(40).IsRequired(); builder.Property(x => x.InputHash).HasColumnType("binary(32)").IsRequired();
        builder.Property(x => x.ResultCode).HasMaxLength(80).IsRequired(); builder.Property(x => x.ResultVersion).HasColumnType("binary(8)");
        builder.Property(x => x.ResultInvoiceNumber).HasMaxLength(256); builder.Property(x => x.ResultKsefNumber).HasMaxLength(128);
        builder.Property(x => x.RowVersion).IsRowVersion();
        builder.HasOne<SalesInvoiceIdentity>().WithMany().HasForeignKey(x => new { x.TenantId, InvoiceId = x.ResultInvoiceId }).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Tenant>().WithMany().HasForeignKey(x => x.TenantId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<InvoiceNumberReservation>().WithMany().HasForeignKey(x => new { x.TenantId, x.InvoiceId, Id = x.ReservationId }).HasPrincipalKey(x => new { x.TenantId, x.InvoiceId, x.Id }).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(x => new { x.TenantId, x.InvoiceId, x.CreatedAt });
        // InvoiceId is a requested technical identity and can also refer to a rejected create, before an invoice exists.
        // ResultInvoiceId is a verified tenant FK to a permanent identity and survives Draft deletion.
    }
}
