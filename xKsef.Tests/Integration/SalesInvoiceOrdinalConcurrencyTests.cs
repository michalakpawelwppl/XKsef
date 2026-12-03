using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;
using xKsef.Domain.SalesInvoices;
using xKsef.Infrastructure.Persistence;
using xKsef.Infrastructure.Persistence.Repositories;

namespace xKsef.Tests.Integration;

public sealed partial class TenantAuthorizationTransactionTests
{
    public static IEnumerable<object[]> OrdinalConcurrencyCases()
    {
        foreach (var configuration in Configurations()) foreach (var foreign in new[] { false, true }) foreach (var stage in new[] { false, true })
            yield return [configuration[0], configuration[1], foreign, stage];
    }
    [Theory]
    [MemberData(nameof(OrdinalConcurrencyCases))]
    public async Task Opt1IndependentPopulatedDocumentsCanCommitWhileOtherTransactionIsOpen(bool mars, bool rcsi, bool foreign, bool stage)
    {
        await using var f = await Database.Create(mars, rcsi); var other = foreign ? await AddTenant(f) : f.Tenant;
        var a = SalesInvoice.Create(f.Tenant, OrdinalDraft(), f.User, DateTimeOffset.UtcNow, new());
        var b = SalesInvoice.Create(other, OrdinalDraft(), f.User, DateTimeOffset.UtcNow, new());
        await using (var seed = f.Context()) { await new SalesInvoiceRepository(seed).AddAsync(a, default); await new SalesInvoiceRepository(seed).AddAsync(b, default); }
        await using var one = f.Context(); await using var two = f.Context();
        await two.Database.OpenConnectionAsync(); var secondSession = await two.Database.SqlQuery<int>($"SELECT CONVERT(int,@@SPID) AS Value").SingleAsync();
        await using var parent = await TenantAuthorizationTransactions.BeginBusinessAsync(one, f.Tenant, [a.Id]);
        async Task Write(AppDbContext db, SalesInvoice original)
        {
            var repository = new SalesInvoiceRepository(db); var current = (await repository.GetAsync(original.TenantId, original.Id, true, default))!;
            var draft = current.ToDraft();
            if (stage) draft = draft with { Lines = draft.Lines.Reverse().ToArray(), Participants = draft.Participants.Reverse().ToArray() };
            current.UpdateDraft(draft, f.User, DateTimeOffset.UtcNow, new()); await repository.SaveAsync(current, original.RowVersion, default);
        }
        await Write(one, a); Task? second = null;
        try
        {
            second = Write(two, b);
            try { await second.WaitAsync(TimeSpan.FromSeconds(5)); }
            catch (TimeoutException)
            {
                await using var observer = new SqlConnection(f.ConnectionString); await observer.OpenAsync(); await using var command = observer.CreateCommand();
                command.CommandText = "SELECT (SELECT r.wait_type,r.wait_resource,r.blocking_session_id,t.text,p.query_plan FROM sys.dm_exec_requests r CROSS APPLY sys.dm_exec_sql_text(r.sql_handle) t OUTER APPLY sys.dm_exec_query_plan(r.plan_handle) p WHERE r.session_id=@session FOR JSON PATH)";
                command.Parameters.AddWithValue("@session", secondSession); output.WriteLine(Convert.ToString(await command.ExecuteScalarAsync())); throw;
            }
        }
        finally { await parent.CommitAsync(); if (second is not null) await second; }
        await using var check = f.Context();
        foreach (var original in new[] { a, b })
        {
            var actual = (await new SalesInvoiceRepository(check).GetAsync(original.TenantId, original.Id, false, default))!;
            Assert.Equal(original.Revision + 1, actual.Revision); Assert.Equal(3, actual.Lines.Count); Assert.Equal(3, actual.Participants.Count);
            Assert.Equal(stage ? original.Lines.Select(x => x.Id).Reverse() : original.Lines.Select(x => x.Id), actual.Lines.OrderBy(x => x.Ordinal).Select(x => x.Id));
        }
    }
}
