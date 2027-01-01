using System.Text.Json;
using xKsef.Application.Tenants;
using xKsef.Contracts.Tenants;
using xKsef.Domain.Tenants;

namespace xKsef.Tests.Domain;

public sealed class SellerProfileTests
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);
    private static SellerProfilePatch Patch(string data) => JsonSerializer.Deserialize<SellerProfileWriteRequest>("{\"expectedVersion\":null,\"data\":" + data + "}", Json)!.Data;
    [Theory]
    [InlineData(null, true)] [InlineData("a@b", true)] [InlineData("abc", false)] [InlineData("a@", false)] [InlineData("@b", false)] [InlineData("", false)]
    [InlineData(" \ta@b\r\n", true)] [InlineData("a@@b", true)] [InlineData("a@b@", true)] [InlineData("@a@b", true)] [InlineData("\u0001a@b", false)]
    public void FrozenEmailFormatChecksCopyWithoutRewriting(string? value, bool expected) => Assert.Equal(expected, EmailFormatV1.IsValid(value));

    [Fact]
    public void MissingAndNullHaveDifferentEffectsThroughTheActualWireMapper()
    {
        var old = new SellerProfileData { Name = "Old", Eori = "E", Address = new("PL", "A", "B", "ABC"), Contacts = [new("legacy-invalid", "001")] };
        var merged = SellerProfileMapping.Merge(old, Patch("{\"name\":null,\"address\":{\"line1\":null}}"));
        Assert.Null(merged.Name); Assert.Equal("E", merged.Eori); Assert.Null(merged.Address!.Line1); Assert.Equal("ABC", merged.Address.Gln);
        Assert.Equal(old.Contacts, merged.Contacts); merged.Validate(false);
        Assert.Throws<SellerProfileValidationException>(() => SellerProfileMapping.Merge(old, Patch("{\"contacts\":[{\"email\":\"legacy-invalid\"}]}" )).Validate());
        Assert.Empty(SellerProfileMapping.Merge(old, Patch("{\"contacts\":null}")).Contacts);
        Assert.Null(SellerProfileMapping.Merge(old, Patch("{\"address\":null}")).Address);
    }
    [Theory]
    [InlineData("{}")]
    [InlineData("{\"data\":{}}")]
    [InlineData("{\"expectedVersion\":1,\"data\":{}}")]
    [InlineData("{\"expectedVersion\":null,\"data\":null}")]
    [InlineData("{\"expectedVersion\":null,\"data\":{},\"nip\":\"123\"}")]
    [InlineData("{\"expectedVersion\":null,\"data\":{\"nip\":\"123\"}}")]
    [InlineData("{\"expectedVersion\":null,\"data\":{\"name\":\"A\",\"Name\":\"B\"}}")]
    [InlineData("{\"expectedVersion\":null,\"data\":{\"address\":{\"countryCode\":\"PL\",\"nip\":\"123\"}}}")]
    public void WireRejectsAmbiguousAndUnauthorizedInput(string input) => Assert.Throws<JsonException>(() => JsonSerializer.Deserialize<SellerProfileWriteRequest>(input, Json));
    [Fact]
    public void EmptyProfileIsAnExistingAggregateAndNoOpDoesNotChangeAudit()
    {
        var instant = DateTimeOffset.UtcNow; var profile = TenantSellerProfile.Create(Guid.NewGuid(), "actor", instant, new());
        Assert.Null(profile.Data.Name); Assert.Empty(profile.Data.Contacts); Assert.False(profile.Update(new(), "other", instant, false)); Assert.Equal("actor", profile.UpdatedBy);
        Assert.True(profile.Update(new() { Name = "Name" }, "other", instant.AddDays(-1), false)); Assert.True(profile.UpdatedAt > instant);
        Assert.Equal(instant, profile.CreatedAt); Assert.Equal("actor", profile.CreatedBy);
    }
    [Theory]
    [InlineData(512, 256, 13, true)] [InlineData(513, 256, 13, false)] [InlineData(512, 257, 13, false)] [InlineData(512, 256, 14, false)]
    public void SourceFieldLimitsDoNotTruncate(int name, int eori, int gln, bool valid)
    {
        var data = new SellerProfileData { Name = new('N', name), Eori = new('E', eori), Address = new("ZZ", new('A', 512), new('B', 512), new('0', gln)) };
        if (valid) data.Validate(); else Assert.Throws<SellerProfileValidationException>(() => data.Validate());
        Assert.Equal(name, data.Name.Length);
    }
    [Theory]
    [InlineData("PL", true)] [InlineData("pl", false)] [InlineData("P", false)] [InlineData(null, false)]
    public void ExistingAddressRequiresTechnicalCountry(string? country, bool valid)
    {
        var data = new SellerProfileData { Address = new(country!, Gln: "ABC") };
        if (valid) data.Validate(); else Assert.Throws<SellerProfileValidationException>(() => data.Validate());
    }
    [Fact]
    public void OrderedContactsAndFreezeProtectTheWholeAggregate()
    {
        var list = new List<SellerProfileContact> { new("a@b", "001"), new(null, null), new("a@b", "+2") };
        var profile = TenantSellerProfile.Create(Guid.NewGuid(), "actor", DateTimeOffset.UtcNow, new() { Contacts = list }); list.Clear();
        Assert.Equal(3, profile.Data.Contacts.Count); Assert.Equal("001", profile.Data.Contacts[0].Phone);
        var changed = profile.Data with { Contacts = profile.Data.Contacts.Reverse().ToArray() }; Assert.False(profile.Data.SameValues(changed));
        Assert.Throws<SellerProfileValidationException>(() => (profile.Data with { Contacts = [.. profile.Data.Contacts, new(null, null)] }).Validate());
        Assert.Throws<SellerProfileValidationException>(() => SellerProfileMapping.Merge(profile.Data, Patch("{\"contacts\":[null]}")));
    }
    [Fact]
    public void AllOptionalBoundariesPreserveExactTextAndReportIndexedErrors()
    {
        var maximum = new SellerProfileData { Name = new('N', 512), Eori = new('E', 256), Address = new("ZZ", new('A', 512), new('B', 512), "0000000000000"), CorrespondenceAddress = new("PL", new('C', 512), new('D', 512), "ABC"), Contacts = [new("a@" + new string('b', 253), new('1', 16)), new(null, null), new(" a@@b\t", "+001")] };
        maximum.Validate(); Assert.Equal(" a@@b\t", maximum.Contacts[2].Email);
        foreach (var address in new[] { maximum.Address, maximum.CorrespondenceAddress })
            foreach (var bad in new[] { address with { Line1 = new('x', 513) }, address with { Line2 = new('x', 513) }, address with { Gln = new('x', 14) } })
                foreach (var group in new[] { maximum with { Address = bad }, maximum with { CorrespondenceAddress = bad } }) Assert.Throws<SellerProfileValidationException>(() => group.Validate());
        foreach (var text in new string?[] { null, "", "ABC", "0000000000000" }) (maximum with { Address = maximum.Address with { Gln = text }, Name = text, Eori = text }).Validate();
        foreach (var bad in new[] { new SellerProfileContact("a@" + new string('b', 254), null), new(null, new('x', 17)) })
            Assert.Contains(Assert.Throws<SellerProfileValidationException>(() => (maximum with { Contacts = [new(null, null), bad] }).Validate()).Issues, x => x.Path.StartsWith("data.contacts[1]", StringComparison.Ordinal));
        Assert.False(EmailFormatV1.IsValid("a@\uD800")); Assert.True(EmailFormatV1.IsValid("a@😀"));
        var cleared = SellerProfileMapping.Merge(maximum, Patch("{\"name\":null,\"eori\":null,\"address\":null,\"correspondenceAddress\":null,\"contacts\":[]}"));
        Assert.Null(cleared.Name); Assert.Null(cleared.Eori); Assert.Null(cleared.Address); Assert.Null(cleared.CorrespondenceAddress); Assert.Empty(cleared.Contacts);
    }
}
