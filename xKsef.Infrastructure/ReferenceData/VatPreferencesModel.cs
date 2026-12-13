using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using xKsef.Domain.Tenants;

namespace xKsef.Infrastructure.ReferenceData;

internal sealed class VatPreferenceRow
{
    public Guid TenantId { get; set; }
    public string UserId { get; set; } = "";
    public string SettingsJson { get; set; } = "";
    public byte[] RowVersion { get; set; } = [];
}
internal sealed class VatPreferenceConfiguration : IEntityTypeConfiguration<VatPreferenceRow>
{
    public void Configure(EntityTypeBuilder<VatPreferenceRow> b)
    {
        b.ToTable("VatPreferences", t => t.HasCheckConstraint("CK_VatPreferences_Json", "ISJSON([SettingsJson])=1"));
        b.HasKey(x => new { x.TenantId, x.UserId }); b.Property(x => x.UserId).HasMaxLength(450);
        b.HasOne<Tenant>().WithMany().HasForeignKey(x => x.TenantId).OnDelete(DeleteBehavior.Restrict);
        b.Property(x => x.RowVersion).IsRowVersion();
    }
}
