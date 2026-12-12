namespace xKsef.Domain.SalesInvoices.Calculation;

public sealed class SalesInvoiceCalculator
{
    public static bool Supports(VatCalculationMethod method) => method is VatCalculationMethod.PerLineNet or VatCalculationMethod.PerLineGross or VatCalculationMethod.ByNetTotals or VatCalculationMethod.ByGrossTotals;
    public static readonly IReadOnlyDictionary<string, decimal> TaxRates = new Dictionary<string, decimal>(StringComparer.Ordinal)
    {
        ["23"] = 23m, ["22"] = 22m, ["8"] = 8m, ["7"] = 7m, ["5"] = 5m, ["4"] = 4m, ["3"] = 3m,
        ["0 KR"] = 0m, ["0 WDT"] = 0m, ["0 EX"] = 0m, ["zw"] = 0m, ["np I"] = 0m, ["np II"] = 0m, ["oo"] = 0m
    };

    public InvoiceCalculationResult Calculate(SalesInvoiceDraft input)
    {
        SalesInvoiceValidator.Validate(input);
        var draft = input.Normalize();
        var issues = SalesInvoiceCalculationIssues.Find(draft).Concat(GetMissingData(draft)).ToList();
        if (issues.Any(x => !x.Path.StartsWith("lines[", StringComparison.Ordinal) && x.Path != "globalDiscount" && x.Path != "exchangeRates"))
            return new(false, issues, [], [], null, null, null, null, 0m);
        var valid = new List<SalesInvoiceLineInput>();
        var partial = new List<CalculatedInvoiceLine>();
        foreach (var line in draft.Lines)
        {
            var prefix = $"lines[{line.Id}]";
            if (issues.Any(x => x.Path.StartsWith(prefix, StringComparison.Ordinal))) continue;
            try
            {
                var single = CalculateCore(draft with { Lines = [line], GlobalDiscount = null });
                partial.AddRange(single.Lines); valid.Add(line);
            }
            catch (OverflowException) { issues.Add(new(prefix, "ArithmeticRange", "Wynik pozycji przekracza zakres obliczeń.")); }
        }
        if (valid.Count == draft.Lines.Count)
        {
            try
            {
                var result = CalculateCore(draft with { GlobalDiscount = null });
                if (issues.Count == 0) return result;
                if (issues.All(x => x.Path == "exchangeRates")) return result with { IsComplete = false, MissingData = issues.Concat(result.MissingData).Distinct().ToArray() };
                return result with { IsComplete = false, MissingData = issues, Net = null, Vat = null, Gross = null, VatPln = null, ResultsBeforeGlobalDiscount = true };
            }
            catch (OverflowException) { issues.Add(new("totals", "ArithmeticRange", "Podsumowanie przekracza zakres obliczeń.")); }
        }
        return new(false, issues, partial.OrderBy(x => x.Id.ToString("N"), StringComparer.Ordinal).ToArray(), [], null, null, null, null, 0m,
            draft.GlobalDiscount is { Value: not 0 });
    }

    public static IReadOnlyList<InvoiceValidationIssue> GetMissingData(SalesInvoiceDraft draft)
    {
        var missing = new List<InvoiceValidationIssue>();
        if (draft.Fa3.Qualifications.HasMarginSales.Value == QualificationValue.Yes)
            missing.Add(new("fa3.qualifications.HasMarginSales", "MarginCalculationNotImplemented", "Procedura marży wymaga odrębnego kalkulatora."));
        if (!Supports(draft.VatMethod)) missing.Add(new("vatMethod", "VatMethodNotImplemented", "Wybrana metoda VAT nie ma jeszcze zaimplementowanego algorytmu."));
        if (draft.Lines.Count == 0) missing.Add(new("lines", "RequiredForCalculation", "Dodaj pozycję faktury."));
        foreach (var line in draft.Lines)
        {
            if (line.TaxTreatment is { } tax && !MatchesLegacyTreatment(tax, line.TaxCode))
                missing.Add(new($"lines[{line.Id}].taxTreatment", tax.Kind is InvoiceTaxTreatmentKind.Margin or InvoiceTaxTreatmentKind.UnionOss ? "TaxTreatmentCalculationNotImplemented" : "TaxTreatmentUnresolvedOrConflicting", "Kwalifikacja jest nieustalona, sprzeczna z kodem VAT albo wymaga niezaimplementowanego algorytmu."));
            if (line.Quantity is null) missing.Add(new($"lines[{line.Id}].quantity", "RequiredForCalculation", "Podaj ilość."));
            if (line.UnitPrice is null) missing.Add(new($"lines[{line.Id}].unitPrice", "RequiredForCalculation", "Podaj cenę jednostkową."));
            if (line.Discount is { Value: null }) missing.Add(new($"lines[{line.Id}].discount.value", "RequiredForCalculation", "Podaj wartość rabatu."));
        }
        if (draft.Currency != "PLN" && draft.ExchangeRates.Count == 0) missing.Add(new("exchangeRates", "RequiredForCalculation", "Podaj kurs waluty do PLN."));
        return missing;
    }

