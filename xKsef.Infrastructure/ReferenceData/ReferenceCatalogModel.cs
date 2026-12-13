using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace xKsef.Infrastructure.ReferenceData;

internal sealed class ReferencePublication
{
    public long Sequence { get; set; }
    public string Version { get; set; } = "";
    public string Hash { get; set; } = "";
    public string ManifestJson { get; set; } = "";
}
internal sealed class ReferenceCatalogHead
{
    public int Id { get; set; }
    public long? PublishedSequence { get; set; }
}
internal sealed class ReferenceVatRow { public long Publication { get; set; } public string Id { get; set; } = ""; public string DefinitionJson { get; set; } = ""; }
internal sealed class ReferenceExemptionRow { public long Publication { get; set; } public string Id { get; set; } = ""; public string DefinitionJson { get; set; } = ""; }
internal sealed class ReferenceCurrencyRow { public long Publication { get; set; } public string Id { get; set; } = ""; public string DefinitionJson { get; set; } = ""; }

internal sealed class ReferencePublicationConfiguration : IEntityTypeConfiguration<ReferencePublication>
{
    public void Configure(EntityTypeBuilder<ReferencePublication> b)
    {
        b.ToTable("ReferencePublications"); b.HasKey(x => x.Sequence); b.Property(x => x.Sequence).ValueGeneratedNever();
        b.Property(x => x.Version).HasMaxLength(64).IsRequired(); b.HasIndex(x => x.Version).IsUnique();
        b.Property(x => x.Hash).HasMaxLength(64).IsRequired(); b.Property(x => x.ManifestJson).IsRequired();
    }
}
internal sealed class ReferenceCatalogHeadConfiguration : IEntityTypeConfiguration<ReferenceCatalogHead>
{
    public void Configure(EntityTypeBuilder<ReferenceCatalogHead> b)
    {
        b.ToTable("ReferenceCatalogHead"); b.HasKey(x => x.Id); b.Property(x => x.Id).ValueGeneratedNever();
        b.HasOne<ReferencePublication>().WithMany().HasForeignKey(x => x.PublishedSequence).OnDelete(DeleteBehavior.NoAction);
        b.HasData(new ReferenceCatalogHead { Id = 1 });
    }
}
internal static class ReferenceRowConfiguration
{
    public static void Configure<T>(EntityTypeBuilder<T> b, string table) where T : class
    {
        b.ToTable(table); b.HasKey("Publication", "Id"); b.Property<long>("Publication").ValueGeneratedNever();
        b.Property<string>("Id").HasMaxLength(80).IsRequired(); b.Property<string>("DefinitionJson").IsRequired();
        b.HasOne<ReferencePublication>().WithMany().HasForeignKey("Publication").OnDelete(DeleteBehavior.NoAction);
    }
}
internal sealed class ReferenceVatConfiguration : IEntityTypeConfiguration<ReferenceVatRow> { public void Configure(EntityTypeBuilder<ReferenceVatRow> b) => ReferenceRowConfiguration.Configure(b, "ReferenceVatRates"); }
internal sealed class ReferenceExemptionConfiguration : IEntityTypeConfiguration<ReferenceExemptionRow> { public void Configure(EntityTypeBuilder<ReferenceExemptionRow> b) => ReferenceRowConfiguration.Configure(b, "ReferenceExemptionBases"); }
internal sealed class ReferenceCurrencyConfiguration : IEntityTypeConfiguration<ReferenceCurrencyRow> { public void Configure(EntityTypeBuilder<ReferenceCurrencyRow> b) => ReferenceRowConfiguration.Configure(b, "ReferenceCurrencies"); }
