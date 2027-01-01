using System.Diagnostics;
using System.Text.Json;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using xKsef.Domain.SalesInvoices;
using xKsef.Infrastructure.Persistence;
using xKsef.Infrastructure.Tenants;

internal static class SellerProfileMeasurements
{
    public static async Task RunAsync(string owner, SqlConnection connection, AppDbContext db, CommandCounter counter)
    {
        var sizes = new[] { 1, 100, 10000 };
        var documents = await db.SalesInvoices.AsNoTracking().Where(i => db.TenantSellerProfiles.Any(p => p.TenantId == i.TenantId))
            .Select(i => new { i.TenantId, i.Id, Lines = db.Set<SalesInvoiceLine>().Count(l => l.TenantId == i.TenantId && l.SalesInvoiceId == i.Id) }).ToArrayAsync();
        var group = documents.GroupBy(x => x.TenantId).Single(g => sizes.All(size => g.Count(x => x.Lines == size) == 1));
        var actor = await db.UserTenants.AsNoTracking().Where(x => x.TenantId == group.Key && x.Role == "Admin").Select(x => x.UserId).SingleAsync();
        var permissions = new TenantPermissionService(new TenantAccessService(db), new TenantPermissionOverrideReader(db), db);
        var repository = new SellerProfileRepository(db, permissions, TimeProvider.System);
        var json = new JsonSerializerOptions(JsonSerializerDefaults.Web);
        var samples = new List<object>(); var commandCounts = new List<int>(); var rounds = new List<long>(); string? canonical = null;
        foreach (var size in sizes) for (var repeat = 1; repeat <= 3; repeat++)
        {
            var document = group.Single(x => x.Lines == size);
            counter.Commands = 0; connection.ResetStatistics(); var clock = Stopwatch.StartNew();
            var profile = await repository.ReadAsync(group.Key, actor);
            clock.Stop(); var statistics = connection.RetrieveStatistics(); var payload = JsonSerializer.Serialize(profile, json);
            if (profile.Status != "Present" || profile.Data?.Name?.Length != 512 || profile.Data.Contacts.Count != 3 || !profile.CanManage || profile.Version is null)
                throw new InvalidOperationException("Expected the maximum synthetic profile created by the real 7A fixture.");
            canonical ??= payload;
            if (payload != canonical) throw new InvalidOperationException("Read changed the profile or its version.");
            var serverRoundtrips = Convert.ToInt64(statistics["ServerRoundtrips"]);
            if (counter.Commands <= 0 || serverRoundtrips <= 0) throw new InvalidOperationException("Actual EF commands and SqlClient protocol statistics are required.");
            commandCounts.Add(counter.Commands); rounds.Add(serverRoundtrips);
            samples.Add(new { document.Id, persistedLines = size, repeat, efCommands = counter.Commands, serverRoundtrips, bytesReceived = statistics["BytesReceived"], bytesSent = statistics["BytesSent"], serializedDtoBytes = System.Text.Encoding.UTF8.GetByteCount(payload), elapsedMs = clock.Elapsed.TotalMilliseconds });
        }
        var constantProtocolCost = commandCounts.Distinct().Count() == 1 && rounds.Distinct().Count() == 1;
        var path = Path.Combine(owner, "seller-profile-sql-cost.json");
        await using var output = new FileStream(path, FileMode.CreateNew, FileAccess.Write, FileShare.None);
        await JsonSerializer.SerializeAsync(output, new { tenant = group.Key, profileVersionUnchanged = true, noDml = true, constantProtocolCost, scope = "Real protected repository source read, native transactions/authorization/locks, independent EF command and SqlClient protocol counters. Existing real documents have 1/100/10000 lines. Source reader has no invoice input and does not read their lines. One local warm host; no SLA or cold-cache claim. Document-size selection queries are outside the measured interval.", samples }, new JsonSerializerOptions { WriteIndented = true });
        if (!constantProtocolCost) throw new InvalidOperationException("Source protocol cost varied; complete samples were preserved.");
        Console.WriteLine($"Seller profile SQL cost: {samples.Count} read-only observations, {commandCounts[0]} EF commands and {rounds[0]} protocol rounds each.");
    }
}
