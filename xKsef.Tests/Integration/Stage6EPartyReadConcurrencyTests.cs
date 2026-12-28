using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using xKsef.Domain.SalesInvoices;
using xKsef.Infrastructure.Persistence.Repositories;

namespace xKsef.Tests.Integration;

public sealed partial class TenantAuthorizationTransactionTests
{
    public static IEnumerable<object[]> PartyReadCases()
    {
        foreach (var config in Configurations()) foreach (var foreign in new[] { false, true }) yield return [config[0], config[1], foreign];
    }

    [Theory]
    [MemberData(nameof(PartyReadCases))]
    public async Task Stage6EPartyReadDoesNotWaitForAnotherDocumentsUncommittedParty(bool mars, bool rcsi, bool foreign)
    {
        await using var f = await Database.Create(mars, rcsi); var other = foreign ? await AddTenant(f) : f.Tenant;
        var a = SalesInvoice.Create(f.Tenant, OrdinalDraft() with { Seller = new() { Name = "Held seller" } }, f.User, DateTimeOffset.UtcNow, new());
        var b = SalesInvoice.Create(other, OrdinalDraft() with { Seller = new() { Name = "Independent seller" } }, f.User, DateTimeOffset.UtcNow, new());
        await using (var seed = f.Context()) { await new SalesInvoiceRepository(seed).AddAsync(a, default); await new SalesInvoiceRepository(seed).AddAsync(b, default); }
        // A real uncommitted row lock, on this fixture's owned synthetic database.
        // The independent document must remain readable before releasing the holder.
        await using var holder = new SqlConnection(f.ConnectionString); await holder.OpenAsync(); await using var held = (SqlTransaction)await holder.BeginTransactionAsync();
        await using (var command = holder.CreateCommand())
        {
            command.Transaction = held; command.CommandText = "UPDATE SalesInvoiceParties WITH(ROWLOCK) SET Data=JSON_MODIFY(Data,'$.Name','Uncommitted seller') WHERE TenantId=@tenant AND SalesInvoiceId=@invoice";
            command.Parameters.AddWithValue("@tenant", f.Tenant); command.Parameters.AddWithValue("@invoice", a.Id); Assert.Equal(1, await command.ExecuteNonQueryAsync());
        }
        await using var reader = f.Context(); var read = new SalesInvoiceRepository(reader).GetAsync(other, b.Id, false, default); var independent = true;
        try { await read.WaitAsync(TimeSpan.FromSeconds(5)); }
        catch (TimeoutException) { independent = false; }
        finally { await held.RollbackAsync(); }
        var actual = await read; Assert.NotNull(actual); Assert.Equal("Independent seller", actual.ToDraft().Seller!.Name);
        Assert.Equal(b.Lines.Count, actual.Lines.Count); Assert.Equal(b.RowVersion, actual.RowVersion);
        Assert.True(independent, "An unrelated uncommitted party must not block this document's indexed party read.");
        await using var check = f.Context(); var unchanged = await new SalesInvoiceRepository(check).GetAsync(f.Tenant, a.Id, false, default);
        Assert.Equal("Held seller", unchanged!.ToDraft().Seller!.Name); Assert.Equal(a.RowVersion, unchanged.RowVersion);
    }
}
