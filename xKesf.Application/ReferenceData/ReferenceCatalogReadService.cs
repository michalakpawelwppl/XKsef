using xKsef.Application.Tenants;
using xKsef.Contracts.ReferenceData;
using xKsef.Contracts.SalesInvoices;
using xKsef.Domain.ReferenceData;
using xKsef.Domain.SalesInvoices.Calculation;

namespace xKsef.Application.ReferenceData;

public sealed class ReferenceCatalogReadService(IReferenceCatalogReader reader, ITenantPermissionService permissions)
{
    public async Task<ReferenceCatalogDto?> ReadAsync(Guid tenant, string user, CancellationToken ct)
    {
        await Authorize(); var p = await reader.ReadAsync(ct); await Authorize();
        return p is null ? null : ToDto(p);
        async Task Authorize()
        {
            if (!await permissions.HasPermissionAsync(user, tenant, TenantPermissions.SalesInvoicesRead, ct)) throw new TenantPermissionDeniedException(TenantPermissions.SalesInvoicesRead);
        }
    }
    public static ReferenceCatalogDto ToDto(ReferenceCatalogPackage p)
    {
        static ReferencePeriodDto Period(ReferencePeriod p) => new(p.From, p.Until, p.From is null ? p.FromKind.ToString() : "Known", p.Until is null ? p.UntilKind.ToString() : "Known");
        return new(p.Sequence, p.Version, p.VerifiedThrough, p.Sources.Select(s => new ReferenceSourceDto(s.Id, s.Url, s.Edition, s.VerifiedOn, s.Sha256)).ToArray(),
            p.VatRates.Select(v => new VatReferenceDto(v.Id, v.Code, new ExactDecimal(v.Value), v.Treatment.ToString(), v.Description, v.SourceId, v.NumericRateValue is { } numeric ? new ExactDecimal(numeric) : null)).ToArray(),
            p.Exemptions.Select(e => new ExemptionReferenceDto(e.Id, e.Kind.ToString(), e.Text, e.Description, e.SourceId)).ToArray(),
            p.Currencies.Select(c => new CurrencyReferenceDto(c.Code, c.Name, c.Symbol, c.MinorUnits, c.IsActive, Period(c.Period), c.WithdrawalPeriod, c.SourceId, Fa3ReferenceVocabulary.AllowsCurrency(c.Code), SalesInvoiceCurrencies.Supports(c.Code))).ToArray());
    }
}
