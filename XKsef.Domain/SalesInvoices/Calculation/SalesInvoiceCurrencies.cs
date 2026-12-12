namespace xKsef.Domain.SalesInvoices.Calculation;

// ISO 4217 list-one.xml (SIX), published 2026-09-17, intersected with the FA(3) vocabulary.
// A calculator capability list, not the future central currency dictionary.
public static class SalesInvoiceCurrencies
{
    private static readonly HashSet<string> TwoDecimals = "AED AFN ALL AMD AOA ARS AUD AWG AZN BAM BBD BDT BMD BND BOB BOV BRL BSD BTN BWP BYN BZD CAD CDF CHE CHF CHW CNY COP COU CRC CUP CVE CZK DKK DOP DZD EGP ERN ETB EUR FJD FKP GBP GEL GHS GIP GMD GTQ GYD HKD HNL HTG HUF IDR ILS INR IRR JMD KES KGS KHR KPW KYD KZT LAK LBP LKR LRD LSL MAD MDL MGA MKD MMK MNT MOP MRU MUR MVR MWK MXN MXV MYR MZN NAD NGN NIO NOK NPR NZD PAB PEN PGK PHP PKR PLN QAR RON RSD RUB SAR SBD SCR SDG SEK SGD SHP SOS SRD SSP STN SVC SYP SZL THB TJS TMT TOP TRY TTD TWD TZS UAH USD USN UYU UZS VES WST XCD XCG YER ZAR ZMW".Split(' ').ToHashSet(StringComparer.Ordinal);
    public static bool Supports(string currency) => TwoDecimals.Contains(currency);
    public static IReadOnlyCollection<string> Supported => TwoDecimals.ToArray();
}
