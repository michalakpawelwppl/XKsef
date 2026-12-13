using System.Text.Json;
using System.Text.Json.Nodes;
using xKsef.Application.SalesInvoices.History;
using xKsef.Domain.SalesInvoices;
using xKsef.Domain.SalesInvoices.History;
using xKsef.Infrastructure.Persistence;

namespace xKsef.Tests.Domain;

public sealed class SalesInvoiceHistoryTests
{
    private static readonly DateTimeOffset Now = new(2026, 11, 29, 12, 0, 0, TimeSpan.Zero);
    private static SalesInvoice Invoice() => SalesInvoice.Create(Guid.NewGuid(), new() { Lines = [new() { Id = Guid.NewGuid(), Description = "A", Quantity = 1, UnitPrice = 1.12345678m }, new() { Id = Guid.NewGuid(), Description = "B", Quantity = 2, UnitPrice = 3.12345678m }] }, "actor", Now, new());

    [Fact]
    public void BusinessEventsDoNotCreateSnapshotsForDraftSavesAndRevocationKeepsApprovedSnapshot()
    {
        var invoice = Invoice(); var created = Assert.Single(invoice.PendingHistory); Assert.Equal(SalesInvoiceEventKind.Created, created.Kind); Assert.Null(created.After);
        invoice.UpdateDraft(invoice.ToDraft() with { Notes = "Draft save" }, "actor", Now, new()); Assert.Single(invoice.PendingHistory);
        invoice.Approve(invoice.Revision, "actor", Now, "{}"); var approved = invoice.PendingHistory.Last();
        Assert.Equal(SalesInvoiceEventKind.Approved, approved.Kind); Assert.NotNull(approved.After);
        var image = SalesInvoiceHistoryJson.Read(approved.After!); Assert.Equal(invoice.Lines[0].UnitPrice, image.Data.Lines[0].UnitPrice);
        invoice.Unapprove(invoice.Revision, "actor", Now);
        var revoked = invoice.PendingHistory.Last(); Assert.Equal(SalesInvoiceEventKind.ApprovalRevoked, revoked.Kind);
        Assert.Equal(approved.After, revoked.Before); Assert.Null(revoked.After);
        Assert.Single(invoice.Approvals); Assert.Equal(1, SalesInvoiceHistoryJson.Read(approved.After!).Version);
    }

    [Theory]
    [InlineData("move")]
    [InlineData("edit")]
    [InlineData("add")]
    [InlineData("remove")]
    public void SnapshotComparisonUsesStableLineIdentity(string operation)
    {
        var invoice = Invoice(); var before = SalesInvoiceHistoryJson.Capture(invoice); var input = invoice.ToDraft();
        var changed = operation switch
        {
            "move" => input with { Lines = input.Lines.Reverse().ToArray() },
            "edit" => input with { Lines = input.Lines.Select((x, i) => i == 0 ? x with { Description = "Changed" } : x).ToArray() },
            "add" => input with { Lines = input.Lines.Append(new() { Id = Guid.NewGuid(), Description = "New", Quantity = 1, UnitPrice = 1 }).ToArray() },
            _ => input with { Lines = input.Lines.Skip(1).ToArray() }
        };
        invoice.UpdateDraft(changed, "actor", Now, new());
        var difference = SalesInvoiceSnapshotComparison.Compare(before, SalesInvoiceHistoryJson.Capture(invoice));
        Assert.NotEmpty(difference.Lines);
        Assert.Contains(difference.Lines, x => x.Kind == (operation switch { "move" => "Moved", "edit" => "Changed", "add" => "Added", _ => "Removed" }));
        if (operation == "move") Assert.All(difference.Lines, x => Assert.False(x.DataChanged));
    }

    [Fact]
    public void VersionOneHistoryWithoutReferenceMetadataRemainsReadable()
    {
        var json = SalesInvoiceHistoryJson.Capture(Invoice());
        Assert.False(JsonNode.Parse(json)!["Data"]!.AsObject().ContainsKey("CurrencyReference"));
        var image = SalesInvoiceHistoryJson.Read(json);
        Assert.Null(image.Data.CurrencyReference);
        Assert.All(image.Data.Lines, line => { Assert.Null(line.VatReference); Assert.Null(line.ExemptionReference); });
        var incomplete = JsonNode.Parse(json)!; incomplete["Data"]!.AsObject().Remove("Currency");
        Assert.Throws<JsonException>(() => SalesInvoiceHistoryJson.Read(incomplete.ToJsonString()));
    }

    [Fact]
    public void HistoryRetainsReferenceMetadataWhenPresent()
    {
        var invoice = Invoice(); var draft = invoice.ToDraft();
        var currency = new xKsef.Domain.ReferenceData.ReferenceValueSnapshot(2, "catalog-v2", "PLN", "PLN", "System");
        var vat = new xKsef.Domain.ReferenceData.ReferenceValueSnapshot(2, "catalog-v2", "vat-23", "23", "Explicit");
        invoice.UpdateDraft(draft with { CurrencyReference = currency, Lines = draft.Lines.Select(x => x with { VatReference = vat }).ToArray() }, "actor", Now, new());
        var image = SalesInvoiceHistoryJson.Read(SalesInvoiceHistoryJson.Capture(invoice));
        Assert.Equal(currency, image.Data.CurrencyReference); Assert.All(image.Data.Lines, line => Assert.Equal(vat, line.VatReference));
    }

    [Theory]
    [InlineData("version")]
    [InlineData("missing")]
    [InlineData("unknown")]
    [InlineData("precision")]
    [InlineData("missing-line-input")]
    [InlineData("missing-line-result")]
    [InlineData("missing-total")]
    public void InvalidSnapshotsAreNotReplacedWithDefaults(string fault)
    {
        var json = JsonNode.Parse(SalesInvoiceHistoryJson.Capture(Invoice()))!.AsObject();
        switch (fault)
        {
            case "version": json["Version"] = 99; break;
            case "missing": json.Remove("Data"); break;
            case "unknown": json["UnknownField"] = true; break;
            case "missing-line-input": json["Data"]!["Lines"]![0]!.AsObject().Remove("Quantity"); break;
            case "missing-line-result": json["Lines"]![0]!.AsObject().Remove("Net"); break;
            case "missing-total": json.Remove("Net"); break;
            default: json["Data"]!["Lines"]![0]!["UnitPrice"] = "1.12345678901234567890123456789012345"; break;
        }
        Assert.Throws<JsonException>(() => SalesInvoiceHistoryJson.Read(json.ToJsonString()));
    }

    [Theory]
    [InlineData(false, false, true)]
    [InlineData(true, false, false)]
    [InlineData(false, true, false)]
    public void MigrationHistoryCompatibilityDetectsMissingAndUnknownEntries(bool missing, bool unknown, bool compatible)
    {
        var state = DatabaseMigrationCompatibility.Compare(["A", "B"], missing ? ["A"] : unknown ? ["A", "B", "C"] : ["A", "B"]);
        Assert.Equal(compatible, state.Compatible);
    }
}
