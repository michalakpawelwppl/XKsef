using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using xKsef.Domain.Tenants;

namespace xKsef.Infrastructure.Persistence.Configurations;

public sealed class TenantPermissionOverrideConfiguration : IEntityTypeConfiguration<TenantPermissionOverride>
{
    public void Configure(EntityTypeBuilder<TenantPermissionOverride> builder)
    {
        builder.ToTable("TenantPermissionOverrides", t => t.HasCheckConstraint("CK_TenantPermissionOverrides_Value", "[Value] IN (0,1,2)"));
        builder.HasKey(x => new { x.UserId, x.TenantId, x.Permission }).IsClustered(false);
        builder.Property(x => x.UserId).HasMaxLength(450);
        builder.Property(x => x.Permission).HasMaxLength(100);
        builder.Property(x => x.UpdatedBy).HasMaxLength(450).IsRequired();
        builder.Property(x => x.RowVersion).IsRowVersion();
        builder.HasOne<UserTenant>().WithMany().HasForeignKey(x => new { x.UserId, x.TenantId }).OnDelete(DeleteBehavior.Cascade);
    }
}
