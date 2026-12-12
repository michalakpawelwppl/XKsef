using System.Numerics;

namespace xKsef.Domain.SalesInvoices.Calculation;

public sealed record PriceConversionResult(bool Succeeded, string? Code, string? Message, SalesInvoiceLineInput? Line);

// Read-only conversion. Equality means all rounded commercial amounts and available PLN VAT,
// for every line/group/total. The VAT method, quantity and all other lines remain unchanged.
public static class SalesInvoicePriceConversion
{
    private static readonly BigInteger MaxPrice = BigInteger.Pow(10, 22) - 1;
    private const decimal PriceScale = 100000000m;

    public static PriceConversionResult Convert(SalesInvoiceDraft input, Guid lineId, PriceBasis target, CancellationToken cancellationToken = default)
    {
        SalesInvoiceValidator.Validate(input);
        if (!Enum.IsDefined(target)) return Reject("InvalidPriceBasis", "Nieprawidłowa podstawa ceny.");
        var draft = input.Normalize();
        var line = draft.Lines.SingleOrDefault(x => x.Id == lineId);
        if (line is null) return Reject("LineNotFound", "Nie znaleziono pozycji.");
        var calculator = new SalesInvoiceCalculator();
        var before = calculator.Calculate(draft);
        if (before.Net is null || before.MissingData.Any(x => x.Path != "exchangeRates" || x.Code == "ArithmeticRange"))
            return Reject("ConversionRequiresCommercialResults", "Konwersja wymaga poprawnych obliczeń handlowych bez rabatu globalnego.");
        if (line.PriceBasis == target) return new(true, null, null, line);
        var rate = SalesInvoiceCalculator.TaxRates[line.TaxCode];
        var sourceFactor = line.PriceBasis == PriceBasis.Net ? 100m : 100m + rate;
        var targetFactor = target == PriceBasis.Net ? 100m : 100m + rate;
        var ideal = FinancialMath.ExactValue.From(line.UnitPrice!.Value).Ratio(targetFactor, sourceFactor).Round(8);
        var wanted = Money(before);
        var aggregate = draft.VatMethod is VatCalculationMethod.ByNetTotals or VatCalculationMethod.ByGrossTotals;
        var netMethod = draft.VatMethod is VatCalculationMethod.PerLineNet or VatCalculationMethod.ByNetTotals;
        var others = draft.Lines.Where(x => x.TaxCode == line.TaxCode && x.Id != line.Id).ToArray();
        var otherNet = others.Aggregate(FinancialMath.ExactValue.From(0m), (sum, x) => sum.Add(NetBasis(x, rate)));
        var otherIds = others.Select(x => x.Id).ToHashSet();
        var otherMoney = before.Lines.Where(x => otherIds.Contains(x.Id)).ToArray();
        var otherTotals = (Net: otherMoney.Sum(x => x.Net), Vat: otherMoney.Sum(x => x.Vat), Gross: otherMoney.Sum(x => x.Gross));
        var groupBefore = before.TaxSummaries.Single(x => x.TaxCode == line.TaxCode);
        var lineBefore = before.Lines.Single(x => x.Id == line.Id);
        var expected = new decimal?[] { lineBefore.Net, lineBefore.Vat, lineBefore.Gross, groupBefore.Net, groupBefore.Vat, groupBefore.Gross, groupBefore.VatPln };
        var exchange = draft.ExchangeRates.SingleOrDefault();
        var choices = new List<SalesInvoiceLineInput>();
        foreach (var discount in Discounts(line.Discount, sourceFactor, targetFactor))
        {
            cancellationToken.ThrowIfCancellationRequested();
            var candidate = line with { PriceBasis = target, Discount = discount };
            int Compare(BigInteger coefficient)
            {
                cancellationToken.ThrowIfCancellationRequested();
                var price = (decimal)coefficient / PriceScale;
                if (discount is { Kind: DiscountKind.Amount } amount && FinancialMath.ExactValue.From(amount.Value!.Value).GreaterThan(FinancialMath.ExactValue.From(price).Multiply(FinancialMath.ExactValue.From(line.Quantity!.Value)))
                    || discount is { Kind: DiscountKind.UnitAmount } unit && unit.Value > price) return -1;
                try
                {
                    var net = NetBasis(candidate with { UnitPrice = price }, rate);
                    var basis = netMethod ? net : net.Ratio(100m + rate, 100m);
                    var money = Commercial(basis.RoundAmount(), rate, netMethod);
                    var groupBase = aggregate ? (netMethod ? otherNet.Add(net) : otherNet.Add(net).Ratio(100m + rate, 100m)).RoundAmount() : 0m;
                    var group = aggregate ? Commercial(groupBase, rate, netMethod)
                        : (Net: otherTotals.Net + money.Net, Vat: otherTotals.Vat + money.Vat, Gross: otherTotals.Gross + money.Gross);
                    decimal? pln = draft.Currency == "PLN" ? group.Vat : exchange is null ? null : rate == 0 ? 0m
                        : FinancialMath.RoundRatio(otherNet.Add(net).Ratio(exchange.Rate, exchange.QuotedUnits).RoundAmount(), rate, 100m);
                    var actual = new decimal?[] { money.Net, money.Vat, money.Gross, group.Net, group.Vat, group.Gross, pln };
                    if (actual.Any(x => x > FinancialMath.MaxAmount)) return 1;
                    for (var i = 0; i < expected.Length; i++)
                    {
                        var comparison = Nullable.Compare(actual[i], expected[i]);
                        if (comparison != 0) return comparison;
                    }
                    return 0;
                }
                catch (OverflowException) { return 1; }
            }
            // Every component is monotone in price. Binary bounds cover the complete grid,
            // including solutions far from the first rounded conversion attempt.
            BigInteger Bound(bool upper)
            {
                BigInteger lo = 0, hi = MaxPrice + 1;
                while (lo < hi)
                {
                    var mid = (lo + hi) / 2;
                    var comparison = Compare(mid);
                    if (comparison < 0 || upper && comparison == 0) lo = mid + 1; else hi = mid;
                }
                return lo;
            }
            var lower = Bound(false); var upper = Bound(true) - 1;
            if (lower > upper) continue;
            // A required exact LineDiscount must also fit decimal. Enumerate its complete
            // decimal lattices, rather than assuming failed materialization is monotone.
            var factor = discount is { Kind: DiscountKind.Percent } percent
                ? FinancialMath.ExactValue.From(line.Quantity!.Value).Ratio(percent.Value!.Value, 100m).Ratio(1m, PriceScale)
                : FinancialMath.ExactValue.From(0m);
            foreach (var lattice in factor.DecimalLattices())
            {
                var first = (lower + lattice.Multiple - 1) / lattice.Multiple * lattice.Multiple;
                var last = BigInteger.Min(upper, lattice.Maximum) / lattice.Multiple * lattice.Multiple;
                if (first > last) continue;
                var preferred = (new BigInteger(ideal * PriceScale) + lattice.Multiple / 2) / lattice.Multiple * lattice.Multiple;
                var chosen = BigInteger.Max(first, BigInteger.Min(last, preferred));
                choices.Add(candidate with { UnitPrice = (decimal)chosen / PriceScale });
            }
        }
        // Choose across all decimal lattices, not the first (coarsest) representation.
        foreach (var choice in choices.Distinct().OrderBy(x => Math.Abs(x.UnitPrice!.Value - ideal)).ThenBy(x => x.UnitPrice).ThenBy(x => x.Discount?.Value))
        {
            cancellationToken.ThrowIfCancellationRequested();
            var convertedDraft = draft with { Lines = draft.Lines.Select(x => x.Id == lineId ? choice : x).ToArray() };
            var verified = calculator.Calculate(convertedDraft);
            if (verified.MissingData.Any(x => x.Code == "ArithmeticRange") || !Money(verified).SequenceEqual(wanted)) continue;
            return new(true, null, null, choice);
        }
        return Reject("PriceConversionNotRepresentable", "Brak reprezentowalnej ceny i rabatu zachowujących wartości ekonomiczne pozycji i podsumowań. Dane nie zostały zmienione.");
    }

