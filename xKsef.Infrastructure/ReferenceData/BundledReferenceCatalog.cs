using xKsef.Domain.ReferenceData;

namespace xKsef.Infrastructure.ReferenceData;

public static class BundledReferenceCatalog
{
    public static ReferenceCatalogPackage Read()
    {
        using var stream = typeof(BundledReferenceCatalog).Assembly.GetManifestResourceStream("xKsef.ReferenceData.2026-12-12.json") ?? throw new InvalidOperationException("Missing reference data bundle.");
        using var reader = new StreamReader(stream);
        var package = ReferenceCatalogPackage.Read(reader.ReadToEnd()); package.Validate(); return package;
    }
}
