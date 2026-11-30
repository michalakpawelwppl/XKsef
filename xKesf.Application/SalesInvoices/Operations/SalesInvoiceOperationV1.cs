using xKsef.Domain.SalesInvoices;

namespace xKsef.Application.SalesInvoices.Operations;

// Frozen v1 field inventory. Never add fields here when extending the domain; introduce a new hash version instead.
// No domain Normalize(), default construction, JSON attributes or runtime model serialization participates.
internal static class SalesInvoiceOperationV1
{
    private static object? Value(object? value) => value switch
    {
        SalesInvoiceDraft x => Project(x),
        SalesInvoicePartyData x => Project(x),
        InvoiceAddress x => Project(x),
        InvoiceContact x => Project(x),
        SalesInvoiceLineInput x => Project(x),
        InvoiceDiscount x => Project(x),
        ExchangeRateData x => Project(x),
        SalesInvoiceDetailsData x => Project(x),
        InvoicePaymentTerm x => Project(x),
        InvoiceBankAccount x => Project(x),
        InvoiceAdditionalDescription x => Project(x),
        InvoiceSalePeriodData x => Project(x),
        QualificationDecisionData x => Project(x),
        InvoiceQualificationsData x => Project(x),
        InvoiceTaxTreatmentData x => Project(x),
        InvoiceExemptionBasisData x => Project(x),
        InvoiceParticipantData x => Project(x),
        InvoiceAuthorizedPartyData x => Project(x),
        SalesInvoiceFa3Data x => Project(x),
        InvoicePartialPayment x => Project(x),
        InvoiceCashDiscount x => Project(x),
        InvoiceSettlementData x => Project(x),
        InvoiceSettlementEntry x => Project(x),
        System.Collections.IEnumerable xs when value is not string => xs.Cast<object?>().Select(Value).ToArray(),
        _ => value
    };

    private static object Project(SalesInvoiceDraft x) => new Dictionary<string, object?>
    {
        ["ModelVersion"] = Value(x.ModelVersion),
        ["IssuePlace"] = Value(x.IssuePlace),
        ["SaleDateMode"] = Value(x.SaleDateMode),
        ["SalePeriod"] = Value(x.SalePeriod),
        ["Participants"] = Value(x.Participants),
        ["Fa3"] = Value(x.Fa3),
        ["NumberSeriesId"] = Value(x.NumberSeriesId),
        ["Kind"] = Value(x.Kind),
        ["PlannedIssueDate"] = Value(x.PlannedIssueDate),
        ["SaleDate"] = Value(x.SaleDate),
        ["Currency"] = x.Currency is null ? null : x.Currency.Trim().ToUpperInvariant(),
        ["VatMethod"] = Value(x.VatMethod),
        ["GlobalDiscount"] = Value(x.GlobalDiscount),
        ["GlobalDiscountBasis"] = Value(x.GlobalDiscountBasis),
        ["PdfLanguage"] = Value(x.PdfLanguage),
        ["Notes"] = Value(x.Notes),
        ["Seller"] = Value(x.Seller),
        ["Buyer"] = Value(x.Buyer),
        ["Lines"] = Value(x.Lines),
        ["ExchangeRates"] = Value(x.ExchangeRates),
        ["Details"] = Value(x.Details),
    };

    private static object Project(SalesInvoicePartyData x) => new Dictionary<string, object?>
    {
        ["Name"] = Value(x.Name),
        ["IdentifierKind"] = Value(x.IdentifierKind),
        ["Identifier"] = Value(x.Identifier),
        ["IdentifierCountryCode"] = Value(x.IdentifierCountryCode),
        ["Address"] = Value(x.Address),
        ["CorrespondenceAddress"] = Value(x.CorrespondenceAddress),
        ["Contacts"] = Value(x.Contacts),
        ["SourceContractorId"] = Value(x.SourceContractorId),
        ["Eori"] = Value(x.Eori),
        ["BuyerLinkKey"] = Value(x.BuyerLinkKey),
        ["CustomerNumber"] = Value(x.CustomerNumber),
        ["SellerStatus"] = Value(x.SellerStatus),
        ["TaxpayerStatus"] = Value(x.TaxpayerStatus),
        ["PlPrefix"] = Value(x.PlPrefix),
    };

    private static object Project(InvoiceAddress x) => new Dictionary<string, object?>
    {
        ["CountryCode"] = Value(x.CountryCode),
        ["Line1"] = Value(x.Line1),
        ["Line2"] = Value(x.Line2),
        ["Gln"] = Value(x.Gln),
    };

    private static object Project(InvoiceContact x) => new Dictionary<string, object?>
    {
        ["Email"] = Value(x.Email),
        ["Phone"] = Value(x.Phone),
    };