    private static IEnumerable<InvoiceDiscount?> Discounts(InvoiceDiscount? discount, decimal sourceFactor, decimal targetFactor)
    {
        if (discount is null || discount.Kind == DiscountKind.Percent) { yield return discount; yield break; }
        var scale = discount.Kind == DiscountKind.Amount ? 2 : 8;
        // Preserve the discount's net economic amount at its contractual precision.
        // The inverse rounding interval contains at most two target-grid values (VAT <= 23%).
        var net = FinancialMath.ExactValue.From(discount.Value!.Value).Ratio(100m, sourceFactor).Round(scale);
        var half = scale == 2 ? .005m : .000000005m;
        var first = FinancialMath.ExactValue.From(net - half).Ratio(targetFactor, 100m).CeilingScaled(scale);
        var end = FinancialMath.ExactValue.From(net + half).Ratio(targetFactor, 100m).CeilingScaled(scale);
        var maximum = discount.Kind == DiscountKind.Amount ? FinancialMath.MaxAmount : 99999999999999.99999999m;
        for (var value = BigInteger.Max(0, first); value < end; value++)
        {
            var amount = (decimal)value / (scale == 2 ? 100m : PriceScale);
            if (amount <= maximum) yield return discount with { Value = amount };
        }
    }

    private static FinancialMath.ExactValue NetBasis(SalesInvoiceLineInput line, decimal rate)
    {
        var amount = FinancialMath.ExactValue.From(line.Quantity!.Value).Multiply(FinancialMath.ExactValue.From(line.UnitPrice!.Value));
        var discount = line.Discount is not { } d ? FinancialMath.ExactValue.From(0m) : d.Kind == DiscountKind.Percent ? amount.Ratio(d.Value!.Value, 100m)
            : d.Kind == DiscountKind.Amount ? FinancialMath.ExactValue.From(d.Value!.Value) : FinancialMath.ExactValue.From(line.Quantity.Value).Multiply(FinancialMath.ExactValue.From(d.Value!.Value));
        var result = amount.Subtract(discount);
        return line.PriceBasis == PriceBasis.Net ? result : result.Ratio(100m, 100m + rate);
    }
    private static (decimal Net, decimal Vat, decimal Gross) Commercial(decimal basis, decimal rate, bool net)
    {
        var vat = FinancialMath.RoundRatio(basis, rate, net ? 100m : 100m + rate);
        return (net ? basis : basis - vat, vat, net ? basis + vat : basis);
    }

    private static decimal?[] Money(InvoiceCalculationResult result) => result.Lines.OrderBy(x => x.Id).SelectMany(x => new decimal?[] { x.Net, x.Vat, x.Gross, x.VatPln })
        .Concat(result.TaxSummaries.OrderBy(x => x.TaxCode, StringComparer.Ordinal).SelectMany(x => new decimal?[] { x.Net, x.Vat, x.Gross, x.VatPln }))
        .Concat([result.Net, result.Vat, result.Gross, result.VatPln]).ToArray();
    private static PriceConversionResult Reject(string code, string message) => new(false, code, message, null);
}
