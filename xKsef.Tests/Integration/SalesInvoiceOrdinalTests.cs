using System.Data.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using xKsef.Domain.SalesInvoices;
using xKsef.Infrastructure.Persistence;
using xKsef.Infrastructure.Persistence.Repositories;

namespace xKsef.Tests.Integration;

public sealed partial class TenantAuthorizationTransactionTests
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Opt1CollisionDetectorIncludesDeletedOwnersAndUsesStableIds(bool replacement)
    {
        var a = Guid.NewGuid(); var b = Guid.NewGuid(); var c = Guid.NewGuid();
        var original = new Dictionary<Guid, int> { [a] = 1, [b] = 2 };
        Assert.False(SalesInvoiceOrdinalCollision.RequiresStaging(original, new Dictionary<Guid, int> { [a] = 1 }));
        Assert.False(SalesInvoiceOrdinalCollision.RequiresStaging(original, new Dictionary<Guid, int> { [a] = 1, [b] = 2, [c] = 3 }));
        Assert.True(SalesInvoiceOrdinalCollision.RequiresStaging(original, new Dictionary<Guid, int> { [replacement ? c : b] = 1 }));
    }

    [Theory]
    [MemberData(nameof(Configurations))]
    public async Task Opt1UntrustedOriginalValuesAreRejectedWithoutSqlEffects(bool mars, bool rcsi)
    {
        await using var f = await Database.Create(mars, rcsi); await using var db = f.Context(); var repository = new SalesInvoiceRepository(db);
        var original = SalesInvoice.Create(f.Tenant, OrdinalDraft(), f.User, DateTimeOffset.UtcNow, new()); await repository.AddAsync(original, default); db.ChangeTracker.Clear();
        var current = (await repository.GetAsync(f.Tenant, original.Id, true, default))!;
        db.Entry(current.Lines.First()).Property(x => x.Ordinal).OriginalValue = 900;
        current.UpdateDraft(current.ToDraft() with { Notes = "must not persist" }, f.User, DateTimeOffset.UtcNow, new());
        await Assert.ThrowsAsync<InvalidOperationException>(() => repository.SaveAsync(current, original.RowVersion, default));
        Assert.Null(db.OrdinalPreparation); Assert.Equal(0, await db.SaveChangesAsync());
        await using var check = f.Context(); Assert.Null(await check.SalesInvoices.Where(x => x.Id == current.Id).Select(x => x.Notes).SingleAsync());
    }

    public static IEnumerable<object[]> DirectOrdinalCases()
    {
        foreach (var configuration in Configurations()) foreach (var participants in new[] { false, true })
            yield return [configuration[0], configuration[1], participants];
    }
    [Theory]
    [MemberData(nameof(DirectOrdinalCases))]
    public async Task Opt1DirectCollidingSaveIsRejectedBeforeDml(bool mars, bool rcsi, bool participants)
    {
        await using var f = await Database.Create(mars, rcsi); await using var db = f.Context(); var repository = new SalesInvoiceRepository(db);
        var original = SalesInvoice.Create(f.Tenant, OrdinalDraft(), f.User, DateTimeOffset.UtcNow, new()); await repository.AddAsync(original, default);
        var draft = original.ToDraft();
        original.UpdateDraft(participants ? draft with { Participants = draft.Participants.Reverse().ToArray() } : draft with { Lines = draft.Lines.Reverse().ToArray() }, f.User, DateTimeOffset.UtcNow, new());
        await Assert.ThrowsAsync<InvalidOperationException>(() => db.SaveChangesAsync()); db.ChangeTracker.Clear();
        var actual = (await repository.GetAsync(f.Tenant, original.Id, false, default))!; Assert.Equal(1, actual.Revision);
        Assert.Equal(Enumerable.Range(1, 3), actual.Lines.OrderBy(x => x.Ordinal).Select(x => x.Ordinal));
        Assert.Equal(original.Participants.Select(x => x.Id).OrderBy(x => x), actual.Participants.Select(x => x.Id).OrderBy(x => x));
        Assert.Equal(Enumerable.Range(1, 3), actual.Participants.OrderBy(x => x.Ordinal).Select(x => x.Ordinal));
    }

    public static IEnumerable<object[]> OrdinalCases()
    {
        foreach (var configuration in Configurations())
        foreach (var participants in new[] { false, true })
        foreach (var operation in new[] { "recalculate", "value", "append", "remove-last", "remove-middle", "insert", "swap", "replace", "clear" })
            yield return [configuration[0], configuration[1], participants, operation];
    }
    private sealed class OrdinalSql : DbCommandInterceptor
    {
        public readonly List<string> Staging = [];
        public override ValueTask<InterceptionResult<int>> NonQueryExecutingAsync(DbCommand command, CommandEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default)
        {
            if (command.CommandText.StartsWith("UPDATE t SET Ordinal=Ordinal+", StringComparison.Ordinal)) Staging.Add(command.CommandText);
            return ValueTask.FromResult(result);
        }
    }
    private static SalesInvoiceDraft OrdinalDraft() => new()
    {
        Lines = Enumerable.Range(1, 3).Select(i => new SalesInvoiceLineInput { Id = Guid.NewGuid(), Description = "line " + i, Quantity = 1, UnitPrice = i }).ToArray(),
        Participants = Enumerable.Range(1, 3).Select(_ => new InvoiceParticipantData { Id = Guid.NewGuid() }).ToArray()
    };

    public static IEnumerable<object[]> OrdinalBoundaryCases()
    {
        foreach (var configuration in Configurations()) foreach (var participants in new[] { false, true }) foreach (var invalid in new[] { false, true })
            yield return [configuration[0], configuration[1], participants, invalid];
    }
    [Theory]
    [MemberData(nameof(OrdinalBoundaryCases))]
    public async Task Opt1InvalidTargetOrIncompleteGraphIsRejectedBeforeStaging(bool mars, bool rcsi, bool participants, bool duplicate)
    {
        await using var f = await Database.Create(mars, rcsi); var commands = new OrdinalSql(); await using var db = f.Context(commands); var repository = new SalesInvoiceRepository(db);
        var original = SalesInvoice.Create(f.Tenant, OrdinalDraft(), f.User, DateTimeOffset.UtcNow, new()); await repository.AddAsync(original, default);
        original.UpdateDraft(original.ToDraft() with { Notes = "invalid attempt" }, f.User, DateTimeOffset.UtcNow, new());
        var entry = participants ? db.Entry((object)original.Participants.ElementAt(1)) : db.Entry((object)original.Lines.ElementAt(1));
        if (duplicate) entry.Property("Ordinal").CurrentValue = 1; else entry.State = EntityState.Detached;
        if (duplicate) await Assert.ThrowsAsync<SalesInvoiceValidationException>(() => repository.SaveAsync(original, original.RowVersion, default));
        else await Assert.ThrowsAsync<InvalidOperationException>(() => repository.SaveAsync(original, original.RowVersion, default));
        Assert.Empty(commands.Staging); Assert.Null(db.OrdinalPreparation); Assert.Equal(0, await db.SaveChangesAsync());
    }
    [Theory]
    [MemberData(nameof(OrdinalBoundaryCases))]
    public async Task Opt1OrdinalBoundsAreCheckedBeforeAnyStaging(bool mars, bool rcsi, bool participants, bool invalid)
    {
        await using var f = await Database.Create(mars, rcsi); var commands = new OrdinalSql(); await using var db = f.Context(commands); var repository = new SalesInvoiceRepository(db);
        var original = SalesInvoice.Create(f.Tenant, OrdinalDraft(), f.User, DateTimeOffset.UtcNow, new()); await repository.AddAsync(original, default);
        var id = participants ? original.Participants.Last().Id : original.Lines.Last().Id;
        // Fault injection affects only this fixture's owned database. PK-targeted single-row maintenance.
        if (participants) await db.Database.ExecuteSqlInterpolatedAsync($"UPDATE SalesInvoiceParticipants SET Ordinal={(invalid ? int.MaxValue : 100)} WHERE Id={id} AND TenantId={f.Tenant}");
        else await db.Database.ExecuteSqlInterpolatedAsync($"UPDATE SalesInvoiceLines SET Ordinal={(invalid ? int.MaxValue : 10000)} WHERE Id={id} AND TenantId={f.Tenant}");
        db.ChangeTracker.Clear(); var current = (await repository.GetAsync(f.Tenant, original.Id, true, default))!;
        current.UpdateDraft(current.ToDraft() with { Lines = current.ToDraft().Lines.Reverse().ToArray(), Participants = current.ToDraft().Participants.Reverse().ToArray() }, f.User, DateTimeOffset.UtcNow, new());
        if (invalid)
        {
            await Assert.ThrowsAsync<InvalidOperationException>(() => repository.SaveAsync(current, original.RowVersion, default)); Assert.Empty(commands.Staging);
            Assert.Equal(0, await db.SaveChangesAsync()); await using var check = f.Context(); Assert.Equal(original.RowVersion, await check.SalesInvoices.Where(x => x.Id == original.Id).Select(x => x.RowVersion).SingleAsync());
        }
        else
        {
            await repository.SaveAsync(current, original.RowVersion, default); Assert.Equal(2, commands.Staging.Count);
            db.ChangeTracker.Clear(); var actual = (await repository.GetAsync(f.Tenant, original.Id, false, default))!;
            Assert.Equal(Enumerable.Range(1, 3), actual.Lines.OrderBy(x => x.Ordinal).Select(x => x.Ordinal));
            Assert.Equal(Enumerable.Range(1, 3), actual.Participants.OrderBy(x => x.Ordinal).Select(x => x.Ordinal));
        }
    }
    private static T[] ChangeOrder<T>(IReadOnlyList<T> items, string operation, Func<T> create, Func<T, T> edit) => operation switch
    {
        "value" => items.Select(edit).ToArray(), "append" => items.Append(create()).ToArray(), "remove-last" => items.Take(2).ToArray(),
        "remove-middle" => [items[0], items[2]], "insert" => new[] { create() }.Concat(items).ToArray(), "swap" => items.Reverse().ToArray(),
        "replace" => [create(), items[1], items[2]], "clear" => [], _ => items.ToArray()
    };
    [Theory]
    [MemberData(nameof(OrdinalCases))]
    public async Task Opt1OrdinalWritesStageOnlyTheCollidingCollection(bool mars, bool rcsi, bool participants, string operation)
    {
        await using var f = await Database.Create(mars, rcsi); var commands = new OrdinalSql(); await using var db = f.Context(commands); var repository = new SalesInvoiceRepository(db);
        var original = SalesInvoice.Create(f.Tenant, OrdinalDraft(), f.User, DateTimeOffset.UtcNow, new()); await repository.AddAsync(original, default);
        db.ChangeTracker.Clear(); var current = (await repository.GetAsync(f.Tenant, original.Id, true, default))!; var draft = current.ToDraft();
        draft = participants
            ? draft with { Participants = ChangeOrder(draft.Participants, operation, () => new InvoiceParticipantData { Id = Guid.NewGuid() }, x => x with { OtherRoleDescription = "edited" }) }
            : draft with { Lines = ChangeOrder(draft.Lines, operation, () => new SalesInvoiceLineInput { Id = Guid.NewGuid(), Description = "new" }, x => x with { UnitPrice = 19 }) };
        current.UpdateDraft(draft, f.User, DateTimeOffset.UtcNow, new());
        await repository.SaveAsync(current, original.RowVersion, default, ct => Authorize(db, f, ct));
        var collides = operation is "remove-middle" or "insert" or "swap" or "replace";
        Assert.Equal(collides ? 1 : 0, commands.Staging.Count);
        if (collides) Assert.Contains(participants ? "SalesInvoiceParticipants AS" : "SalesInvoiceLines AS", commands.Staging.Single());
        db.ChangeTracker.Clear(); var actual = (await repository.GetAsync(f.Tenant, original.Id, false, default))!;
        Assert.Equal(draft.Lines.Select(x => x.Id), actual.Lines.OrderBy(x => x.Ordinal).Select(x => x.Id));
        Assert.Equal(draft.Participants.Select(x => x.Id), actual.Participants.OrderBy(x => x.Ordinal).Select(x => x.Id));
        Assert.Equal(Enumerable.Range(1, actual.Lines.Count), actual.Lines.OrderBy(x => x.Ordinal).Select(x => x.Ordinal));
        Assert.Equal(Enumerable.Range(1, actual.Participants.Count), actual.Participants.OrderBy(x => x.Ordinal).Select(x => x.Ordinal));
        Assert.Equal(original.Revision + 1, actual.Revision);
    }
}
