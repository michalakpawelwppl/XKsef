namespace xKsef.Domain.SalesInvoices.Calculation;

// Business/calculation failures are retained with Draft; technical validation remains separate.
public static class SalesInvoiceCalculationIssues
{
    public static IReadOnlyList<InvoiceValidationIssue> Find(SalesInvoiceDraft draft)
    {
        var issues = new List<InvoiceValidationIssue>();
        void Add(string path, string code, string message) => issues.Add(new(path, code, message));
        void Discount(InvoiceDiscount? discount, FinancialMath.ExactValue? amount, string path)
        {
            if (discount is null) return;
            if (discount.Value is null) { Add(path + ".value", "RequiredForCalculation", "Podaj wartość rabatu."); return; }
            if (discount.Value < 0 || discount.Kind == DiscountKind.Percent && discount.Value > 100) Add(path, "InvalidDiscount", "Nieprawidłowa wartość rabatu.");
            else if (discount.Kind == DiscountKind.Amount && amount is { } basis && FinancialMath.ExactValue.From(discount.Value.Value).GreaterThan(basis)) Add(path, "ExceedsBase", "Rabat przekracza podstawę.");
        }
        foreach (var line in draft.Lines)
        {
            var path = $"lines[{line.Id}]";
            if (line.Quantity <= 0) Add(path + ".quantity", "PositiveQuantityRequired", "Ilość musi być dodatnia do obliczeń.");
            if (line.UnitPrice < 0) Add(path + ".unitPrice", "NonNegativePriceRequired", "Cena nie może być ujemna do obliczeń.");
            FinancialMath.ExactValue? amount = null;
            if (line.Quantity > 0 && line.UnitPrice >= 0)
                amount = FinancialMath.ExactValue.From(line.Quantity.Value).Multiply(FinancialMath.ExactValue.From(line.UnitPrice.Value));
            Discount(line.Discount, amount, path + ".discount");
            if (line.Discount is { Kind: DiscountKind.UnitAmount, Value: >= 0 } unit && line.UnitPrice is >= 0 && unit.Value > line.UnitPrice)
                Add(path + ".discount", "ExceedsBase", "Rabat na jednostkę przekracza cenę jednostkową.");
        }
        Discount(draft.GlobalDiscount, null, "globalDiscount");
        if (draft.GlobalDiscount is { Value: > 0 } && !issues.Any(x => x.Path == "globalDiscount")) Add("globalDiscount", "GlobalDiscountPending4B", "Dokładna alokacja rabatu globalnego wymaga kalkulatora 4B.");
        if (!SalesInvoiceCurrencies.Supports(draft.Currency)) Add("currency", "UnsupportedCurrencyPrecision", "Kalkulator obsługuje wyłącznie waluty FA(3) o standardowej precyzji dwóch miejsc.");
        return issues;
    }
}
