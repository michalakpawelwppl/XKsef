namespace xKsef.Domain.SalesInvoices.Calculation;

// Business/calculation failures are retained with Draft; technical validation remains separate.
public static class SalesInvoiceCalculationIssues
{
    public static IReadOnlyList<InvoiceValidationIssue> Find(SalesInvoiceDraft draft)
    {
        var issues = new List<InvoiceValidationIssue>();
        void Add(string path, string code, string message) => issues.Add(new(path, code, message));
        void Discount(InvoiceDiscount? discount, decimal? amount, string path)
        {
            if (discount is null) return;
            if (discount.Value < 0 || discount.Kind == DiscountKind.Percent && discount.Value > 100) Add(path, "InvalidDiscount", "Nieprawidłowa wartość rabatu.");
            else if (discount.Kind == DiscountKind.UnitAmount) Add(path, "UnitDiscountPending4B", "Obliczanie rabatu na jednostkę wymaga kalkulatora 4B.");
            else if (discount.Kind == DiscountKind.Amount && amount is not null && discount.Value > amount) Add(path, "ExceedsBase", "Rabat przekracza podstawę.");
        }
        foreach (var line in draft.Lines)
        {
            var path = $"lines[{line.Id}]";
            if (line.Quantity <= 0) Add(path + ".quantity", "PositiveQuantityRequired", "Ilość musi być dodatnia do obliczeń.");
            if (line.UnitPrice < 0) Add(path + ".unitPrice", "NonNegativePriceRequired", "Cena nie może być ujemna do obliczeń.");
            decimal? amount = null;
            if (line.Quantity > 0 && line.UnitPrice >= 0)
                try { amount = FinancialMath.Multiply(line.Quantity.Value, line.UnitPrice.Value); }
                catch (OverflowException) { Add(path, "ArithmeticRange", "Wynik pozycji przekracza zakres obliczeń."); }
            Discount(line.Discount, amount, path + ".discount");
        }
        Discount(draft.GlobalDiscount, null, "globalDiscount");
        if (draft.GlobalDiscount is { Value: > 0 } && !issues.Any(x => x.Path == "globalDiscount")) Add("globalDiscount", "GlobalDiscountPending4B", "Dokładna alokacja rabatu globalnego wymaga kalkulatora 4B.");
        if (draft.Currency != "PLN") Add("exchangeRates", "VatPlnPending4B", "Docelowe obliczenie VAT PLN wymaga kalkulatora 4B.");
        return issues;
    }
}
