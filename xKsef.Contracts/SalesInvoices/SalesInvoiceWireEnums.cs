using System.Text.Json;
using System.Text.Json.Serialization;

namespace xKsef.Contracts.SalesInvoices;

// Wire names only, not a second domain/status model. SQL numeric identities remain unchanged.
public abstract class SalesInvoiceWireEnumConverter(params (int Code, string Name)[] values) : JsonConverter<int>
{
    public IReadOnlyList<string> Names { get; } = Array.AsReadOnly(values.Select(x => x.Name).ToArray());
    public override int Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType == JsonTokenType.String)
            foreach (var value in values) if (value.Name == reader.GetString()) return value.Code;
        throw new JsonException("Expected a supported enum name.");
    }
    public override void Write(Utf8JsonWriter writer, int value, JsonSerializerOptions options)
    {
        foreach (var entry in values) if (entry.Code == value) { writer.WriteStringValue(entry.Name); return; }
        writer.WriteNumberValue(value); // Invalid typed input can still be sent and rejected by the server reader.
    }
}

public sealed class DiscountKindWireConverter() : SalesInvoiceWireEnumConverter((0, "Percent"), (1, "Amount"), (2, "UnitAmount"));

public sealed class TaxIdentifierKindWireConverter() : SalesInvoiceWireEnumConverter((0, "Nip"), (1, "EuVat"), (2, "Other"), (3, "None"), (4, "InternalId"));

public sealed class SellerInformationStatusWireConverter() : SalesInvoiceWireEnumConverter((1, "Liquidation"), (2, "Restructuring"), (3, "Bankruptcy"), (4, "InheritedBusiness"));

public sealed class QualificationValueWireConverter() : SalesInvoiceWireEnumConverter((0, "Unknown"), (1, "No"), (2, "Yes"));

public sealed class PriceBasisWireConverter() : SalesInvoiceWireEnumConverter((0, "Net"), (1, "Gross"));

public sealed class InvoiceProcedureCodeWireConverter() : SalesInvoiceWireEnumConverter((0, "WSTO_EE"), (1, "IED"), (2, "TT_D"), (3, "I_42"), (4, "I_63"), (5, "B_SPV"), (6, "B_SPV_DOSTAWA"), (7, "B_MPV_PROWIZJA"));

public sealed class ExchangeRateSourceWireConverter() : SalesInvoiceWireEnumConverter((0, "Manual"), (1, "Nbp"), (2, "Ecb"));

public sealed class BankOwnAccountTypeWireConverter() : SalesInvoiceWireEnumConverter((1, "PurchasedReceivables"), (2, "CollectionsForSupplier"), (3, "OwnOperationsNonSettlement"));

public sealed class InvoicePaymentStatusWireConverter() : SalesInvoiceWireEnumConverter((1, "PaidOnce"), (2, "PartiallyPaid"), (3, "FullyPaidInParts"));

public sealed class SalesInvoiceKindWireConverter() : SalesInvoiceWireEnumConverter((0, "Vat"), (1, "Advance"), (2, "Final"), (3, "Correction"), (4, "AdvanceCorrection"), (5, "FinalCorrection"), (6, "Simplified"));

public sealed class SaleDateModeWireConverter() : SalesInvoiceWireEnumConverter((0, "Unknown"), (1, "SameAsIssueDate"), (2, "CommonDate"), (3, "Period"), (4, "PerLine"), (5, "NotDetermined"));

public sealed class VatCalculationMethodWireConverter() : SalesInvoiceWireEnumConverter((0, "PerLineNet"), (1, "PerLineGross"), (2, "ByNetTotals"), (3, "ByGrossTotals"));

public sealed class PdfPresentationLanguageWireConverter() : SalesInvoiceWireEnumConverter((0, "Pl"), (1, "En"), (2, "PlEn"));

public sealed class DocumentStatusWireConverter() : SalesInvoiceWireEnumConverter((0, "Draft"), (1, "Approved"), (2, "Issued"), (3, "Cancelled"));

public sealed class KsefStatusWireConverter() : SalesInvoiceWireEnumConverter((0, "NotRequired"), (1, "Pending"), (2, "Processing"), (3, "Accepted"), (4, "Rejected"), (5, "ActionRequired"));

public sealed class InvoiceIssueModeWireConverter() : SalesInvoiceWireEnumConverter((0, "Online"), (1, "Offline24"), (2, "OfflineMaintenance"), (3, "OfflineFailure"), (4, "TotalFailure"), (5, "OutsideKsef"));

public sealed class VatAmountOriginWireConverter() : SalesInvoiceWireEnumConverter((0, "PerLineCalculation"), (1, "TaxGroupAllocation"));

public sealed class QualificationSourceWireConverter() : SalesInvoiceWireEnumConverter((0, "Unresolved"), (1, "UserProposed"), (2, "UserConfirmed"), (3, "DeterministicRule"));

public sealed class InvoiceTaxTreatmentKindWireConverter() : SalesInvoiceWireEnumConverter((0, "DomesticTaxable"), (1, "DomesticZero"), (2, "IntraCommunitySupplyZero"), (3, "ExportZero"), (4, "Exempt"), (5, "OutsidePolandOther"), (6, "OutsidePolandArticle100Services"), (7, "DomesticReverseCharge"), (8, "UnionOss"), (9, "Margin"));

public sealed class ExemptionBasisKindWireConverter() : SalesInvoiceWireEnumConverter((0, "PolishLaw"), (1, "EuDirective"), (2, "OtherLegalBasis"));

public sealed class InvoiceParticipantRoleWireConverter() : SalesInvoiceWireEnumConverter((0, "Other"), (1, "Factor"), (2, "Recipient"), (3, "OriginalEntity"), (4, "AdditionalBuyer"), (5, "Issuer"), (6, "Payer"), (7, "JstIssuer"), (8, "JstRecipient"), (9, "VatGroupIssuer"), (10, "VatGroupRecipient"), (11, "Employee"));

public sealed class AuthorizedPartyRoleWireConverter() : SalesInvoiceWireEnumConverter((1, "EnforcementAuthority"), (2, "Bailiff"), (3, "TaxRepresentative"));
