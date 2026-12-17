using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using xKsef.Api.Authorization;
using xKsef.Application.Products;
using xKsef.Application.Tenants;
using xKsef.Contracts.Products;
using xKsef.Domain.Products;
using xKsef.Domain.ReferenceData;
namespace xKsef.Api.Controllers;
[ApiController, Authorize, ServiceFilter(typeof(TenantAuthorizationFilter))]
[Route("api/products"), ResponseCache(NoStore=true,Location=ResponseCacheLocation.None), RequestSizeLimit(256000)]
public sealed class ProductsController(IProductService service) : ControllerBase
{
    private Guid Tenant => (Guid)HttpContext.Items["TenantId"]!;
    private string Actor => User.FindFirstValue(ClaimTypes.NameIdentifier)!;
    [HttpGet] public Task<IActionResult> List([FromQuery] ProductQuery query,CancellationToken ct) => Run(async()=>await service.ListAsync(Tenant,Actor,query,ct));
    [HttpGet("form-options")] public Task<IActionResult> Options(CancellationToken ct) => Run(async()=>await service.OptionsAsync(Tenant,Actor,ct));
    [HttpGet("{id:guid}")] public Task<IActionResult> Get(Guid id,CancellationToken ct) => Run(async()=>await service.GetAsync(Tenant,Actor,id,ct));
    [HttpPost] public Task<IActionResult> Create(ProductWriteRequest request,CancellationToken ct) => Run(async()=>await service.WriteAsync(Tenant,Actor,request,true,ct),true);
    [HttpPut("{id:guid}")] public Task<IActionResult> Update(Guid id,ProductWriteRequest request,CancellationToken ct) => id!=request.ProductId ? Task.FromResult<IActionResult>(BadRequest()) : Run(async()=>await service.WriteAsync(Tenant,Actor,request,false,ct));
    [HttpPut("{id:guid}/active-status")] public Task<IActionResult> Active(Guid id,ProductActiveRequest request,CancellationToken ct) => Run(async()=>await service.ActiveAsync(Tenant,Actor,id,request,ct));
    private async Task<IActionResult> Run(Func<Task<object>> action,bool create=false)
    {
        try { var result=await action(); return create && result is ProductResult { Replayed:false } ? StatusCode(201,result) : Ok(result); }
        catch(TenantPermissionDeniedException e) { var p=new ProblemDetails{Status=403,Title="Brak uprawnienia do katalogu."}; p.Extensions["permission"]=e.Permission; return StatusCode(403,p); }
        catch(xKsef.Application.SalesInvoices.Operations.SalesInvoiceOperationConflictException) { return Problem(statusCode:409,title:"ConcurrencyConflict"); }
        catch(Microsoft.EntityFrameworkCore.DbUpdateConcurrencyException) { return Problem(statusCode:409,title:"ProductVersionConflict"); }
        catch(Exception e) when(!HttpContext.RequestAborted.IsCancellationRequested && IsSqlLockConflict(e)) { var p=new ProblemDetails{Status=409,Title="ConcurrencyConflict"};p.Extensions["code"]="ConcurrencyConflict";return StatusCode(409,p); }
        catch(KeyNotFoundException) { return NotFound(); }
        catch(ProductException e) { var p=new ProblemDetails{Status=e.Conflict?409:400,Title="Nie można zapisać danych katalogu."}; p.Extensions["code"]=e.Code; p.Extensions["field"]=e.Field; return StatusCode(p.Status.Value,p); }
        catch(ReferenceCatalogException e) { var p=new ProblemDetails{Status=e.Code=="ReferenceCatalogNotPublished"?503:400,Title="Niedostępne dane referencyjne."}; p.Extensions["code"]=e.Code; return StatusCode(p.Status.Value,p); }
    }
    private static bool IsSqlLockConflict(Exception exception)
    {
        for(Exception? cause=exception;cause is not null;cause=cause.InnerException)
            if(cause is Microsoft.Data.SqlClient.SqlException { Number:1205 or 1222 }) return true;
        return false;
    }
}
