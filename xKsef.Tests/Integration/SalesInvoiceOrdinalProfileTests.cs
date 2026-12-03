using System.Data.Common;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using xKsef.Domain.SalesInvoices;
using xKsef.Infrastructure.Persistence;
using xKsef.Infrastructure.Persistence.Repositories;

namespace xKsef.Tests.Integration;

public sealed partial class TenantAuthorizationTransactionTests
{
    [Theory]
    [InlineData(2, 3, false)]
    [InlineData(2, 3, true)]
    [InlineData(300, 10, false)]
    [InlineData(300, 10, true)]
    [InlineData(2000, 20, false)]
    [InlineData(2000, 20, true)]
    public async Task Opt1DataProfilesPreserveIndependentPopulatedWritesAndCaptureSql(int documents, int lines, bool rcsi)
    {
        // Full MARS/RCSI safety and concurrency are covered by the small-profile theories; these profiles vary RCSI.
        await using var f = await Database.Create(false, rcsi); var other = await AddTenant(f); var identifiers = new List<(Guid Tenant, Guid Id)>();
        await using (var seed = f.Context())
        {
            seed.ChangeTracker.AutoDetectChangesEnabled = false;
            for (var start = 0; start < documents; start += 20)
            {
                var batch = new List<SalesInvoice>();
                for (var index = start; index < Math.Min(documents, start + 20); index++)
                {
                    var tenant = index % 5 == 0 ? other : f.Tenant;
                    var draft = OrdinalDraft() with { Lines = Enumerable.Range(1, lines).Select(i => new SalesInvoiceLineInput { Id = Guid.NewGuid(), Description = "profile " + i, Quantity = 1, UnitPrice = i }).ToArray(), Participants = OrdinalDraft().Participants.Take(2).ToArray() };
                    var invoice = SalesInvoice.Create(tenant, draft, f.User, DateTimeOffset.UtcNow, new()); batch.Add(invoice); identifiers.Add((tenant, invoice.Id));
                }
                foreach (var tenantBatch in batch.GroupBy(x => x.TenantId)) { seed.AddRange(tenantBatch); await seed.SaveChangesAsync(); seed.ChangeTracker.Clear(); }
                if (start == 0) await seed.Database.ExecuteSqlRawAsync("UPDATE STATISTICS SalesInvoiceLines WITH FULLSCAN,NORECOMPUTE; UPDATE STATISTICS SalesInvoiceParticipants WITH FULLSCAN,NORECOMPUTE");
            }
        }
        foreach (var staging in new[] { false, true })
        {
            if (staging) { await using var statistics = f.Context(); await statistics.Database.ExecuteSqlRawAsync("UPDATE STATISTICS SalesInvoiceLines WITH FULLSCAN; UPDATE STATISTICS SalesInvoiceParticipants WITH FULLSCAN"); }
            var a = identifiers[staging ? 0 : 1]; var b = identifiers[staging ? 1 : 0]; await using var one = f.Context(); await using var two = f.Context();
            await using var parent = await TenantAuthorizationTransactions.BeginBusinessAsync(one, a.Tenant, [a.Id]);
            async Task Write(AppDbContext db, (Guid Tenant, Guid Id) identity)
            {
                var repository = new SalesInvoiceRepository(db); var invoice = (await repository.GetAsync(identity.Tenant, identity.Id, true, default))!; var version = invoice.RowVersion.ToArray(); var draft = invoice.ToDraft();
                if (staging) draft = draft with { Lines = draft.Lines.Reverse().ToArray(), Participants = draft.Participants.Reverse().ToArray() };
                invoice.UpdateDraft(draft, f.User, DateTimeOffset.UtcNow, new()); await repository.SaveAsync(invoice, version, default);
            }
            await two.Database.OpenConnectionAsync(); var connection = (SqlConnection)two.Database.GetDbConnection();
            var reads = new List<string>(); connection.InfoMessage += (_, message) => reads.Add(message.Message);
            await two.Database.ExecuteSqlRawAsync("SET STATISTICS IO ON");
            using var commands = new SqlCommands(connection); commands.Start(); Task? second = null;
            try { await Write(one, a); second = Write(two, b); await second.WaitAsync(TimeSpan.FromSeconds(8)); }
            finally { await parent.CommitAsync(); if (second is not null) await second; }
            output.WriteLine($"Profile documents={documents}, lines={documents * lines}, participants={documents * 2}, RCSI={rcsi}, staging={staging}, fullscan={staging}, SQL commands incl. native={commands.Count}; tenant partition i%5==0 (small profile 1/1); statistics frozen after first batch for the first operation.");
            foreach (var read in reads) output.WriteLine(read);
            await using var observer = new SqlConnection(f.ConnectionString); await observer.OpenAsync();
            await using var plan = observer.CreateCommand();
            plan.CommandText = "SELECT TOP(1) p.query_plan FROM sys.dm_exec_query_stats q CROSS APPLY sys.dm_exec_sql_text(q.sql_handle) s CROSS APPLY sys.dm_exec_query_plan(q.plan_handle) p WHERE s.text LIKE '%UPDATE t SET Ordinal=Ordinal+%' AND EXISTS(SELECT 1 FROM sys.dm_exec_plan_attributes(q.plan_handle) a WHERE a.attribute='dbid' AND CONVERT(int,a.value)=DB_ID()) ORDER BY q.last_execution_time DESC";
            output.WriteLine("Cached estimated plan: " + Convert.ToString(await plan.ExecuteScalarAsync()));
        }
        await using var check = f.Context(); Assert.Equal(documents, await check.SalesInvoices.CountAsync());
        Assert.Equal(documents * lines, await check.Set<SalesInvoiceLine>().CountAsync()); Assert.Equal(documents * 2, await check.Set<SalesInvoiceParticipant>().CountAsync());
    }
}
