using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using xKsef.Domain.SalesInvoices.History;
using xKsef.Domain.Tenants;

namespace xKsef.Infrastructure.Persistence.Configurations;

internal sealed class SalesInvoiceIdentityConfiguration : IEntityTypeConfiguration<SalesInvoiceIdentity>
{
    public void Configure(EntityTypeBuilder<SalesInvoiceIdentity> b)
    {
        b.ToTable("SalesInvoiceIdentities"); b.HasKey(x => new { x.TenantId, x.InvoiceId });
        b.Property(x => x.InvoiceId).ValueGeneratedNever();
        b.HasOne<Tenant>().WithMany().HasForeignKey(x => x.TenantId).OnDelete(DeleteBehavior.Restrict);
    }
}
internal sealed class SalesInvoiceHistorySnapshotConfiguration : IEntityTypeConfiguration<SalesInvoiceHistorySnapshot>
{
    public void Configure(EntityTypeBuilder<SalesInvoiceHistorySnapshot> b)
    {
        b.ToTable("SalesInvoiceHistorySnapshots", t => t.HasCheckConstraint("CK_SalesInvoiceHistorySnapshots_Format", "(([FormatVersion]=1 AND JSON_VALUE([Json],'$.Version')='1') OR ([FormatVersion]=2 AND JSON_VALUE([Json],'$.Version')='2')) AND ISJSON([Json])=1 AND JSON_VALUE([Json],'$.Version') IS NOT NULL AND TRY_CONVERT(uniqueidentifier,JSON_VALUE([Json],'$.TenantId')) IS NOT NULL AND TRY_CONVERT(uniqueidentifier,JSON_VALUE([Json],'$.TenantId'))=[TenantId] AND TRY_CONVERT(uniqueidentifier,JSON_VALUE([Json],'$.InvoiceId')) IS NOT NULL AND TRY_CONVERT(uniqueidentifier,JSON_VALUE([Json],'$.InvoiceId'))=[InvoiceId]"));
        b.HasKey(x => x.Id); b.Property(x => x.Id).ValueGeneratedNever(); b.HasAlternateKey(x => new { x.TenantId, x.InvoiceId, x.Id });
        b.HasOne<SalesInvoiceIdentity>().WithMany().HasForeignKey(x => new { x.TenantId, x.InvoiceId }).OnDelete(DeleteBehavior.Restrict);
        b.Property(x => x.Json).IsRequired();
    }
}
internal sealed class SalesInvoiceBusinessEventConfiguration : IEntityTypeConfiguration<SalesInvoiceBusinessEvent>
{
    public void Configure(EntityTypeBuilder<SalesInvoiceBusinessEvent> b)
    {
        b.ToTable("SalesInvoiceBusinessEvents", t =>
        {
            t.HasCheckConstraint("CK_SalesInvoiceBusinessEvents_Kind", "[Kind] BETWEEN 0 AND 7 AND [Revision]>0");
            t.HasCheckConstraint("CK_SalesInvoiceBusinessEvents_Actor", "([ActorIsSystem]=1 AND [ActorUserId] IS NULL) OR ([ActorIsSystem]=0 AND [ActorUserId] IS NOT NULL)");
        });
        b.HasKey(x => x.Id); b.Property(x => x.Id).ValueGeneratedNever();
        b.HasOne<SalesInvoiceIdentity>().WithMany().HasForeignKey(x => new { x.TenantId, x.InvoiceId }).OnDelete(DeleteBehavior.Restrict);
        b.HasOne<SalesInvoiceHistorySnapshot>().WithMany().HasForeignKey(x => new { x.TenantId, x.InvoiceId, x.BeforeSnapshotId }).HasPrincipalKey(x => new { x.TenantId, x.InvoiceId, x.Id }).OnDelete(DeleteBehavior.Restrict);
        b.HasOne<SalesInvoiceHistorySnapshot>().WithMany().HasForeignKey(x => new { x.TenantId, x.InvoiceId, x.AfterSnapshotId }).HasPrincipalKey(x => new { x.TenantId, x.InvoiceId, x.Id }).OnDelete(DeleteBehavior.Restrict);
        b.HasIndex(x => new { x.TenantId, x.InvoiceId, x.OccurredAt, x.Id });
        b.HasIndex(x => new { x.TenantId, x.InvoiceId, x.Revision, x.Kind }).IsUnique();
        b.Property(x => x.ActorUserId).HasMaxLength(450); b.Property(x => x.ActorDisplayName).HasMaxLength(450).IsRequired();
        b.Property(x => x.InitiatorUserId).HasMaxLength(450); b.Property(x => x.InitiatorDisplayName).HasMaxLength(450);
        b.Property(x => x.OccurredAt).HasColumnType("datetimeoffset");
    }
}
