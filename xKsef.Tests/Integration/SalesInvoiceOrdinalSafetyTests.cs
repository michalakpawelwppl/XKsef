using System.Data.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.EntityFrameworkCore.Storage;
using xKsef.Domain.SalesInvoices;
using xKsef.Domain.Tenants;
using xKsef.Infrastructure.Persistence;
using xKsef.Infrastructure.Persistence.Repositories;

namespace xKsef.Tests.Integration;

public sealed partial class TenantAuthorizationTransactionTests
{
    [Theory]
    [MemberData(nameof(Configurations))]
    public async Task Opt1ReattachedCompleteGraphPreservesOwnedValuesAndConditionalStaging(bool mars, bool rcsi)
    {
        await using var f = await Database.Create(mars, rcsi); SalesInvoice original;
        var seedDraft = OrdinalDraft();
        seedDraft = seedDraft with { Lines = seedDraft.Lines.Select(x => x with { TaxTreatment = new() { Kind = InvoiceTaxTreatmentKind.DomesticTaxable, DomesticRateCode = "23" }, ExemptionBasis = new() { Kind = ExemptionBasisKind.PolishLaw, Text = "OPT1 owned" } }).ToArray() };
        await using (var seed = f.Context()) { original = SalesInvoice.Create(f.Tenant, seedDraft, f.User, DateTimeOffset.UtcNow, new()); await new SalesInvoiceRepository(seed).AddAsync(original, default); }
        foreach (var staging in new[] { false, true })
        {
            SalesInvoice detached;
            await using (var reader = f.Context()) detached = (await new SalesInvoiceRepository(reader).GetAsync(f.Tenant, original.Id, false, default))!;
            var commands = new OrdinalSql(); await using var writer = f.Context(commands); writer.Attach(detached); var version = detached.RowVersion.ToArray(); var draft = detached.ToDraft();
            if (staging) draft = draft with { Lines = draft.Lines.Reverse().ToArray(), Participants = draft.Participants.Reverse().ToArray() };
            else draft = draft with { Lines = draft.Lines.Select(x => x with { UnitPrice = 29 }).ToArray() };
            detached.UpdateDraft(draft, f.User, DateTimeOffset.UtcNow, new()); await new SalesInvoiceRepository(writer).SaveAsync(detached, version, default);
            Assert.Equal(staging ? 2 : 0, commands.Staging.Count); Assert.Null(writer.OrdinalPreparation);
            writer.ChangeTracker.Clear(); var actual = (await new SalesInvoiceRepository(writer).GetAsync(f.Tenant, original.Id, false, default))!;
            Assert.Equal(draft.Lines.Select(x => x.Id), actual.Lines.OrderBy(x => x.Ordinal).Select(x => x.Id));
            Assert.Equal(draft.Participants.Select(x => x.Id), actual.Participants.OrderBy(x => x.Ordinal).Select(x => x.Id));
            Assert.All(actual.Lines, x => Assert.Equal(29, x.UnitPrice));
            Assert.All(actual.Lines, x => { Assert.Equal(seedDraft.Lines[0].TaxTreatment, x.TaxTreatment); Assert.Equal(seedDraft.Lines[0].ExemptionBasis, x.ExemptionBasis); });
        }
    }
    [Theory]
    [MemberData(nameof(Configurations))]
    public async Task Opt1RepeatedStagingUsesFreshMapsAcrossSharedContexts(bool mars, bool rcsi)
    {
        await using var f = await Database.Create(mars, rcsi); SalesInvoice original;
        await using (var seed = f.Context()) { original = SalesInvoice.Create(f.Tenant, OrdinalDraft(), f.User, DateTimeOffset.UtcNow, new()); await new SalesInvoiceRepository(seed).AddAsync(original, default); }
        await using var owner = f.Context(); await using var parent = await TenantAuthorizationTransactions.BeginBusinessAsync(owner, f.Tenant, [original.Id]);
        async Task Reverse(AppDbContext db)
        {
            var repository = new SalesInvoiceRepository(db); var current = (await repository.GetAsync(f.Tenant, original.Id, true, default))!; var version = current.RowVersion.ToArray();
            current.UpdateDraft(current.ToDraft() with { Lines = current.ToDraft().Lines.Reverse().ToArray(), Participants = current.ToDraft().Participants.Reverse().ToArray() }, f.User, DateTimeOffset.UtcNow, new());
            await repository.SaveAsync(current, version, default); Assert.Null(db.OrdinalPreparation);
        }
        await Reverse(owner);
        await using (var second = BorrowConnection(owner)) { await using var borrowed = await second.Database.UseTransactionAsync(parent.GetDbTransaction()); await Reverse(second); }
        owner.ChangeTracker.Clear(); await Reverse(owner); await parent.CommitAsync();
        await using var check = f.Context(); var actual = (await new SalesInvoiceRepository(check).GetAsync(f.Tenant, original.Id, false, default))!;
        Assert.Equal(original.Revision + 3, actual.Revision); Assert.Equal(original.Lines.Select(x => x.Id).Reverse(), actual.Lines.OrderBy(x => x.Ordinal).Select(x => x.Id));
    }
    public static IEnumerable<object[]> OrdinalSafetyCases()
    {
        foreach (var configuration in Configurations()) foreach (var parent in new[] { false, true }) foreach (var failure in new[] { "stage", "prepared", "sql", "cancel", "fatal" })
            if (parent || failure != "fatal") yield return [configuration[0], configuration[1], parent, failure];
    }
    private sealed class FailOrdinalStage(Action action) : DbCommandInterceptor
    {
        public bool Armed;
        public int Remaining = 1;
        public override ValueTask<int> NonQueryExecutedAsync(DbCommand command, CommandExecutedEventData eventData, int result, CancellationToken cancellationToken = default)
        {
            if (Armed && command.CommandText.StartsWith("UPDATE t SET Ordinal=Ordinal+", StringComparison.Ordinal) && --Remaining == 0) { Armed = false; action(); }
            return ValueTask.FromResult(result);
        }
    }
    [Theory]
    [MemberData(nameof(OrdinalSafetyCases))]
    public async Task Opt1OrdinalFailureRollsBackStagingAndRecoversOrDiscardsParent(bool mars, bool rcsi, bool parent, string failure)
    {
        await using var f = await Database.Create(mars, rcsi); SalesInvoice original;
        await using (var seed = f.Context()) { original = SalesInvoice.Create(f.Tenant, OrdinalDraft(), f.User, DateTimeOffset.UtcNow, new()); await new SalesInvoiceRepository(seed).AddAsync(original, default); }
        using var cancellation = new CancellationTokenSource();
        var stage = new FailOrdinalStage(() => { if (failure == "cancel") { cancellation.Cancel(); throw new OperationCanceledException(cancellation.Token); } throw new IOException("controlled ordinal staging failure"); }) { Remaining = failure == "prepared" ? 2 : 1 };
        var after = new AfterAuditSql(() => throw new IOException("controlled final ordinal SQL failure"));
        await using var db = f.Context(failure == "fatal" ? [stage, after, new RejectSharedRollback()] : [stage, after]); var repository = new SalesInvoiceRepository(db);
        var transaction = parent ? await TenantAuthorizationTransactions.BeginBusinessAsync(db, f.Tenant, [original.Id]) : null; var native = transaction?.GetDbTransaction();
        var marker = new TaxEntity { Name = "earlier OPT1 parent work", Nip = Guid.NewGuid().ToString("N")[..10] };
        try
        {
            if (parent) { db.Add(marker); await db.SaveChangesAsync(); }
            var current = (await repository.GetAsync(f.Tenant, original.Id, true, default))!;
            current.UpdateDraft(current.ToDraft() with { Lines = current.ToDraft().Lines.Reverse().ToArray(), Participants = current.ToDraft().Participants.Reverse().ToArray() }, f.User, DateTimeOffset.UtcNow, new());
            stage.Armed = failure is "stage" or "prepared" or "cancel"; after.Armed = failure is "sql" or "fatal";
            if (failure == "fatal") await Assert.ThrowsAsync<InvalidOperationException>(() => repository.SaveAsync(current, original.RowVersion, cancellation.Token));
            else if (failure == "cancel") await Assert.ThrowsAnyAsync<OperationCanceledException>(() => repository.SaveAsync(current, original.RowVersion, cancellation.Token));
            else await Assert.ThrowsAsync<IOException>(() => repository.SaveAsync(current, original.RowVersion, cancellation.Token));
            Assert.Null(db.OrdinalPreparation);
            if (failure == "fatal")
            {
                Assert.True(db.InvoiceTransactionDiscarded); await Assert.ThrowsAnyAsync<Exception>(() => transaction!.CommitAsync()); await Assert.ThrowsAnyAsync<Exception>(() => native!.CommitAsync());
            }
            else
            {
                Assert.DoesNotContain(db.ChangeTracker.Entries(), x => x.Entity is SalesInvoiceLine or SalesInvoiceParticipant);
                Assert.Equal(0, await db.SaveChangesAsync()); if (transaction is not null) await transaction.CommitAsync();
                db.ChangeTracker.Clear(); var retry = (await repository.GetAsync(f.Tenant, original.Id, true, default))!;
                retry.UpdateDraft(retry.ToDraft() with { Notes = "retry" }, f.User, DateTimeOffset.UtcNow, new()); await repository.SaveAsync(retry, original.RowVersion, default);
            }
        }
        finally { if (transaction is not null) await transaction.DisposeAsync(); }
        await using var check = f.Context(); var actual = (await new SalesInvoiceRepository(check).GetAsync(f.Tenant, original.Id, false, default))!;
        Assert.Equal(failure == "fatal" ? original.Revision : original.Revision + 1, actual.Revision);
        Assert.Equal(original.Lines.Select(x => x.Id), actual.Lines.OrderBy(x => x.Ordinal).Select(x => x.Id));
        Assert.Equal(Enumerable.Range(1, 3), actual.Participants.OrderBy(x => x.Ordinal).Select(x => x.Ordinal));
        Assert.Equal(parent && failure != "fatal", await check.TaxEntities.AnyAsync(x => x.Id == marker.Id));
    }
}
