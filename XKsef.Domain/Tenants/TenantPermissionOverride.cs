namespace xKsef.Domain.Tenants;

public enum TenantPermissionOverrideValue { Inherit = 0, Allow = 1, Deny = 2 }

public sealed class TenantPermissionOverride
{
    public Guid TenantId { get; set; }
    public string UserId { get; set; } = "";
    public string Permission { get; set; } = "";
    public TenantPermissionOverrideValue Value { get; set; }
    public string UpdatedBy { get; set; } = "";
    public DateTimeOffset UpdatedAt { get; set; }
    public byte[] RowVersion { get; set; } = [];
}
