using xKsef.Application.InvoiceNumbering;
using xKsef.Domain.SalesInvoices;

namespace xKsef.Application.SalesInvoices;

public static class SalesInvoiceIssuanceRules
{
    public static async Task<SalesInvoiceIssuanceValidationResult> ValidateAsync(SalesInvoice invoice, SalesInvoiceIssuanceValidator validator, IInvoiceNumberSeriesRepository series, CancellationToken cancellationToken)
    {
        var active = invoice.NumberSeriesId is { } id && await series.IsActiveAsync(invoice.TenantId, id, cancellationToken);
        var result = validator.Validate(invoice);
        return active ? result : new(result.Errors.Concat([new InvoiceValidationIssue("numberSeriesId", "ActiveSeriesRequired", "Przed zatwierdzeniem wybierz aktywną serię numeracyjną tego tenanta.")]).ToArray(), result.Warnings);
    }
}
