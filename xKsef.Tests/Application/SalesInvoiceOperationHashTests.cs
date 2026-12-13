using System.Numerics;
using System.Text.Json;
using xKsef.Application.SalesInvoices.Operations;
using xKsef.Domain.SalesInvoices;
using xKsef.Domain.SalesInvoices.Operations;

namespace xKsef.Tests.Application;

public sealed class SalesInvoiceOperationHashTests
{
    [Fact] public void ReferenceSelectionUsesV3AndCannotReplayUnderAFrozenOlderHash()
    {
        var plain = new SalesInvoiceDraft { Lines = [new() { Id = Guid.NewGuid() }] };
        var selected = plain with { Lines = [plain.Lines[0] with { TaxSelectionOrigin = "Default", ExemptionMode = "Inherit" }] };
        Assert.Equal("sales-invoice/v2", SalesInvoiceOperationHash.VersionFor(Command(plain)));
        Assert.Equal("sales-invoice/v3", SalesInvoiceOperationHash.VersionFor(Command(selected)));
        Assert.NotEqual(SalesInvoiceOperationHash.Compute(Command(selected)), SalesInvoiceOperationHash.Compute(Command(selected with { Lines = [selected.Lines[0] with { TaxSelectionOrigin = "Explicit" }] })));
        Assert.Throws<SalesInvoiceOperationConflictException>(() => SalesInvoiceOperationHash.Compute(Command(selected), "sales-invoice/v2"));
        Assert.Throws<SalesInvoiceOperationConflictException>(() => SalesInvoiceOperationHash.Compute(Command(selected), "sales-invoice/v1"));
    }
    private static SalesInvoiceOperationCommand Command(object parameters) => new(Guid.Parse("448eb3ed-625d-47b5-a559-56c709a7292b"), Guid.Parse("20631d91-80da-4b86-839a-1f933351f77d"), Guid.Parse("c8d7dc3f-60a1-4d26-a218-52fb72d0a0ed"), "actor", SalesInvoiceOperationKind.Create, null, parameters is SalesInvoiceDraft or JsonElement or SalesInvoiceRevisionInput or SalesInvoiceOnlineInput ? parameters : JsonSerializer.SerializeToElement(parameters));
    [Theory]
    [InlineData("1", "1.00")]
    [InlineData("0", "-0.000")]
    [InlineData("100", "1e2")]
    [InlineData("0.000001", "1e-6")]
    [InlineData("123456789012345678901234567890123456789", "123456789012345678901234567890123456789.0")]
    public void JsonFormattingAndPropertyOrderDoNotChangeBusinessHash(string left, string right)
    {
        var a = Command(JsonDocument.Parse("{\"Amount\":" + left + ",\"Name\":\"A\"}").RootElement);
        var b = Command(JsonDocument.Parse("{ \"Name\": \"A\", \"Amount\": " + right + " }").RootElement);
        Assert.Equal(SalesInvoiceOperationHash.Compute(a), SalesInvoiceOperationHash.Compute(b));
    }
    [Fact]
    public void TypedDecimalsNormalizeWithoutLosingPrecisionOrNormalizingBusinessText()
    {
        var quantity = BigInteger.Parse("123456789012345678901234567890");
        var draft = new SalesInvoiceDraft { Notes = "1.00", Lines = [new() { UnitPrice = 1.000m }], Details = new() { PaymentTerms = [new(null, quantity)] } };
        var first = Command(draft);
        Assert.Equal(SalesInvoiceOperationHash.Compute(first), SalesInvoiceOperationHash.Compute(Command(draft with { Lines = [new() { UnitPrice = 1m }] })));
        Assert.NotEqual(SalesInvoiceOperationHash.Compute(first), SalesInvoiceOperationHash.Compute(Command(draft with { Notes = "1" })));
        Assert.NotEqual(SalesInvoiceOperationHash.Compute(first), SalesInvoiceOperationHash.Compute(Command(draft with { Details = new() { PaymentTerms = [new(null, quantity + 1)] } })));

    }
    [Theory]
    [InlineData("kind")]
    [InlineData("invoice")]
    [InlineData("version")]
    [InlineData("line-order")]
    [InlineData("amount")]
    [InlineData("null")]
    public void BusinessDifferencesRemainSignificant(string difference)
    {
        var first = Command(new { Lines = new[] { 1, 2 }, Amount = 1.12345678m });
        var second = difference switch
        {
            "kind" => first with { Kind = SalesInvoiceOperationKind.Approve },
            "invoice" => first with { InvoiceId = Guid.NewGuid() },
            "version" => first with { ExpectedVersion = new byte[8] },
            "line-order" => first with { Parameters = JsonSerializer.SerializeToElement(new { Lines = new[] { 2, 1 }, Amount = 1.12345678m }) },
            "null" => first with { Parameters = JsonSerializer.SerializeToElement(new { Lines = new[] { 1, 2 }, Amount = (decimal?)null }) },
            _ => first with { Parameters = JsonSerializer.SerializeToElement(new { Lines = new[] { 1, 2 }, Amount = 1.12345679m }) }
        };
        Assert.NotEqual(SalesInvoiceOperationHash.Compute(first), SalesInvoiceOperationHash.Compute(second));
    }
    [Fact]
    public void DraftNormalizationUsesDomainCurrencyRulesButRetainsBusinessTextAndLineOrder()
    {
        var draft = new SalesInvoiceDraft { Currency = " pln ", Notes = " A ", Lines = [new() { Id = Guid.NewGuid(), Quantity = 1.00m, UnitPrice = 10.000m }, new() { Id = Guid.NewGuid(), Quantity = 2, UnitPrice = 20 }] };
        var command = Command(draft);
        Assert.Equal(SalesInvoiceOperationHash.Compute(command), SalesInvoiceOperationHash.Compute(command with { Parameters = draft with { Currency = "PLN" } }));
        Assert.NotEqual(SalesInvoiceOperationHash.Compute(command), SalesInvoiceOperationHash.Compute(command with { Parameters = draft with { Notes = "A" } }));
        Assert.NotEqual(SalesInvoiceOperationHash.Compute(command), SalesInvoiceOperationHash.Compute(command with { Parameters = draft with { Lines = draft.Lines.Reverse().ToArray() } }));
    }
    [Fact]
    public void DuplicateJsonKeysAreRejectedInsteadOfChoosingOneValue()
        => Assert.Throws<ArgumentException>(() => SalesInvoiceOperationHash.Compute(Command(JsonDocument.Parse("{\"Value\":1,\"Value\":2}").RootElement)));
    [Theory]
    [InlineData("model")]
    [InlineData("participants")]
    [InlineData("null-participant")]
    [InlineData("lines")]
    [InlineData("rates")]
    [InlineData("details")]
    [InlineData("fa3")]
    [InlineData("null-currency")]
    [InlineData("empty-currency")]
    [InlineData("notes")]
    [InlineData("empty-id")]
    public void InvalidAndIncompleteInputsAreHashableAndRemainDistinct(string field)
    {
        var valid = new SalesInvoiceDraft { ModelVersion = 2, IssuePlace = "X" };
        var invalid = field switch
        {
            "model" => valid with { ModelVersion = 0 }, "participants" => valid with { Participants = null! },
            "null-participant" => valid with { Participants = [null!] }, "lines" => valid with { Lines = null! },
            "rates" => valid with { ExchangeRates = null! }, "details" => valid with { Details = null! },
            "fa3" => valid with { Fa3 = null! }, "null-currency" => valid with { Currency = null! },
            "empty-currency" => valid with { Currency = "" }, "notes" => valid with { Notes = "" },
            _ => valid with { NumberSeriesId = Guid.Empty }
        };
        Assert.NotEqual(SalesInvoiceOperationHash.Compute(Command(valid)), SalesInvoiceOperationHash.Compute(Command(invalid)));
        Assert.NotEqual(SalesInvoiceOperationHash.Compute(Command(valid with { Currency = null! })), SalesInvoiceOperationHash.Compute(Command(valid with { Currency = "" })));
    }

