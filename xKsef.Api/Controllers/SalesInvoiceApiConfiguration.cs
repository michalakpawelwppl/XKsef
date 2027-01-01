using Microsoft.AspNetCore.Mvc;

namespace xKsef.Api.Controllers;

public static class SalesInvoiceApiConfiguration
{
    public static bool Handles(PathString path)
    {
        if (path.StartsWithSegments("/api/sales-invoices", StringComparison.OrdinalIgnoreCase)) return true;
        var segments = path.Value?.Split('/', StringSplitOptions.RemoveEmptyEntries) ?? [];
        return segments.Length is 6 or 7 && StringComparer.OrdinalIgnoreCase.Equals(segments[0], "api") && StringComparer.OrdinalIgnoreCase.Equals(segments[1], "tenants") && Guid.TryParse(segments[2], out _)
            && StringComparer.OrdinalIgnoreCase.Equals(segments[3], "users") && StringComparer.OrdinalIgnoreCase.Equals(segments[5], "permissions");
    }
    public static IMvcBuilder AddSalesInvoiceApi(this IMvcBuilder builder)
    {
        builder.Services.AddExceptionHandler<xKsef.Api.ExceptionHandlers.SellerProfileExceptionHandler>();
        builder.Services.Configure<ApiBehaviorOptions>(options =>
        {
            var previous = options.InvalidModelStateResponseFactory;
            options.InvalidModelStateResponseFactory = context =>
            {
                var path = context.HttpContext.Request.Path;
                if (!Handles(path) && !xKsef.Api.ExceptionHandlers.SellerProfileExceptionHandler.Handles(path)) return previous(context);
                var problem = new ValidationProblemDetails(context.ModelState) { Status = 400, Title = "Invalid request." };
                problem.Extensions["code"] = "InvalidRequest"; problem.Extensions["traceId"] = context.HttpContext.TraceIdentifier;
                return new BadRequestObjectResult(problem) { ContentTypes = { "application/problem+json" } };
            };
        });
        return builder;
    }
}
