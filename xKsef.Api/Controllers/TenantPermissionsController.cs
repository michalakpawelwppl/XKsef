using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using xKsef.Application.Tenants;
using xKsef.Contracts.Tenants;

namespace xKsef.Api.Controllers;

[ApiController, Authorize]
[Route("api/tenants/{tenantId:guid}/users/{userId}/permissions")]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public sealed class TenantPermissionsController(ITenantPermissionAdministrationService service) : ControllerBase
{
    private string Actor => User.FindFirstValue(ClaimTypes.NameIdentifier)!;
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<TenantPermissionDto>>(200)]
    public async Task<IActionResult> Get(Guid tenantId, string userId, CancellationToken cancellationToken)
        => Ok(await service.GetAsync(tenantId, Actor, userId, cancellationToken));
    [HttpPut("{permission}")]
    [ProducesResponseType<TenantPermissionDto>(200)]
    public async Task<IActionResult> Set(Guid tenantId, string userId, string permission, SetTenantPermissionRequest request, CancellationToken cancellationToken)
        => Ok(await service.SetAsync(tenantId, Actor, userId, permission, request, cancellationToken));
}
