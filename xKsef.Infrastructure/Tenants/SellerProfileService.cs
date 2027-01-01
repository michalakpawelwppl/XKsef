using xKsef.Application.Tenants;
using xKsef.Contracts.Tenants;

namespace xKsef.Infrastructure.Tenants;

public sealed class SellerProfileService(SellerProfileRepository repository) : ISellerProfileService, ISellerProfileSourceReader
{
    public Task<SellerProfileDto> ReadAsync(Guid tenant, string actor, CancellationToken ct = default) => repository.ReadAsync(tenant, actor, ct);
    public Task<SellerProfileDto> WriteAsync(Guid tenant, string actor, SellerProfileWriteRequest request, CancellationToken ct = default) => repository.WriteAsync(tenant, actor, request, ct);
    public async Task<SellerProfileSourceDto> ReadSourceAsync(Guid tenant, string actor, CancellationToken ct = default)
    {
        var profile = await repository.ReadAsync(tenant, actor, ct);
        return new(profile.Status, profile.Data, profile.Version, profile.Nip, profile.DataFormatVersion);
    }
}
