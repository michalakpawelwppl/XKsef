using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using xKsef.Api.Authorization;
using xKsef.Application.ReferenceData;
using xKsef.Application.Tenants;
using xKsef.Contracts.ReferenceData;
using xKsef.Domain.ReferenceData;
using xKsef.Domain.SalesInvoices;

namespace xKsef.Api.Controllers;

[ApiController, Authorize, ServiceFilter(typeof(TenantAuthorizationFilter))]
[Route("api/vat-settings"), ResponseCache(NoStore = true, Location = ResponseCacheLocation.None), RequestSizeLimit(16000)]
public sealed class VatSettingsController(IVatSettingsService service) : ControllerBase
{
    private Guid Tenant => (Guid)HttpContext.Items["TenantId"]!;
    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;
    [HttpGet] public Task<IActionResult> Read(CancellationToken ct) => Run(() => service.ReadAsync(Tenant, UserId, ct));
    [HttpPut("company")] public Task<IActionResult> Company(VatSettingsWriteRequest request, CancellationToken ct) => Run(() => service.WriteAsync(Tenant, UserId, true, request, ct));
    [HttpPut("user")] public Task<IActionResult> Own(VatSettingsWriteRequest request, CancellationToken ct) => Run(() => service.WriteAsync(Tenant, UserId, false, request, ct));
    private async Task<IActionResult> Run(Func<Task<VatSettingsDto>> action)
    {
        try { return Ok(await action()); }
        catch (TenantPermissionDeniedException e) { var p = new ProblemDetails { Status = 403, Title = "Brak uprawnienia do ustawień VAT." }; p.Extensions["permission"] = e.Permission; p.Extensions["code"] = "PermissionDenied"; return StatusCode(403, p); }
        catch (SalesInvoiceConflictException) { return Problem(statusCode: 409, title: "Ustawienia zmieniły się. Wczytaj je ponownie."); }
        catch (ReferenceCatalogException e) { var p = new ProblemDetails { Status = e.Code == "ReferenceCatalogNotPublished" ? 503 : 400, Title = "Niepoprawne lub niedostępne dane katalogu." }; p.Extensions["code"] = e.Code; return StatusCode(p.Status.Value, p); }
    }
}
