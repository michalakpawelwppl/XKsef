using System.Text;
using System.Text.RegularExpressions;
using System.Xml;

namespace xKsef.Domain.Tenants;

public sealed record SellerProfileAddress(string CountryCode, string? Line1 = null, string? Line2 = null, string? Gln = null);
public sealed record SellerProfileContact(string? Email, string? Phone);
public sealed record SellerProfileIssue(string Path, string Code, string Message);
public sealed class SellerProfileValidationException(IReadOnlyList<SellerProfileIssue> issues) : Exception("Niepoprawne dane profilu sprzedawcy.")
{
    public IReadOnlyList<SellerProfileIssue> Issues { get; } = issues;
}
public sealed class SellerProfileConflictException(string code) : Exception("Profil sprzedawcy zmienił się lub jest chwilowo niedostępny.")
{
    public string Code { get; } = code;
}

/// <summary>Frozen TAdresEmail rule, version 1. Validation never rewrites the supplied value.</summary>
public static class EmailFormatV1
{
    public static bool IsValid(string? value)
    {
        if (value is null) return true;
        if (value.Length > 255) return false;
        try { XmlConvert.VerifyXmlChars(value); } catch (XmlException) { return false; }
        var view = new StringBuilder();
        var pendingSpace = false;
        foreach (var c in value)
        {
            if (c is ' ' or '\t' or '\r' or '\n') { if (view.Length != 0) pendingSpace = true; continue; }
            if (pendingSpace) view.Append(' ');
            view.Append(c); pendingSpace = false;
        }
        // The frozen XSD pattern is (.)+@(.)+, not an RFC mailbox or a single-@ constraint.
        var text = view.ToString();
        return text.Length is >= 3 and <= 255 && text.IndexOf('@', 1, text.Length - 2) >= 1;
    }
}

public sealed record SellerProfileData
{
    public int Version { get; init; } = 1;
    public string? Name { get; init; }
    public SellerProfileAddress? Address { get; init; }
    public SellerProfileAddress? CorrespondenceAddress { get; init; }
    public IReadOnlyList<SellerProfileContact> Contacts { get; init; } = [];
    public string? Eori { get; init; }

    public SellerProfileData Freeze() => this with { Contacts = Array.AsReadOnly(Contacts.ToArray()) };
    public bool SameValues(SellerProfileData other) => Version == other.Version && Name == other.Name && Address == other.Address
        && CorrespondenceAddress == other.CorrespondenceAddress && Eori == other.Eori && Contacts.SequenceEqual(other.Contacts);
    public void Validate(bool validateContactFormat = true)
    {
        var issues = new List<SellerProfileIssue>();
        void Invalid(string path, string code = "InvalidSellerProfile") => issues.Add(new("data." + path, code, "Niepoprawna wartość lub przekroczony limit pola."));
        void Length(string? value, int limit, string path) { if (value?.Length > limit) Invalid(path); }
        void AddressFields(SellerProfileAddress? address, string path)
        {
            if (address is null) return;
            if (address.CountryCode is not { Length: 2 } country || country.Any(c => c is < 'A' or > 'Z')) Invalid(path + ".countryCode");
            Length(address.Line1, 512, path + ".line1"); Length(address.Line2, 512, path + ".line2"); Length(address.Gln, 13, path + ".gln");
        }
        if (Version != 1) Invalid("version");
        Length(Name, 512, "name"); Length(Eori, 256, "eori");
        AddressFields(Address, "address"); AddressFields(CorrespondenceAddress, "correspondenceAddress");
        if (Contacts is null || Contacts.Count > 3) Invalid("contacts");
        if (Contacts is not null)
            for (var i = 0; i < Contacts.Count; i++)
            {
                var contact = Contacts[i];
                if (contact is null) { Invalid($"contacts[{i}]"); continue; }
                Length(contact.Email, 255, $"contacts[{i}].email"); Length(contact.Phone, 16, $"contacts[{i}].phone");
                if (validateContactFormat && !EmailFormatV1.IsValid(contact.Email)) Invalid($"contacts[{i}].email", "InvalidEmailFormat");
            }
        if (issues.Count != 0) throw new SellerProfileValidationException(issues);
    }
}
