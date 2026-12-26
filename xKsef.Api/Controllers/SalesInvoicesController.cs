using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using xKsef.Api.Authorization;
using xKsef.Application.SalesInvoices;
using xKsef.Application.SalesInvoices.Operations;
using xKsef.Contracts.SalesInvoices;
using xKsef.Domain.SalesInvoices;
using xKsef.Domain.SalesInvoices.Operations;

namespace xKsef.Api.Controllers;

[ApiController, Authorize]
[ServiceFilter(typeof(TenantAuthorizationFilter))]
[Route("api/sales-invoices")]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
[RequestSizeLimit(4_000_000)]
[ProducesResponseType<ProblemDetails>(400)]
[ProducesResponseType<ProblemDetails>(403)]
[ProducesResponseType<ProblemDetails>(404)]
[ProducesResponseType<ProblemDetails>(409)]
[ProducesResponseType<ProblemDetails>(422)]
[ProducesResponseType<ProblemDetails>(500)]
public sealed class SalesInvoicesController(ISalesInvoiceService service, ISalesInvoiceOperations operations, SalesInvoiceReadService reads) : ControllerBase
{
    private Guid TenantId => (Guid)HttpContext.Items["TenantId"]!;
    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;
    private static readonly SemaphoreSlim PreviewSlots = new(4);

    [HttpPost("product-selections/resolve")]
    public async Task<IActionResult> ResolveProducts(ResolveProductSelectionsRequest request, [FromServices] ISalesInvoiceProductSources sources, CancellationToken ct)
        => Ok(await sources.ResolveAsync(TenantId, UserId, request, ct));

    [HttpPost("product-sources/compare")]
    public async Task<IActionResult> CompareProducts(CompareProductSourcesRequest request, [FromServices] ISalesInvoiceProductSources sources, CancellationToken ct)
        => Ok(await sources.CompareAsync(TenantId, UserId, request, ct));

    [HttpGet("form-options")]
    public async Task<IActionResult> FormOptions(CancellationToken cancellationToken)
        => Ok(await service.FormOptionsAsync(TenantId, UserId, cancellationToken));

    [HttpPost("preview")]
    public async Task<IActionResult> Preview(PreviewSalesInvoiceRequest request, CancellationToken cancellationToken)
    {
        if (!await PreviewSlots.WaitAsync(0, cancellationToken)) { Response.Headers.RetryAfter = "1"; return StatusCode(429); }
        try
        {
            var result = await service.PreviewAsync(TenantId, UserId, SalesInvoiceContractMapper.ToDomain(request.Draft), cancellationToken);
            static ExactDecimal? E(decimal? value) => value is { } n ? new(n) : null;
            return Ok(new PreviewSalesInvoiceResponse(xKsef.Domain.SalesInvoices.Calculation.InvoiceCalculationResult.AlgorithmVersion, result.IsComplete, result.ResultsBeforeGlobalDiscount,
                new(E(result.Net), E(result.Vat), E(result.Gross), E(result.VatPln), result.GlobalDiscountAmount),
                result.Lines.Select(x => new SalesInvoiceLineResultDto(x.Id, x.Net, x.Vat, x.Gross, E(x.VatPln), x.GlobalDiscountAllocation, x.VatRoundingAdjustment)).ToArray(),
                result.TaxSummaries.Select(x => new PreviewSalesInvoiceGroupDto(x.TaxCode, x.Net, x.Vat, x.Gross, E(x.VatPln))).ToArray(),
                result.MissingData.Select(x => new SalesInvoiceIssueDto(x.Path, x.Code, x.Message)).Distinct().ToArray()));
        }
        finally { PreviewSlots.Release(); }
    }

    [HttpPost("convert-price")]
    [ProducesResponseType<ConvertSalesInvoicePriceResponse>(200)]
    public async Task<IActionResult> ConvertPrice(ConvertSalesInvoicePriceRequest request, CancellationToken cancellationToken)
    {
        var result = await service.ConvertPriceAsync(TenantId, UserId, SalesInvoiceContractMapper.ToDomain(request.Draft), request.LineId, (PriceBasis)request.TargetBasis, cancellationToken);
        var original = request.Draft.Lines.SingleOrDefault(x => x.Id == request.LineId);
        var converted = result.Line is not { } line ? null : original! with { UnitPrice = line.UnitPrice is { } price ? new(price) : null, PriceBasis = (int)line.PriceBasis,
            Discount = line.Discount is not { } discount ? null : new((int)discount.Kind, discount.Value is { } value ? new ExactDecimal(value) : null) };
        return Ok(new ConvertSalesInvoicePriceResponse(result.Succeeded, result.Code, result.Message, converted));
    }

