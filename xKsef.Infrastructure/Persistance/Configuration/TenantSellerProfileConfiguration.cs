using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using xKsef.Domain.Tenants;

namespace xKsef.Infrastructure.Persistence.Configurations;

public sealed class TenantSellerProfileConfiguration : IEntityTypeConfiguration<TenantSellerProfile>
{
    public void Configure(EntityTypeBuilder<TenantSellerProfile> b)
    {
        b.ToTable("TenantSellerProfiles", t =>
        {
            t.HasCheckConstraint("CK_TenantSellerProfiles_Data", "CASE WHEN ISJSON([Data])=1 THEN CASE WHEN LEFT(LTRIM([Data]),1)='{' AND JSON_VALUE([Data],'$.Version')='1' AND JSON_VALUE([Data],'$.Version') IS NOT NULL THEN 1 ELSE 0 END ELSE 0 END=1");
            t.HasCheckConstraint("CK_TenantSellerProfiles_Audit", "[UpdatedAt]>=[CreatedAt] AND LEN([CreatedBy])>0 AND LEN([UpdatedBy])>0 AND [TenantId]<>'00000000-0000-0000-0000-000000000000'");
        });
        b.HasKey(x => x.TenantId); b.Property(x => x.TenantId).ValueGeneratedNever();
        b.HasOne<Tenant>().WithMany().HasForeignKey(x => x.TenantId).OnDelete(DeleteBehavior.Restrict);
        b.Property(x => x.Data).HasColumnType("nvarchar(max)").IsRequired().HasConversion(x => Write(x), x => Read(x))
            .Metadata.SetValueComparer(new ValueComparer<SellerProfileData>((a, c) => Write(a) == Write(c), x => Write(x).GetHashCode(), x => Read(Write(x))));
        b.Property(x => x.RowVersion).IsRowVersion();
        b.Property(x => x.CreatedBy).HasMaxLength(450).IsRequired(); b.Property(x => x.UpdatedBy).HasMaxLength(450).IsRequired();
    }
    private static string Write(SellerProfileData? data) => JsonSerializer.Serialize(data);
    private static SellerProfileData Read(string json)
    {
        var data = JsonSerializer.Deserialize<SellerProfileData>(json) ?? throw new JsonException("Missing seller profile data.");
        data.Validate(false); return data.Freeze();
    }
}
