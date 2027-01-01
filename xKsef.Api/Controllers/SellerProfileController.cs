using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using KestrelServerOptions = Microsoft.AspNetCore.Server.Kestrel.Core.KestrelServerOptions;
using xKsef.Api.Authorization;
using xKsef.Application.Tenants;
using xKsef.Contracts.Tenants;

namespace xKsef.Api.Controllers;

[ApiController, Authorize, ServiceFilter(typeof(TenantAuthorizationFilter))]
[Route("api/tenant/seller-profile"), ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
[RequestSizeLimit(SellerProfileBodyLimitAttribute.PayloadLimit), SellerProfileBodyLimit]
public sealed class SellerProfileController(ISellerProfileService service) : ControllerBase
{
    private Guid Tenant => (Guid)HttpContext.Items["TenantId"]!;
    private string Actor => User.FindFirstValue(ClaimTypes.NameIdentifier)!;
    [HttpGet] public async Task<ActionResult<SellerProfileDto>> Read(CancellationToken ct) => Ok(await service.ReadAsync(Tenant, Actor, ct));
    [HttpPut, RequestSizeLimit(SellerProfileBodyLimitAttribute.TransportLimit)] public async Task<ActionResult<SellerProfileDto>> Write(SellerProfileWriteRequest request, CancellationToken ct) => Ok(await service.WriteAsync(Tenant, Actor, request, ct));
}

// Bound the whole envelope before model binding, including a chunked body without Content-Length.
public sealed class SellerProfileBodyLimitAttribute : Attribute, IAsyncResourceFilter, IOrderedFilter
{
    // Bound payload before global resource filters (CSRF can read form bodies).
    // Authorization filters, including the native transport limit, still run first.
    public int Order => int.MinValue;
    public const int PayloadLimit = 32000;
    // Kestrel counts HTTP/1 chunk prefixes/suffixes as well as payload. A one-byte chunk
    // with an eight-digit size prefix costs at most 13 bytes; the terminal chunk costs 12.
    // Keep a finite wire budget (also bounding extensions) and the separate strict JSON cap.
    public const long TransportLimit = 13L * (PayloadLimit + 1) + 12;
    public async Task OnResourceExecutionAsync(ResourceExecutingContext context, ResourceExecutionDelegate next)
    {
        var request = context.HttpContext.Request;
        if (HttpMethods.IsPut(request.Method))
        {
            try
            {
                if (request.ContentLength > PayloadLimit) { context.Result = TooLarge(context.HttpContext); return; }
                request.EnableBuffering(bufferThreshold: PayloadLimit + 1, bufferLimit: PayloadLimit + 1);
                var buffer = new byte[4096]; var count = 0;
                while (true)
                {
                    var read = await request.Body.ReadAsync(buffer.AsMemory(0, Math.Min(buffer.Length, PayloadLimit + 1 - count)), context.HttpContext.RequestAborted);
                    if (read == 0) break;
                    count += read;
                    if (count > PayloadLimit) { context.Result = TooLarge(context.HttpContext); return; }
                }
                request.Body.Position = 0;
            }
            catch (BadHttpRequestException e) when (e.StatusCode == 413) { context.Result = TooLarge(context.HttpContext); return; }
            // Only a known client framing failure while reading ingress is a confirmed rejection.
            // Exceptions from binding, services or COMMIT remain outside this catch boundary.
            catch (BadHttpRequestException e) when (e.StatusCode is 400 or 408 or 431)
            {
                context.Result = InvalidRequest(context.HttpContext, e.StatusCode); return;
            }
            catch (IOException e) when (!context.HttpContext.RequestAborted.IsCancellationRequested && !context.HttpContext.Response.HasStarted && IsKestrelChunkSizeOverflow(request, e))
            {
                context.HttpContext.RequestServices?.GetService<ILogger<SellerProfileController>>()?.LogWarning(e, "Rejected Kestrel chunk-size overflow before seller profile binding. TraceId: {TraceId}", context.HttpContext.TraceIdentifier);
                context.Result = InvalidRequest(context.HttpContext); return;
            }
        }
        await next();
    }
    // Kestrel's checked chunk-size arithmetic wraps OverflowException in IOException,
    // unlike its other framing rejections. Recognize the platform origin, not a message
    // shared with arbitrary I/O failures. No parsing or invocation of private Kestrel APIs.
    // If platform metadata changes, fail closed to the existing unknown-error handling.
    private static bool IsKestrelChunkSizeOverflow(HttpRequest request, IOException error)
    {
        if (!HttpProtocol.IsHttp11(request.Protocol) || error.GetType() != typeof(IOException) || error.InnerException?.GetType() != typeof(OverflowException)) return false;
        var origin = error.TargetSite;
        return origin is { Name: "CalculateChunkSize", IsStatic: true, DeclaringType: { } type }
            && type.Assembly == typeof(KestrelServerOptions).Assembly
            && type.FullName == "Microsoft.AspNetCore.Server.Kestrel.Core.Internal.Http.Http1ChunkedEncodingMessageBody";
    }
    private static ObjectResult InvalidRequest(HttpContext context, int status = 400)
    {
        var title = status switch { 408 => "Upłynął czas odczytu żądania profilu sprzedawcy.", 431 => "Przekroczono limit nagłówków transmisji profilu sprzedawcy.", _ => "Nieprawidłowa transmisja żądania profilu sprzedawcy." };
        var problem = new ProblemDetails { Status = status, Title = title };
        problem.Extensions["code"] = "InvalidRequest"; problem.Extensions["traceId"] = context.TraceIdentifier;
        return new ObjectResult(problem) { StatusCode = status, ContentTypes = { "application/problem+json" } };
    }
    private static ObjectResult TooLarge(HttpContext context)
    {
        var problem = new ProblemDetails { Status = 413, Title = "Przekroczono limit rozmiaru profilu sprzedawcy." };
        problem.Extensions["code"] = "PayloadTooLarge"; problem.Extensions["traceId"] = context.TraceIdentifier;
        return new ObjectResult(problem) { StatusCode = 413, ContentTypes = { "application/problem+json" } };
    }
}