    // This only checks compatibility with existing TaxCode arithmetic. It does not infer tax treatment.
    private static bool MatchesLegacyTreatment(InvoiceTaxTreatmentData tax, string taxCode)
    {
        if (tax.ForeignVatRate is not null) return false;
        return tax.Kind switch
        {
            InvoiceTaxTreatmentKind.DomesticTaxable => tax.DomesticRateCode == taxCode && tax.DomesticRateCode is not null && TaxRates.ContainsKey(tax.DomesticRateCode) && tax.TaxCountryCode is null or "PL",
            InvoiceTaxTreatmentKind.DomesticZero => taxCode == "0 KR" && tax.DomesticRateCode is null,
            InvoiceTaxTreatmentKind.IntraCommunitySupplyZero => taxCode == "0 WDT" && tax.DomesticRateCode is null,
            InvoiceTaxTreatmentKind.ExportZero => taxCode == "0 EX" && tax.DomesticRateCode is null,
            InvoiceTaxTreatmentKind.Exempt => taxCode == "zw" && tax.DomesticRateCode is null,
            InvoiceTaxTreatmentKind.OutsidePolandOther => taxCode == "np I" && tax.DomesticRateCode is null,
            InvoiceTaxTreatmentKind.OutsidePolandArticle100Services => taxCode == "np II" && tax.DomesticRateCode is null,
            InvoiceTaxTreatmentKind.DomesticReverseCharge => taxCode == "oo" && tax.DomesticRateCode is null,
            _ => false
        };
    }

