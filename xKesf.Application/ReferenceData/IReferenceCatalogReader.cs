using xKsef.Domain.ReferenceData;

namespace xKsef.Application.ReferenceData;

// No publication capability is registered in the application's service container.
public interface IReferenceCatalogReader
{
    Task<ReferenceCatalogPackage?> ReadAsync(CancellationToken cancellationToken = default);
}
