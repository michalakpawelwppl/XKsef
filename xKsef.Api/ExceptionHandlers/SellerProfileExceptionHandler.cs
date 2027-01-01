using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using xKsef.Application.Tenants;
using xKsef.Application.SalesInvoices.Operations;
using xKsef.Domain.Tenants;

namespace xKsef.Api.ExceptionHandlers;

public sealed class SellerProfileExceptionHandler : IExceptionHandler
{
    public static bool Handles(PathString path) => string.Equals(path.Value?.TrimEnd('/'), "/api/tenant/seller-profile", StringComparison.OrdinalIgnoreCase);
    public async ValueTask<bool> TryHandleAsync(HttpContext context, Exception exception, CancellationToken ct)
    {
        if (!Handles(context.Request.Path)) return false;
        var problem = new ProblemDetails { Status = 500, Title = "Nie udało się potwierdzić wyniku operacji profilu." };
        string code;
        switch (exception)
        {
            case SellerProfileValidationException validation:
                problem = new ValidationProblemDetails(validation.Issues.GroupBy(x => x.Path).ToDictionary(x => x.Key, x => x.Select(i => i.Message).ToArray())) { Status = 400, Title = validation.Message };
                problem.Extensions["issues"] = validation.Issues;
                code = validation.Issues.Any(x => x.Code == "InvalidEmailFormat") ? "InvalidEmailFormat" : validation.Issues.Any(x => x.Code == "InvalidSellerProfileVersion") ? "InvalidSellerProfileVersion" : "InvalidSellerProfile"; break;
            case TenantPermissionDeniedException denied:
                problem.Status = 403; problem.Title = "Brak uprawnienia do profilu sprzedawcy."; problem.Extensions["permission"] = denied.Permission; code = "PermissionDenied"; break;
            case SellerProfileConflictException conflict:
                problem.Status = 409; problem.Title = conflict.Message; code = conflict.Code; break;
            case SalesInvoiceOperationConflictException conflict when conflict.Code == "ConcurrencyConflict":
                problem.Status = 409; problem.Title = "Profil sprzedawcy jest chwilowo niedostępny. Spróbuj ponownie."; code = "SellerProfileLockUnavailable"; break;
            case BadHttpRequestException bad when bad.StatusCode == 413:
                problem.Status = 413; code = "PayloadTooLarge"; break;
            default: code = "UnexpectedError"; break;
        }
        problem.Extensions["code"] = code; problem.Extensions["traceId"] = context.TraceIdentifier;
        context.Response.StatusCode = problem.Status!.Value;
        await context.Response.WriteAsJsonAsync(problem, options: (System.Text.Json.JsonSerializerOptions?)null, contentType: "application/problem+json", cancellationToken: ct);
        return true;
    }
}
