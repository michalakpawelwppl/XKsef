using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using xKsef.Domain.SalesInvoices;
using xKsef.Application.Tenants;
using xKsef.Application.SalesInvoices.Operations;
using xKsef.Application.SalesInvoices.Snapshots;

namespace xKsef.Api.ExceptionHandlers;

public sealed class SalesInvoiceExceptionHandler : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext context, Exception exception, CancellationToken cancellationToken)
    {
        // Restrict generic not-found handling to this module's endpoint.
        if (!xKsef.Api.Controllers.SalesInvoiceApiConfiguration.Handles(context.Request.Path)) return false;
        ProblemDetails problem;
        if (exception is SalesInvoiceValidationException validation)
        {
            problem = new ValidationProblemDetails(validation.Issues.GroupBy(x => x.Path).ToDictionary(x => x.Key, x => x.Select(i => i.Message).ToArray())) { Status = 400, Title = validation.Message };
            problem.Extensions["issues"] = validation.Issues;
        }
        else if (exception is TenantPermissionDeniedException denied)
        {
            problem = new() { Status = 403, Title = denied.Message };
            problem.Extensions["permission"] = denied.Permission;
        }
        else if (exception is SalesInvoiceApprovalSnapshotException snapshot)
        {
            problem = new() { Status = 409, Title = snapshot.Message };
            problem.Extensions["code"] = snapshot.Code;
        }
        else if (exception is SalesInvoiceOperationConflictException operation)
        {
            problem = new() { Status = 409, Title = "Invoice operation conflict." }; problem.Extensions["code"] = operation.Code;
        }
        else if (exception is xKsef.Domain.InvoiceNumberSeries.InvoiceNumberSeriesConflictException series)
        {
            problem = new() { Status = 409, Title = series.Message }; problem.Extensions["code"] = series.Code;
        }
        else if (exception is xKsef.Domain.ReferenceData.ReferenceCatalogException reference)
        {
            problem = new() { Status = reference.Code == "ReferenceCatalogNotPublished" ? 503 : 400, Title = reference.Code == "VatCodeUnavailable" ? "Wybrana stawka jest wyłączona dla nowych wyborów w tej firmie." : "Niepoprawne lub niedostępne dane katalogu." };
            problem.Extensions["code"] = reference.Code;
        }
        else if (exception is xKsef.Domain.Products.ProductException product)
        {
            problem = new() { Status = product.Conflict ? 409 : 400, Title = "Niepoprawne lub zmienione źródło produktu." };
            problem.Extensions["code"] = product.Code;
        }
        else if (exception is ArgumentException or FormatException) { problem = new() { Status = 400, Title = "Invalid request." }; problem.Extensions["code"] = "InvalidRequest"; }
        else if (exception is SalesInvoiceConflictException) problem = new() { Status = 409, Title = exception.Message };
        else if (exception is KeyNotFoundException) problem = new() { Status = 404, Title = "Nie znaleziono faktury w tenantcie." };
        else { problem = new() { Status = 500, Title = "An unexpected error occurred." }; problem.Extensions["code"] = "UnexpectedError"; }
        if (!problem.Extensions.ContainsKey("code")) problem.Extensions["code"] = problem.Status switch { 400 => "InvalidRequest", 403 => "PermissionDenied", 404 => "InvoiceUnavailable", 409 => "ConcurrencyConflict", _ => "UnexpectedError" };
        problem.Extensions["traceId"] = context.TraceIdentifier;
        context.Response.StatusCode = problem.Status!.Value;
        await context.Response.WriteAsJsonAsync(problem, options: (System.Text.Json.JsonSerializerOptions?)null, contentType: "application/problem+json", cancellationToken: cancellationToken);
        return true;
    }
}