    [HttpPost]
    [RequestSizeLimit(8_000_000)]
    [ProducesResponseType<SalesInvoiceOperationResponseDto>(201)]
    [ProducesResponseType<SalesInvoiceOperationResponseDto>(202)]
    [ProducesResponseType<SalesInvoiceOperationResponseDto>(200)]
    public async Task<IActionResult> Create(CreateSalesInvoiceRequest request, CancellationToken cancellationToken)
        => await OperationResponse(request.OperationId, request.InvoiceId, await operations.CreateAsync(TenantId, UserId, request.InvoiceId, request.OperationId, SalesInvoiceContractMapper.ToDomain(request.Data), cancellationToken), true, cancellationToken);

    [HttpGet("{id:guid}")]
    [ProducesResponseType<SalesInvoiceDto>(200)]
    public async Task<IActionResult> Get(Guid id, CancellationToken cancellationToken)
    {
        var invoice = await reads.GetAsync(TenantId, id, UserId, cancellationToken); return invoice is null ? throw new KeyNotFoundException() : Ok(invoice);
    }
    [HttpPut("{id:guid}")]
    [RequestSizeLimit(8_000_000)]
    [ProducesResponseType<SalesInvoiceDto>(200)]
    public async Task<IActionResult> Update(Guid id, UpdateSalesInvoiceRequest request, CancellationToken cancellationToken)
        => Ok(await reads.ToDtoAsync(await service.UpdateAsync(TenantId, id, UserId, Version(request.Version), SalesInvoiceContractMapper.ToDomain(request.Draft), cancellationToken), UserId, cancellationToken));

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(204)]
    public async Task<IActionResult> Delete(Guid id, DeleteSalesInvoiceRequest request, CancellationToken cancellationToken)
    {
        await service.DeleteAsync(TenantId, id, UserId, Version(request.Version), cancellationToken); return NoContent();
    }
    [HttpPost("{id:guid}/approve")]
    [ProducesResponseType<SalesInvoiceOperationResponseDto>(200)]
    [ProducesResponseType<SalesInvoiceOperationResponseDto>(202)]
    public async Task<IActionResult> Approve(Guid id, ApproveSalesInvoiceRequest request, CancellationToken cancellationToken)
        => await OperationResponse(request.OperationId, id, await operations.ApproveAsync(TenantId, UserId, id, request.OperationId, Version(request.Version), request.Revision, cancellationToken), false, cancellationToken, approvalValidation: true);

    [HttpPost("{id:guid}/unapprove")]
    [ProducesResponseType<SalesInvoiceOperationResponseDto>(200)]
    [ProducesResponseType<SalesInvoiceOperationResponseDto>(202)]
    public async Task<IActionResult> Unapprove(Guid id, ApproveSalesInvoiceRequest request, CancellationToken cancellationToken)
        => await OperationResponse(request.OperationId, id, await operations.UnapproveAsync(TenantId, UserId, id, request.OperationId, Version(request.Version), request.Revision, cancellationToken), false, cancellationToken);

    [HttpPost("{id:guid}/save-and-approve")]
    [RequestSizeLimit(8_000_000)]
    [ProducesResponseType<SalesInvoiceOperationResponseDto>(200)]
    [ProducesResponseType<SalesInvoiceOperationResponseDto>(202)]
    [ProducesResponseType<SalesInvoiceOperationResponseDto>(201)]
    public async Task<IActionResult> SaveAndApprove(Guid id, SaveAndApproveSalesInvoiceRequest request, CancellationToken cancellationToken)
        => await OperationResponse(request.OperationId, id, await operations.SaveAndApproveAsync(TenantId, UserId, id, request.OperationId, SalesInvoiceContractMapper.ToDomain(request.Data),
            request.Version is null ? null : Version(request.Version), request.Revision, cancellationToken), request.Version is null, cancellationToken, approvalValidation: true);

    [HttpPost("{id:guid}/validate-issuance")]
    [ProducesResponseType<SalesInvoiceIssuanceValidationDto>(200)]
    public async Task<IActionResult> ValidateIssuance(Guid id, CancellationToken cancellationToken)
    {
        var result = await service.ValidateIssuanceAsync(TenantId, id, UserId, cancellationToken);
        return Ok(new SalesInvoiceIssuanceValidationDto(result.IsReadyForIssuance, result.Errors.Select(x => new SalesInvoiceIssueDto(x.Path, x.Code, x.Message)).ToArray(),
            result.Warnings.Select(x => new SalesInvoiceIssueDto(x.Path, x.Code, x.Message)).ToArray()));
    }
    [HttpPost("{id:guid}/recalculate")]
    [ProducesResponseType<SalesInvoiceDto>(200)]
    public async Task<IActionResult> Recalculate(Guid id, RecalculateSalesInvoiceRequest request, CancellationToken cancellationToken)
        => Ok(await reads.ToDtoAsync(await service.RecalculateAsync(TenantId, id, UserId, Version(request.Version), cancellationToken), UserId, cancellationToken));

    [HttpGet]
    [ProducesResponseType<SalesInvoiceListDto>(200)]
    public async Task<IActionResult> List(CancellationToken cancellationToken, [FromQuery] int page = 1, [FromQuery] int pageSize = 50,
        [FromQuery] string? status = null, [FromQuery] string? currency = null, [FromQuery] string sort = "updatedAt", [FromQuery] bool descending = true)
    {
        DocumentStatus? selected = null;
        if (status is not null)
        {
            if (!Enum.TryParse<DocumentStatus>(status, out var value) || Enum.GetName(value) != status) throw new SalesInvoiceValidationException([new("status", "InvalidStatus", "Invalid document status.")]);
            selected = value;
        }
        return Ok(await reads.ListAsync(TenantId, UserId, new(page, pageSize, selected, currency, sort, descending), cancellationToken));
    }
    [HttpGet("{id:guid}/status")]
    [ProducesResponseType<SalesInvoiceStatusDto>(200)]
    public async Task<IActionResult> Status(Guid id, CancellationToken cancellationToken) => Ok(await reads.StatusAsync(TenantId, id, UserId, cancellationToken));
    [HttpGet("{id:guid}/operations/{operation:guid}")]
    [ProducesResponseType<SalesInvoiceOperationStatusDto>(200)]
    public async Task<IActionResult> Operation(Guid id, Guid operation, CancellationToken cancellationToken) => Ok(await reads.OperationAsync(TenantId, id, operation, UserId, cancellationToken));
    [HttpGet("{id:guid}/history")]
    [ProducesResponseType<IReadOnlyList<SalesInvoiceHistoryEntryDto>>(200)]
    public async Task<IActionResult> History(Guid id, CancellationToken cancellationToken, [FromQuery] int skip = 0, [FromQuery] int take = 50)
        => Ok(await reads.HistoryAsync(TenantId, id, UserId, skip, take, cancellationToken));
    [HttpGet("{id:guid}/history/snapshots/{snapshot:guid}")]
    [ProducesResponseType<SalesInvoiceHistorySnapshotDto>(200)]
    public async Task<IActionResult> Snapshot(Guid id, Guid snapshot, CancellationToken cancellationToken) => Ok(await reads.SnapshotAsync(TenantId, id, snapshot, UserId, cancellationToken));

    [HttpGet("{id:guid}/history/compare")]
    [ProducesResponseType<SalesInvoiceSnapshotDifferenceDto>(200)]
    public async Task<IActionResult> Compare(Guid id, [FromQuery] Guid before, [FromQuery] Guid after, CancellationToken cancellationToken)
        => Ok(await reads.CompareAsync(TenantId, id, before, after, UserId, cancellationToken));

    private async Task<IActionResult> OperationResponse(Guid operation, Guid invoice, SalesInvoiceOperationResult result, bool created, CancellationToken ct, bool approvalValidation = false)
    {
        var response = await reads.ToDtoAsync(TenantId, UserId, operation, result, ct);
        var location = Url.Action(nameof(Operation), new { id = invoice, operation });
        if (result.InProgress) return Accepted(location, response);
        if (result.Original?.Status == SalesInvoiceOperationStatus.Failed)
        {
            var code = result.Original.Code;
            var status = code == "InvoiceUnavailable" ? 404 : code == "ValidationFailed" ? (approvalValidation ? 422 : 400) : 409;
            ProblemDetails problem = result.ValidationIssues is { } issues
                ? new ValidationProblemDetails(issues.GroupBy(x => x.Path).ToDictionary(x => x.Key, x => x.Select(i => i.Message).ToArray())) { Status = status, Title = "Invoice validation failed." }
                : new ProblemDetails { Status = status, Title = "Invoice operation was not completed." };
            if (result.ValidationIssues is not null) problem.Extensions["issues"] = result.ValidationIssues;
            problem.Extensions["code"] = code; problem.Extensions["operationId"] = operation; problem.Extensions["operation"] = response; problem.Extensions["traceId"] = HttpContext.TraceIdentifier;
            return new ObjectResult(problem) { StatusCode = status, ContentTypes = { "application/problem+json" } };
        }
        return created && !result.Replayed ? CreatedAtAction(nameof(Get), new { id = invoice }, response) : Ok(response);
    }
    private static byte[] Version(string? value)
    {
        if (value is not null)
        {
            Span<byte> buffer = stackalloc byte[8]; if (Convert.TryFromBase64String(value, buffer, out var count) && count == 8) return buffer.ToArray();
        }
        throw new SalesInvoiceValidationException([new("version", "InvalidVersion", "Expected eight-byte Base64 RowVersion.")]);
    }
}
