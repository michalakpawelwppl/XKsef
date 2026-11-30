using System.Text.Json;
using System.Text.Json.Nodes;
using xKsef.Domain.SalesInvoices.History;

namespace xKsef.Application.SalesInvoices.History;

public sealed record SalesInvoiceLineDifference(Guid Id, string Kind, int? BeforeOrdinal, int? AfterOrdinal, bool DataChanged);
public sealed record SalesInvoiceSnapshotDifference(IReadOnlyList<string> ChangedFields, IReadOnlyList<SalesInvoiceLineDifference> Lines);

public static class SalesInvoiceSnapshotComparison
{
    public static SalesInvoiceSnapshotDifference Compare(string beforeJson, string afterJson)
    {
        var before = SalesInvoiceHistoryJson.Read(beforeJson); var after = SalesInvoiceHistoryJson.Read(afterJson);
        if (before.TenantId != after.TenantId || before.InvoiceId != after.InvoiceId) throw new ArgumentException("Snapshoty muszą należeć do tego samego dokumentu i tenanta.");
        var left = before.Data.Lines.Select((x, i) => (x.Id, Input: x, Ordinal: i + 1)).ToDictionary(x => x.Id);
        var right = after.Data.Lines.Select((x, i) => (x.Id, Input: x, Ordinal: i + 1)).ToDictionary(x => x.Id);
        var leftResults = before.Lines.ToDictionary(x => x.Id); var rightResults = after.Lines.ToDictionary(x => x.Id);
        var lines = new List<SalesInvoiceLineDifference>();
        foreach (var id in left.Keys.Union(right.Keys).Order())
        {
            if (!left.TryGetValue(id, out var old)) { lines.Add(new(id, "Added", null, right[id].Ordinal, true)); continue; }
            if (!right.TryGetValue(id, out var current)) { lines.Add(new(id, "Removed", old.Ordinal, null, true)); continue; }
            var changed = !Same(old.Input, current.Input) || !Same(leftResults[id] with { Ordinal = 0 }, rightResults[id] with { Ordinal = 0 });
            if (changed || old.Ordinal != current.Ordinal) lines.Add(new(id, changed ? "Changed" : "Moved", old.Ordinal, current.Ordinal, changed));
        }
        var fields = new List<string>();
        CompareObjects(JsonNode.Parse(beforeJson), JsonNode.Parse(afterJson), "", fields);
        return new(fields.AsReadOnly(), lines.AsReadOnly());
    }
    private static bool Same<T>(T before, T after) => JsonNode.DeepEquals(JsonSerializer.SerializeToNode(before), JsonSerializer.SerializeToNode(after));
    private static void CompareObjects(JsonNode? before, JsonNode? after, string path, List<string> changes)
    {
        if (path is "Data.Lines" or "Lines") return;
        if (before is JsonObject left && after is JsonObject right)
        {
            foreach (var key in left.Select(x => x.Key).Union(right.Select(x => x.Key)).Order(StringComparer.Ordinal)) CompareObjects(left[key], right[key], path.Length == 0 ? key : path + "." + key, changes);
        }
        else if (!JsonNode.DeepEquals(before, after)) changes.Add(path);
    }
}