    private static object Project(SalesInvoiceLineInput x) => new Dictionary<string, object?>
    {
        ["Id"] = Value(x.Id),
        ["Description"] = Value(x.Description),
        ["Unit"] = Value(x.Unit),
        ["Quantity"] = Value(x.Quantity),
        ["UnitPrice"] = Value(x.UnitPrice),
        ["PriceBasis"] = Value(x.PriceBasis),
        ["TaxCode"] = Value(x.TaxCode),
        ["Discount"] = Value(x.Discount),
        ["ProductCode"] = Value(x.ProductCode),
        ["Gtin"] = Value(x.Gtin),
        ["Pkwiu"] = Value(x.Pkwiu),
        ["Cn"] = Value(x.Cn),
        ["Gtu"] = Value(x.Gtu),
        ["SaleDate"] = Value(x.SaleDate),
        ["TaxTreatment"] = Value(x.TaxTreatment),
        ["ExemptionBasis"] = Value(x.ExemptionBasis),
        ["Procedure"] = Value(x.Procedure),
        ["Pkob"] = Value(x.Pkob),
        ["Annex15"] = Value(x.Annex15),
        ["ExciseAmount"] = Value(x.ExciseAmount),
    };

    private static object Project(InvoiceDiscount x) => new Dictionary<string, object?>
    {
        ["Kind"] = Value(x.Kind),
        ["Value"] = Value(x.Value),
    };

    private static object Project(ExchangeRateData x) => new Dictionary<string, object?>
    {
        ["Id"] = Value(x.Id),
        ["FromCurrency"] = Value(x.FromCurrency),
        ["ToCurrency"] = Value(x.ToCurrency),
        ["Rate"] = Value(x.Rate),
        ["QuotedUnits"] = Value(x.QuotedUnits),
        ["OriginalRate"] = Value(x.OriginalRate),
        ["Source"] = Value(x.Source),
        ["SourceReference"] = Value(x.SourceReference),
        ["RateDate"] = Value(x.RateDate),
        ["ReferenceDate"] = Value(x.ReferenceDate),
        ["SelectionRule"] = Value(x.SelectionRule),
        ["RetrievedAt"] = Value(x.RetrievedAt),
        ["IsManualOverride"] = Value(x.IsManualOverride),
        ["OverrideReason"] = Value(x.OverrideReason),
        ["OriginalSnapshotId"] = Value(x.OriginalSnapshotId),
    };

    private static object Project(SalesInvoiceDetailsData x) => new Dictionary<string, object?>
    {
        ["PaymentStatus"] = Value(x.PaymentStatus),
        ["PaymentDate"] = Value(x.PaymentDate),
        ["PartialPayments"] = Value(x.PartialPayments),
        ["CashDiscount"] = Value(x.CashDiscount),
        ["PaymentLink"] = Value(x.PaymentLink),
        ["KsefPaymentId"] = Value(x.KsefPaymentId),
        ["Settlement"] = Value(x.Settlement),
        ["Version"] = Value(x.Version),
        ["PaymentMethod"] = Value(x.PaymentMethod),
        ["OtherPaymentDescription"] = Value(x.OtherPaymentDescription),
        ["PaymentTerms"] = Value(x.PaymentTerms),
        ["BankAccounts"] = Value(x.BankAccounts),
        ["FactorBankAccounts"] = Value(x.FactorBankAccounts),
        ["AdditionalDescriptions"] = Value(x.AdditionalDescriptions),
    };

    private static object Project(InvoicePaymentTerm x) => new Dictionary<string, object?>
    {
        ["DueDate"] = Value(x.DueDate),
        ["Quantity"] = Value(x.Quantity),
        ["Unit"] = Value(x.Unit),
        ["StartingEvent"] = Value(x.StartingEvent),
    };

    private static object Project(InvoiceBankAccount x) => new Dictionary<string, object?>
    {
        ["Number"] = Value(x.Number),
        ["Swift"] = Value(x.Swift),
        ["BankName"] = Value(x.BankName),
        ["Description"] = Value(x.Description),
        ["BankOwnAccountType"] = Value(x.BankOwnAccountType),
    };

    private static object Project(InvoiceAdditionalDescription x) => new Dictionary<string, object?>
    {
        ["Key"] = Value(x.Key),
        ["Value"] = Value(x.Value),
        ["LineId"] = Value(x.LineId),
    };

    private static object Project(InvoiceSalePeriodData x) => new Dictionary<string, object?>
    {
        ["From"] = Value(x.From),
        ["To"] = Value(x.To),
        ["Version"] = Value(x.Version),
    };

    private static object Project(QualificationDecisionData x) => new Dictionary<string, object?>
    {
        ["Value"] = Value(x.Value),
        ["SuggestedValue"] = Value(x.SuggestedValue),
        ["Source"] = Value(x.Source),
        ["Reason"] = Value(x.Reason),
        ["RuleCode"] = Value(x.RuleCode),
        ["RuleVersion"] = Value(x.RuleVersion),
        ["InputFingerprint"] = Value(x.InputFingerprint),
        ["ProposedBy"] = Value(x.ProposedBy),
        ["ProposedAt"] = Value(x.ProposedAt),
        ["ConfirmedBy"] = Value(x.ConfirmedBy),
        ["ConfirmedAt"] = Value(x.ConfirmedAt),
    };