    [Theory]
    [InlineData(SalesInvoiceOperationKind.Approve)]
    [InlineData(SalesInvoiceOperationKind.Unapprove)]
    public void RevisionAndExpectedVersionBothAffectTransitionHash(SalesInvoiceOperationKind kind)
    {
        var command = Command(new SalesInvoiceRevisionInput(1)) with { Kind = kind, ExpectedVersion = new byte[8] };
        Assert.NotEqual(SalesInvoiceOperationHash.Compute(command), SalesInvoiceOperationHash.Compute(command with { Parameters = new SalesInvoiceRevisionInput(2) }));
        Assert.NotEqual(SalesInvoiceOperationHash.Compute(command), SalesInvoiceOperationHash.Compute(command with { ExpectedVersion = [1, 0, 0, 0, 0, 0, 0, 0] }));
    }

    [Theory]
    [InlineData("approval")]
    [InlineData("null-retry")]
    [InlineData("cause")]
    [InlineData("date")]
    [InlineData("number")]
    public void EveryOnlineInputFieldAffectsHash(string field)
    {
        var input = new SalesInvoiceOnlineInput(Guid.Parse("11111111-1111-1111-1111-111111111111"), new(InvoiceRetryCause.Technical, true));
        var changed = field switch
        {
            "approval" => input with { ApprovalId = Guid.Empty }, "null-retry" => input with { Retry = null },
            "cause" => input with { Retry = input.Retry! with { Cause = InvoiceRetryCause.Business } },
            "date" => input with { Retry = input.Retry! with { DateRevalidated = false } },
            _ => input with { Retry = input.Retry! with { NumberConflictResolved = true } }
        };
        var command = Command(input) with { Kind = SalesInvoiceOperationKind.OnlineIssuance };
        Assert.NotEqual(SalesInvoiceOperationHash.Compute(command), SalesInvoiceOperationHash.Compute(command with { Parameters = changed }));
    }

