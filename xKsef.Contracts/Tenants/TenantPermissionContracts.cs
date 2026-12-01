using System.Text.Json.Serialization;

namespace xKsef.Contracts.Tenants;

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record SetTenantPermissionRequest(string Value, string? Version = null);
public sealed record TenantPermissionDto(string Permission, string Override, bool Effective, string? Version);
