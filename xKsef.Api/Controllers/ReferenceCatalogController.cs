using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using xKsef.Api.Authorization;
using xKsef.Application.ReferenceData;
using xKsef.Application.Tenants;

namespace xKsef.Api.Controllers;

[ApiController, Authorize, ServiceFilter(typeof(TenantAuthorizationFilter))]
[Route("api/reference-data"), ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public sealed class ReferenceCatalogController(ReferenceCatalogReadService service) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Read(CancellationToken ct)
    {
        try
        {
            var result = await service.ReadAsync((Guid)HttpContext.Items["TenantId"]!, User.FindFirstValue(ClaimTypes.NameIdentifier)!, ct);
            return result is null ? Problem(statusCode: 503, title: "Reference data has not been published.") : Ok(result);
        }
        catch (TenantPermissionDeniedException denied)
        {
            var problem = new ProblemDetails { Status = 403, Title = "Reference data access denied." };
            problem.Extensions["permission"] = denied.Permission; problem.Extensions["code"] = "PermissionDenied"; return StatusCode(403, problem);
        }
    }
}
