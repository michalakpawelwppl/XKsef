using xKsef.Infrastructure.Persistence;

namespace xKsef.Tests.Infrastructure;

public sealed class TenantAuthorizationContractTests
{
    [Theory]
    [InlineData("00000000-0000-0000-0000-000000000001", "xKsef:authorization:00000000000000000000000000000001")]
    [InlineData("ABCDEF01-2345-6789-ABCD-EF0123456789", "xKsef:authorization:abcdef0123456789abcdef0123456789")]
    public void ResourceHasOneCanonicalTenantKey(string tenant, string expected)
        => Assert.Equal(expected, TenantAuthorizationTransactions.Resource(Guid.Parse(tenant)));

    [Fact]
    public void EmptyTenantIsRejected() => Assert.Throws<ArgumentException>(() => TenantAuthorizationTransactions.Resource(Guid.Empty));

    [Fact]
    public void GuidOrderingUsesOrdinalCanonicalFullKeysAndRemovesDuplicates()
    {
        var a = Guid.Parse("00000001-ffff-ffff-ffff-ffffffffffff"); var b = Guid.Parse("80000000-0000-0000-0000-000000000000"); var c = Guid.Parse("ffffffff-0000-0000-0000-000000000000");
        Assert.Equal(new[] { a, b, c }, TenantAuthorizationTransactions.OrderIds([c, b, a, b]));
    }
}
