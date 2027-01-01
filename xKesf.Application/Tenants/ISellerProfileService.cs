using xKsef.Contracts.Tenants;
using xKsef.Domain.Tenants;

namespace xKsef.Application.Tenants;

public interface ISellerProfileService
{
    Task<SellerProfileDto> ReadAsync(Guid tenant, string actor, CancellationToken ct = default);
    Task<SellerProfileDto> WriteAsync(Guid tenant, string actor, SellerProfileWriteRequest request, CancellationToken ct = default);
}
public interface ISellerProfileSourceReader
{
    Task<SellerProfileSourceDto> ReadSourceAsync(Guid tenant, string actor, CancellationToken ct = default);
}
public static class SellerProfileMapping
{
    public static SellerProfileData Merge(SellerProfileData previous, SellerProfilePatch patch)
    {
        static SellerProfileAddress? Address(SellerProfileAddress? old, SellerProfileOptional<SellerProfileAddressPatch> input)
        {
            if (!input.IsPresent) return old;
            if (input.Value is not { } p) return null;
            return new(p.CountryCode.IsPresent ? p.CountryCode.Value! : old?.CountryCode!, p.Line1.IsPresent ? p.Line1.Value : old?.Line1,
                p.Line2.IsPresent ? p.Line2.Value : old?.Line2, p.Gln.IsPresent ? p.Gln.Value : old?.Gln);
        }
        if (patch.Contacts.IsPresent && patch.Contacts.Value?.Any(x => x is null) == true)
            throw new SellerProfileValidationException([new("data.contacts", "InvalidSellerProfile", "Kontakt nie może być null.")]);
        return previous with { Name = patch.Name.IsPresent ? patch.Name.Value : previous.Name, Eori = patch.Eori.IsPresent ? patch.Eori.Value : previous.Eori,
            Address = Address(previous.Address, patch.Address), CorrespondenceAddress = Address(previous.CorrespondenceAddress, patch.CorrespondenceAddress),
            Contacts = patch.Contacts.IsPresent ? patch.Contacts.Value?.Select(x => new SellerProfileContact(x.Email, x.Phone)).ToArray() ?? [] : previous.Contacts };
    }
    public static SellerProfileDataDto Dto(SellerProfileData data)
    {
        static SellerProfileAddressDto? Address(SellerProfileAddress? a) => a is null ? null : new(a.CountryCode, a.Line1, a.Line2, a.Gln);
        return new(data.Name, Address(data.Address), Address(data.CorrespondenceAddress), data.Contacts.Select(x => new SellerProfileContactDto(x.Email, x.Phone)).ToArray(), data.Eori);
    }
}