    private static object Project(InvoiceQualificationsData x) => new Dictionary<string, object?>
    {
        ["CashAccounting"] = Value(x.CashAccounting),
        ["SelfBilling"] = Value(x.SelfBilling),
        ["ReverseCharge"] = Value(x.ReverseCharge),
        ["SplitPayment"] = Value(x.SplitPayment),
        ["HasExemptSales"] = Value(x.HasExemptSales),
        ["HasMarginSales"] = Value(x.HasMarginSales),
        ["HasNewMeansOfTransport"] = Value(x.HasNewMeansOfTransport),
        ["Article42Paragraph5Applies"] = Value(x.Article42Paragraph5Applies),
        ["TriangularTransaction"] = Value(x.TriangularTransaction),
        ["ConcernsJstUnit"] = Value(x.ConcernsJstUnit),
        ["ConcernsVatGroupMember"] = Value(x.ConcernsVatGroupMember),
        ["InvoiceForReceipt"] = Value(x.InvoiceForReceipt),
        ["RelatedParties"] = Value(x.RelatedParties),
        ["ExciseRefund"] = Value(x.ExciseRefund),
    };

    private static object Project(InvoiceTaxTreatmentData x) => new Dictionary<string, object?>
    {
        ["Version"] = Value(x.Version),
        ["Kind"] = Value(x.Kind),
        ["DomesticRateCode"] = Value(x.DomesticRateCode),
        ["ForeignVatRate"] = Value(x.ForeignVatRate),
        ["TaxCountryCode"] = Value(x.TaxCountryCode),
    };

    private static object Project(InvoiceExemptionBasisData x) => new Dictionary<string, object?>
    {
        ["Version"] = Value(x.Version),
        ["Kind"] = Value(x.Kind),
        ["Text"] = Value(x.Text),
    };

    private static object Project(InvoiceParticipantData x) => new Dictionary<string, object?>
    {
        ["Id"] = Value(x.Id),
        ["Role"] = Value(x.Role),
        ["OtherRoleDescription"] = Value(x.OtherRoleDescription),
        ["SharePercent"] = Value(x.SharePercent),
        ["Party"] = Value(x.Party),
    };

    private static object Project(InvoiceAuthorizedPartyData x) => new Dictionary<string, object?>
    {
        ["Role"] = Value(x.Role),
        ["Party"] = Value(x.Party),
    };

    private static object Project(SalesInvoiceFa3Data x) => new Dictionary<string, object?>
    {
        ["Version"] = Value(x.Version),
        ["WarehouseDocumentNumbers"] = Value(x.WarehouseDocumentNumbers),
        ["Qualifications"] = Value(x.Qualifications),
        ["AuthorizedParty"] = Value(x.AuthorizedParty),
    };

    private static object Project(InvoicePartialPayment x) => new Dictionary<string, object?>
    {
        ["Amount"] = Value(x.Amount),
        ["PaymentDate"] = Value(x.PaymentDate),
        ["PaymentMethod"] = Value(x.PaymentMethod),
        ["OtherPaymentDescription"] = Value(x.OtherPaymentDescription),
    };

    private static object Project(InvoiceCashDiscount x) => new Dictionary<string, object?>
    {
        ["Conditions"] = Value(x.Conditions),
        ["AmountDescription"] = Value(x.AmountDescription),
    };

    private static object Project(InvoiceSettlementData x) => new Dictionary<string, object?>
    {
        ["Charges"] = Value(x.Charges),
        ["Deductions"] = Value(x.Deductions),
    };

    private static object Project(InvoiceSettlementEntry x) => new Dictionary<string, object?>
    {
        ["Amount"] = Value(x.Amount),
        ["Reason"] = Value(x.Reason),
    };

    public static object? Parameters(object? value) => value switch
    {
        SalesInvoiceDraft x => Project(x),
        SalesInvoiceRevisionInput x => new Dictionary<string, object?> { ["Revision"] = x.Revision },
        SalesInvoiceOnlineInput x => new Dictionary<string, object?> { ["ApprovalId"] = x.ApprovalId, ["Retry"] = x.Retry is null ? null : new Dictionary<string, object?>
        { ["Cause"] = (int)x.Retry.Cause, ["DateRevalidated"] = x.Retry.DateRevalidated, ["NumberConflictResolved"] = x.Retry.NumberConflictResolved } },
        System.Text.Json.JsonElement x => x, // Explicit JSON input, used by internal diagnostics/tests; no live CLR serialization.
        null => null,
        _ => throw new ArgumentException("Unsupported v1 operation input.")
    };
}

public sealed record SalesInvoiceRevisionInput(int Revision);
public sealed record SalesInvoiceOnlineInput(Guid ApprovalId, OnlineRetryPermission? Retry);