    [Fact]
    public void HistoricalVersionIsExplicitAndUnknownVersionIsRejected()
    {
        var command = Command(new SalesInvoiceDraft());
        Assert.NotEqual(SalesInvoiceOperationHash.Compute(command), SalesInvoiceOperationHash.Compute(command, "sales-invoice/v1"));
        Assert.Equal("UnsupportedHashVersion", Assert.Throws<SalesInvoiceOperationConflictException>(() => SalesInvoiceOperationHash.Compute(command, "future/unknown")).Code);
        // A CLR wrapper with extra properties cannot silently extend the frozen input graph.
        Assert.Throws<ArgumentException>(() => SalesInvoiceOperationHash.Compute(command with { Parameters = new { Draft = new SalesInvoiceDraft(), FutureProperty = 1 } }));
    }

    [Theory]
    [InlineData(0, "360ADA489B90DFCB953970FE68734DB0BABF5DE064D2B229904D78D2CEF5F186")]
    [InlineData(1, "14E3860B106202A08E33A6B91C293F48E8F257C2FE3E12B9913E4E763D5B9E9E")]
    [InlineData(2, "8A49AB77E29A30D73B000C688E619A9FBE397E5673CDAF27F04484691D8D77B3")]
    [InlineData(3, "D2DC43FB651157FCF5532779C4EEE393C8F09A02537B5EB6E89E8B7CDCE0FD8C")]
    [InlineData(4, "D3544203AAA22611D50EE159F5B949C721ED3B2E6AE1B18B9C2AABC3E785BF88")]
    public void FrozenV1MatchesIndependentLiteralSha256Vectors(int vector, string expected)
    {
        // Digests prepared outside this implementation with Node crypto over independently specified,
        // ordinally sorted JSON. No expected digest is calculated by production code in this test.
        var command = Command(new SalesInvoiceRevisionInput(42)) with { Kind = SalesInvoiceOperationKind.Approve, ExpectedVersion = [0, 1, 2, 3, 4, 5, 6, 7] };
        if (vector == 1) command = command with { Kind = SalesInvoiceOperationKind.Unapprove };
        if (vector == 2) command = command with { Kind = SalesInvoiceOperationKind.OnlineIssuance, Parameters = new SalesInvoiceOnlineInput(Guid.Parse("11111111-1111-1111-1111-111111111111"), new(InvoiceRetryCause.Technical, true, false)) };
        if (vector >= 3) command = command with { Kind = SalesInvoiceOperationKind.Create, ExpectedVersion = null, Parameters = new SalesInvoiceDraft
        {
            ModelVersion = 0, IssuePlace = null, SaleDateMode = null, SalePeriod = null, Participants = null!, Fa3 = null!, NumberSeriesId = null, Kind = 0,
            PlannedIssueDate = null, SaleDate = null, Currency = "PLN", VatMethod = 0, GlobalDiscount = null, GlobalDiscountBasis = 0, PdfLanguage = 0,
            Notes = null, Seller = null, Buyer = null, ExchangeRates = null!, Details = null!, Lines = [new()
            {
                Id = Guid.Empty, Description = null, Unit = null, Quantity = 1.000001m, UnitPrice = 1.12345678m, PriceBasis = 0, TaxCode = "23", Discount = null,
                ProductCode = null, Gtin = null, Pkwiu = null, Cn = null, Gtu = null, SaleDate = null, TaxTreatment = null, ExemptionBasis = null,
                Procedure = null, Pkob = null, Annex15 = null!, ExciseAmount = null
            }]
        } };
        if (vector == 4) command = command with { Parameters = ((SalesInvoiceDraft)command.Parameters) with { Details = new()
        {
            Version = 0, PaymentStatus = null, PaymentDate = null, PartialPayments = null!, CashDiscount = null, PaymentLink = null, KsefPaymentId = null,
            Settlement = null, PaymentMethod = null, OtherPaymentDescription = null, BankAccounts = null!, FactorBankAccounts = null!, AdditionalDescriptions = null!,
            PaymentTerms = [new(null, BigInteger.Parse("123456789012345678901234567890123456789"), "days", null)]
        } } };
        Assert.Equal(expected, Convert.ToHexString(SalesInvoiceOperationHash.Compute(command, "sales-invoice/v1")));
    }
    [Theory]
    [InlineData(4, 0, null, false, "BC291B245C8A18C2E98223486F741917C1AB822491643CF3A4E94FED50DFAD38")]
    [InlineData(5, 42, "0001020304050607", false, "D76450DDCEE55C783B97D1870C7B1F6305622421E5EA1D02DE3EDA62C35814DE")]
    [InlineData(5, 43, "0001020304050607", false, "E523911E5378248DCC3CD5F36156AA7A0CAB6E0BD96774D739B31812552004E9")]
    [InlineData(5, 42, "0101020304050607", false, "CB0F41907BC28BB8DEB3A1EE96A479ADB4DF1455DFEBDAAEEA56B0BEFCC044E5")]
    [InlineData(4, 0, null, true, "021C845ACEC8F7542E392E086AA24B03CED5F81F3FB0F730C7CBC19E70D0987A")]
    public void FrozenV2MatchesIndependentCombinedCommandVectors(int kind, int revision, string? versionHex, bool emptyParticipants, string expected)
    {
        // Independently calculated with Node crypto + ordinal JSON writer, not production code.
        // Exact input inventory, inner/outer preimages and reproduction are documented in the implementation plan.
        var data = new SalesInvoiceDraft
        {
            ModelVersion = 0, IssuePlace = null, SaleDateMode = null, SalePeriod = null, Participants = emptyParticipants ? [] : null!, Fa3 = null!, NumberSeriesId = null, Kind = 0,
            PlannedIssueDate = null, SaleDate = null, Currency = "PLN", VatMethod = 0, GlobalDiscount = null, GlobalDiscountBasis = 0, PdfLanguage = 0,
            Notes = null, Seller = null, Buyer = null, Lines = null!, ExchangeRates = null!, Details = null!
        };
        var command = Command(new SalesInvoiceRevisionInput(0)) with { Kind = (SalesInvoiceOperationKind)kind, ExpectedVersion = versionHex is null ? null : Convert.FromHexString(versionHex), Parameters = new SalesInvoiceSaveApproveInput(data, revision) };
        Assert.Equal(expected, Convert.ToHexString(SalesInvoiceOperationHash.Compute(command, "sales-invoice/v2")));
    }

    [Fact]
    public void CompletedOutcomeCannotBeRewrittenAndIdentityMustMatch()
    {
        var command = Command(new { }); var invoice = SalesInvoice.Create(command.TenantId, new(), "actor", DateTimeOffset.UtcNow, new(), invoiceId: command.InvoiceId);
        var operation = new SalesInvoiceOperation(command.TenantId, command.OperationId, command.InvoiceId, command.Kind, "actor", "Name", SalesInvoiceOperationHash.Version, SalesInvoiceOperationHash.Compute(command), DateTimeOffset.UtcNow);
        Assert.Throws<InvalidOperationException>(() => operation.Record(SalesInvoice.Create(Guid.NewGuid(), new(), "actor", DateTimeOffset.UtcNow, new()), null, true, "Created", DateTimeOffset.UtcNow));
        operation.Record(invoice, null, true, "Created", DateTimeOffset.UtcNow);
        Assert.Throws<InvalidOperationException>(() => operation.Record(invoice, null, true, "Changed", DateTimeOffset.UtcNow));
    }
}