    private static InvoiceCalculationResult CalculateCore(SalesInvoiceDraft draft)
    {
        var missing = GetMissingData(draft);
        if (missing.Any(x => x.Path != "exchangeRates")) return new(false, missing, [], [], null, null, null, null, 0m);

        var work = draft.Lines.OrderBy(x => x.Id.ToString("N"), StringComparer.Ordinal).Select(line =>
        {
            var amount = FinancialMath.ExactValue.From(line.Quantity!.Value).Multiply(FinancialMath.ExactValue.From(line.UnitPrice!.Value));
            var discount = DiscountAmount(line.Discount, amount, line.Quantity.Value);
            var value = amount.Subtract(discount);
            var netBasis = draft.VatMethod is VatCalculationMethod.PerLineNet or VatCalculationMethod.ByNetTotals;
            var rate = TaxRates[line.TaxCode];
            var basis = (line.PriceBasis == PriceBasis.Net) == netBasis ? value : value.Ratio(netBasis ? 100m : 100m + rate, netBasis ? 100m + rate : 100m);
            var net = line.PriceBasis == PriceBasis.Net ? value : value.Ratio(100m, 100m + rate);
            return new WorkingLine(line, discount.ToDecimalExact(), basis, net);
        }).ToArray();

        // Commercial amounts and statutory PLN VAT have independent rounding paths.
        var summaries = new List<CalculatedTaxSummary>();
        var netBasis = draft.VatMethod is VatCalculationMethod.PerLineNet or VatCalculationMethod.ByNetTotals;
        var aggregate = draft.VatMethod is VatCalculationMethod.ByNetTotals or VatCalculationMethod.ByGrossTotals;
        foreach (var group in work.GroupBy(x => x.Input.TaxCode, StringComparer.Ordinal).OrderBy(x => x.Key, StringComparer.Ordinal))
        {
            var rate = TaxRates[group.Key];
            var denominator = netBasis ? 100m : 100m + rate;
            decimal legalVat;
            decimal calculationBase;
            if (!aggregate)
            {
                foreach (var line in group)
                {
                    var moneyBase = line.Basis.RoundAmount();
                    line.Vat = FinancialMath.RoundRatio(moneyBase, rate, denominator);
                    line.FinalNet = netBasis ? moneyBase : moneyBase - line.Vat;
                    line.FinalGross = netBasis ? moneyBase + line.Vat : moneyBase;
                }
                calculationBase = Sum(group.Select(x => netBasis ? x.FinalNet : x.FinalGross));
                legalVat = Sum(group.Select(x => x.Vat));
            }
            else
            {
                // Sum at full precision, then round the group's base BEFORE applying the VAT formula.
                calculationBase = FinancialMath.RoundSum(group.Select(line => line.Basis));
                legalVat = FinancialMath.RoundRatio(calculationBase, rate, denominator);
                // B2: line values are independent. The group has its own rounded base and VAT.
                foreach (var line in group)
                {
                    var moneyBase = line.Basis.RoundAmount();
                    line.Vat = FinancialMath.RoundRatio(moneyBase, rate, denominator);
                    line.FinalNet = netBasis ? moneyBase : moneyBase - line.Vat;
                    line.FinalGross = netBasis ? moneyBase + line.Vat : moneyBase;
                }
            }
            if (group.Any(x => x.FinalNet < 0 || x.FinalGross < 0)) throw new OverflowException("Niespójne kwoty pozycji.");
            var exchange = draft.ExchangeRates.SingleOrDefault();
            decimal? vatPln = draft.Currency == "PLN" ? legalVat : null;
            if (draft.Currency != "PLN" && exchange is not null)
            {
                try
                {
                    // A zero-tax result remains representable even when its intermediate PLN base does not fit decimal.
                    vatPln = rate == 0 ? 0m : FinancialMath.RoundRatio(FinancialMath.RoundSum(group.Select(x => x.NetBasis.Ratio(exchange.Rate, exchange.QuotedUnits))), rate, 100m);
                    if (vatPln > FinancialMath.MaxAmount) throw new OverflowException();
                }
                catch (OverflowException) { vatPln = null; }
            }
            foreach (var line in group) line.VatPln = draft.Currency == "PLN" ? line.Vat : null;
            summaries.Add(new(group.Key, aggregate ? (netBasis ? calculationBase : calculationBase - legalVat) : Sum(group.Select(x => x.FinalNet)), legalVat, aggregate ? (netBasis ? calculationBase + legalVat : calculationBase) : Sum(group.Select(x => x.FinalGross)), vatPln,
                new(1, draft.VatMethod, netBasis ? PriceBasis.Net : PriceBasis.Gross, calculationBase, rate)));
        }

        var lines = work.Select(x => new CalculatedInvoiceLine(x.Input.Id, x.Discount, x.GlobalDiscount, draft.GlobalDiscountBasis,
            x.FinalNet, x.Vat, x.FinalGross, x.VatPln, x.Adjustment,
            VatAmountOrigin.PerLineCalculation, x.BaseAdjustment)).ToArray();
        var net = Sum(summaries.Select(x => x.Net)); var vat = Sum(summaries.Select(x => x.Vat)); var gross = Sum(summaries.Select(x => x.Gross)); decimal? pln = null;
        if (summaries.All(x => x.VatPln.HasValue))
        {
            try { pln = Sum(summaries.Select(x => x.VatPln!.Value)); } catch (OverflowException) { }
        }
        if (new[] { net, vat, gross }.Concat(lines.SelectMany(x => new[] { x.Net, x.Vat, x.Gross })).Any(x => x > FinancialMath.MaxAmount)) throw new OverflowException();
        if (pln > FinancialMath.MaxAmount) pln = null;
        var issues = missing.ToList();
        if (pln is null && issues.Count == 0) issues.Add(new("exchangeRates", "ArithmeticRange", "VAT PLN przekracza zakres wymaganych wyników."));
        return new(issues.Count == 0, issues, lines, summaries, net, vat, gross, pln, 0m);
    }

    private static decimal Sum(IEnumerable<decimal> values) => values.Aggregate(0m, (a, b) => checked(a + b));
    private static FinancialMath.ExactValue DiscountAmount(InvoiceDiscount? discount, FinancialMath.ExactValue amount, decimal quantity)
    {
        var value = discount is null ? FinancialMath.ExactValue.From(0m) : discount.Kind == DiscountKind.Amount ? FinancialMath.ExactValue.From(discount.Value!.Value)
            : discount.Kind == DiscountKind.UnitAmount ? FinancialMath.ExactValue.From(quantity).Multiply(FinancialMath.ExactValue.From(discount.Value!.Value)) : amount.Ratio(discount.Value!.Value, 100m);
        if (value.GreaterThan(amount)) throw new SalesInvoiceValidationException([new("discount", "ExceedsBase", "Rabat przekracza wartość podstawy.")]);
        return value;
    }

    private sealed class WorkingLine(SalesInvoiceLineInput input, decimal discount, FinancialMath.ExactValue basis, FinancialMath.ExactValue netBasis)
    {
        public SalesInvoiceLineInput Input { get; } = input;
        public decimal Discount { get; } = discount;
        public FinancialMath.ExactValue Basis { get; } = basis;
        public FinancialMath.ExactValue NetBasis { get; } = netBasis;
        public decimal GlobalDiscount { get; set; }
        public decimal FinalNet { get; set; }
        public decimal Vat { get; set; }
        public decimal FinalGross { get; set; }
        public decimal? VatPln { get; set; }
        public decimal Adjustment { get; set; }
        public decimal BaseAdjustment { get; set; }
    }
}
