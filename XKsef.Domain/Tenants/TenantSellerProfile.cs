namespace xKsef.Domain.Tenants;

public sealed class TenantSellerProfile
{
    public Guid TenantId { get; private set; }
    public SellerProfileData Data { get; private set; } = new();
    public byte[] RowVersion { get; private set; } = [];
    public DateTimeOffset CreatedAt { get; private set; }
    public string CreatedBy { get; private set; } = "";
    public DateTimeOffset UpdatedAt { get; private set; }
    public string UpdatedBy { get; private set; } = "";
    private TenantSellerProfile() { }
    public static TenantSellerProfile Create(Guid tenant, string actor, DateTimeOffset at, SellerProfileData data)
    {
        if (tenant == Guid.Empty || string.IsNullOrWhiteSpace(actor) || actor.Length > 450) throw new ArgumentException("Tenant and actor are required.");
        data.Validate();
        return new() { TenantId = tenant, Data = data.Freeze(), CreatedAt = at.ToUniversalTime(), UpdatedAt = at.ToUniversalTime(), CreatedBy = actor, UpdatedBy = actor };
    }
    public bool Update(SellerProfileData data, string actor, DateTimeOffset at, bool contactsPresent)
    {
        if (string.IsNullOrWhiteSpace(actor) || actor.Length > 450) throw new ArgumentException("Actor is required.");
        data.Validate(contactsPresent);
        if (Data.SameValues(data)) return false;
        Data = data.Freeze(); UpdatedBy = actor;
        UpdatedAt = at.ToUniversalTime() > UpdatedAt ? at.ToUniversalTime() : UpdatedAt.AddTicks(1);
        return true;
    }
}
