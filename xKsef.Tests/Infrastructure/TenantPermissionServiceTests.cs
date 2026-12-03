using xKsef.Application.Tenants;
using xKsef.Infrastructure.Tenants;
using Microsoft.EntityFrameworkCore;
using xKsef.Infrastructure.Persistence;

namespace xKsef.Tests.Infrastructure;

public sealed class TenantPermissionServiceTests
{
    [Fact]
    public void DatabaseFactsCannotUseDifferentContexts()
    {
        using var membership = new AppDbContext(new DbContextOptionsBuilder<AppDbContext>().UseInMemoryDatabase(Guid.NewGuid().ToString()).Options);
        using var overrides = new AppDbContext(new DbContextOptionsBuilder<AppDbContext>().UseInMemoryDatabase(Guid.NewGuid().ToString()).Options);
        Assert.Throws<InvalidOperationException>(() => new TenantPermissionService(new TenantAccessService(membership), new TenantPermissionOverrideReader(overrides)));
    }
    [Theory]
    [InlineData("Admin", "SalesInvoices.Issue", true)]
    [InlineData("User", "SalesInvoices.Issue", false)]
    [InlineData("Admin", "SalesInvoices.Unapprove", true)]
    [InlineData("User", "SalesInvoices.Unapprove", false)]
    [InlineData("Admin", "InvoiceNumberSeries.Manage", true)]
    [InlineData("User", "InvoiceNumberSeries.Manage", false)]
    [InlineData("Admin", "Unknown", false)]
    public async Task PermissionRequiresExplicitRoleGrantInTheSelectedTenant(string role, string permission, bool expected)
    {
        var tenant = Guid.NewGuid(); var access = new Access(tenant, role); var service = new TenantPermissionService(access, new Overrides());
        Assert.Equal(expected, await service.HasPermissionAsync("user", tenant, permission));
        Assert.False(await service.HasPermissionAsync("user", Guid.NewGuid(), permission));
        Assert.False(await service.HasPermissionAsync("other", tenant, permission));
    }
    private sealed class Overrides : ITenantPermissionOverrideReader
    {
        public Task<IReadOnlyDictionary<string, xKsef.Domain.Tenants.TenantPermissionOverrideValue>> ReadAsync(string userId, Guid tenantId, CancellationToken cancellationToken)
            => Task.FromResult<IReadOnlyDictionary<string, xKsef.Domain.Tenants.TenantPermissionOverrideValue>>(new Dictionary<string, xKsef.Domain.Tenants.TenantPermissionOverrideValue>());
    }
    private sealed class Access(Guid tenant, string role) : ITenantAccessService
    {
        public Task<bool> HasAccessAsync(string userId, Guid tenantId, CancellationToken cancellationToken = default) => throw new InvalidOperationException("Membership alone is not a permission.");
        public Task<IReadOnlyList<string>> GetRolesAsync(string userId, Guid tenantId, CancellationToken cancellationToken = default) => Task.FromResult<IReadOnlyList<string>>(userId == "user" && tenantId == tenant ? [role] : []);
    }
}
