using System.Data.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Data.SqlClient;
using xKsef.Domain.SalesInvoices.History;
using xKsef.Domain.Tenants;
using xKsef.Infrastructure.Persistence;
using xKsef.Infrastructure.Persistence.Repositories;

namespace xKsef.Tests.Integration;

public sealed partial class TenantAuthorizationTransactionTests
{
    private static AppDbContext BorrowConnection(AppDbContext owner, params IInterceptor[] interceptors)
        => new(new DbContextOptionsBuilder<AppDbContext>().UseSqlServer(owner.Database.GetDbConnection()).AddInterceptors(interceptors).Options);

    private static async Task AssertInvoiceAbsent(Database f, Guid invoice)
    {
        await using var check = f.Context(); Assert.False(await check.SalesInvoices.AnyAsync(x => x.Id == invoice));
        Assert.False(await check.Set<SalesInvoiceIdentity>().AnyAsync(x => x.InvoiceId == invoice));
        Assert.False(await check.Set<SalesInvoiceBusinessEvent>().AnyAsync(x => x.InvoiceId == invoice));
        Assert.False(await check.Set<SalesInvoiceHistorySnapshot>().AnyAsync(x => x.InvoiceId == invoice));
    }

    [Theory]
    [MemberData(nameof(Configurations))]
    public async Task R04T01_UseTransactionCannotAdoptAnUncontrolledNativeTransaction(bool mars, bool rcsi)
    {
        await using var f = await Database.Create(mars, rcsi); await using var owner = f.Context();
        await using var parent = await owner.Database.BeginTransactionAsync(); await using var second = BorrowConnection(owner);
        await using var borrowed = await second.Database.UseTransactionAsync(parent.GetDbTransaction()); var invoice = Invoice(f);
        var error = await Assert.ThrowsAsync<InvalidOperationException>(() => new SalesInvoiceRepository(second).AddAsync(invoice, default));
        Assert.Contains("Uncontrolled parent", error.Message); Assert.Equal(0, await second.SaveChangesAsync()); await parent.CommitAsync();
        await AssertInvoiceAbsent(f, invoice.Id);
    }

    [Theory]
    [MemberData(nameof(Configurations))]
    public async Task R04T02_SequentialContextsUseTheSameControlledTransactionWithoutOwningIt(bool mars, bool rcsi)
    {
        await using var f = await Database.Create(mars, rcsi); await using var owner = f.Context(); var one = Invoice(f); var two = Invoice(f);
        await using var parent = await TenantAuthorizationTransactions.BeginBusinessAsync(owner, f.Tenant, [two.Id, one.Id]); var native = parent.GetDbTransaction();
        await new SalesInvoiceRepository(owner).AddAsync(one, default, ct => Authorize(owner, f, ct));
        await using (var second = BorrowConnection(owner))
        {
            await using var borrowed = await second.Database.UseTransactionAsync(native);
            Assert.Same(owner.Database.GetDbConnection(), second.Database.GetDbConnection()); Assert.Same(native, borrowed!.GetDbTransaction());
            await new SalesInvoiceRepository(second).AddAsync(two, default, ct => Authorize(second, f, ct));
            Assert.Equal("Shared", await LockMode(second, TenantAuthorizationTransactions.Resource(f.Tenant)));
        }
        Assert.NotNull(native.Connection); Assert.Equal(1, await owner.Database.SqlQuery<int>($"SELECT CONVERT(int,XACT_STATE()) AS Value").SingleAsync());
        await parent.CommitAsync(); await using var check = f.Context(); Assert.Equal(2, await check.SalesInvoices.CountAsync());
        Assert.Equal(2, await check.Set<SalesInvoiceBusinessEvent>().CountAsync());
    }

    [Theory]
    [MemberData(nameof(Configurations))]
    public async Task R04T03_SecondContextCannotChangeBusinessTenant(bool mars, bool rcsi)
    {
        await using var f = await Database.Create(mars, rcsi); var other = await AddTenant(f); await using var owner = f.Context();
        await using var parent = await TenantAuthorizationTransactions.BeginBusinessAsync(owner, f.Tenant, []); await using var second = BorrowConnection(owner);
        await using var borrowed = await second.Database.UseTransactionAsync(parent.GetDbTransaction());
        var invoice = xKsef.Domain.SalesInvoices.SalesInvoice.Create(other, new(), f.User, DateTimeOffset.UtcNow, new());
        await Assert.ThrowsAsync<InvalidOperationException>(() => new SalesInvoiceRepository(second).AddAsync(invoice, default));
        Assert.Equal("Shared", await LockMode(owner, TenantAuthorizationTransactions.Resource(f.Tenant)));
        Assert.Equal("NoLock", await LockMode(owner, TenantAuthorizationTransactions.Resource(other)));
        await parent.CommitAsync(); await AssertInvoiceAbsent(f, invoice.Id);
    }

    [Theory]
    [MemberData(nameof(Configurations))]
    public async Task R04T04_SecondContextCannotAddUndeclaredDocuments(bool mars, bool rcsi)
    {
        await using var f = await Database.Create(mars, rcsi); await using var owner = f.Context(); var declared = Invoice(f); var missing = Invoice(f);
        await using var parent = await TenantAuthorizationTransactions.BeginBusinessAsync(owner, f.Tenant, [declared.Id]); await using var second = BorrowConnection(owner);
        await using var borrowed = await second.Database.UseTransactionAsync(parent.GetDbTransaction());
        await Assert.ThrowsAsync<InvalidOperationException>(() => new SalesInvoiceRepository(second).AddAsync(missing, default));
        Assert.Equal("NoLock", await LockMode(second, $"xKsef:invoice:{f.Tenant:N}:{missing.Id:N}"));
        await new SalesInvoiceRepository(second).AddAsync(declared, default, ct => Authorize(second, f, ct)); await parent.CommitAsync();
        await AssertInvoiceAbsent(f, missing.Id);
    }

    [Theory]
    [MemberData(nameof(Configurations))]
    public async Task R04T05_HierarchyStateIsSharedAndExistingResourcesRemainReusable(bool mars, bool rcsi)
    {
        await using var f = await Database.Create(mars, rcsi); await using var owner = f.Context(); var invoice = Guid.NewGuid();
        await using var parent = await TenantAuthorizationTransactions.BeginOwnedBusinessAsync(owner, f.Tenant, default);
        await SalesInvoiceWriteLocks.AcquireAsync(owner, f.Tenant, invoice, default);
        var counter = $"xKsef:counter:{f.Tenant:N}:{Guid.NewGuid():N}:2026"; Assert.True(await SqlTransactionLocks.AcquireAsync(owner, counter, 1000, default));
        await using var second = BorrowConnection(owner); await using var borrowed = await second.Database.UseTransactionAsync(parent.GetDbTransaction());
        await SalesInvoiceWriteLocks.AcquireAsync(second, f.Tenant, invoice, default);
        var operation = $"xKsef:operation:{f.Tenant:N}:{Guid.NewGuid():N}";
        await Assert.ThrowsAsync<InvalidOperationException>(() => SqlTransactionLocks.AcquireAsync(second, operation, 1000, default));
        await Assert.ThrowsAsync<InvalidOperationException>(() => SalesInvoiceWriteLocks.AcquireAsync(second, f.Tenant, Guid.NewGuid(), default));
        Assert.Equal("NoLock", await LockMode(second, operation)); Assert.Equal("Exclusive", await LockMode(second, counter)); await parent.CommitAsync();
    }

    [Theory]
    [MemberData(nameof(Configurations))]
    public async Task R04T06_SharedContextsCannotMixAuthorizationAndBusinessInEitherDirection(bool mars, bool rcsi)
    {
        await using var f = await Database.Create(mars, rcsi);
        await using (var owner = f.Context())
        await using (var parent = await TenantAuthorizationTransactions.BeginBusinessAsync(owner, f.Tenant, []))
        await using (var second = BorrowConnection(owner))
        {
            await using var borrowed = await second.Database.UseTransactionAsync(parent.GetDbTransaction()); second.Add(Deny(f));
            await Assert.ThrowsAsync<InvalidOperationException>(() => second.SaveChangesAsync()); second.ChangeTracker.Clear();
            await Assert.ThrowsAsync<InvalidOperationException>(() => SqlTransactionLocks.AcquireAsync(second, TenantAuthorizationTransactions.Resource(f.Tenant), 1000, default));
            Assert.Equal("Shared", await LockMode(second, TenantAuthorizationTransactions.Resource(f.Tenant))); await parent.CommitAsync();
        }
        var invoice = Invoice(f);
        await using (var owner = f.Context())
        await using (var parent = await TenantAuthorizationTransactions.BeginAuthorizationChangeAsync(owner, f.Tenant))
        await using (var second = BorrowConnection(owner))
        {
            await using var borrowed = await second.Database.UseTransactionAsync(parent.GetDbTransaction());
            await Assert.ThrowsAsync<InvalidOperationException>(() => new SalesInvoiceRepository(second).AddAsync(invoice, default));
            Assert.Equal("Exclusive", await LockMode(second, TenantAuthorizationTransactions.Resource(f.Tenant))); await parent.CommitAsync();
        }
        await AssertInvoiceAbsent(f, invoice.Id); await using var check = f.Context(); Assert.False(await check.Set<TenantPermissionOverride>().AnyAsync());
    }

    [Theory]
    [MemberData(nameof(Configurations))]
    public async Task R04T07_SecondContextScopeDoesNotReleaseProtectionBeforeNativeParentCommit(bool mars, bool rcsi)
    {
        await using var f = await Database.Create(mars, rcsi); await using var owner = f.Context(); await using var admin = f.Context(); var invoice = Invoice(f);
        await using var parent = await TenantAuthorizationTransactions.BeginBusinessAsync(owner, f.Tenant, [invoice.Id]);
        await using (var second = BorrowConnection(owner))
        {
            await using var borrowed = await second.Database.UseTransactionAsync(parent.GetDbTransaction());
            await new SalesInvoiceRepository(second).AddAsync(invoice, default, ct => Authorize(second, f, ct));
        }
        await admin.Database.OpenConnectionAsync();
        async Task Revoke() { await using var tx = await TenantAuthorizationTransactions.BeginAuthorizationChangeAsync(admin, f.Tenant); admin.Add(Deny(f)); await admin.SaveChangesAsync(); await tx.CommitAsync(); }
        var revoke = Revoke();
        try { await WaitForResource(f, ((SqlConnection)admin.Database.GetDbConnection()).ServerProcessId, TenantAuthorizationTransactions.Resource(f.Tenant), "X"); Assert.False(revoke.IsCompleted); }
        finally { await parent.CommitAsync(); await revoke; }
        await using var check = f.Context(); Assert.True(await check.SalesInvoices.AnyAsync(x => x.Id == invoice.Id));
        Assert.False(await Permissions(check).HasPermissionAsync(f.User, f.Tenant, xKsef.Application.Tenants.TenantPermissions.SalesInvoicesEditDraft));
    }

    public static IEnumerable<object[]> SharedRollbackConfigurations()
    {
        foreach (var configuration in Configurations()) foreach (var fatal in new[] { false, true }) yield return [configuration[0], configuration[1], fatal];
    }

    private sealed class RejectSharedRollback : DbTransactionInterceptor
    {
        public override ValueTask<InterceptionResult> RollingBackToSavepointAsync(DbTransaction transaction, TransactionEventData eventData, InterceptionResult result, CancellationToken cancellationToken = default)
            => throw new IOException("controlled shared-context checkpoint failure");
        public override ValueTask<InterceptionResult> TransactionRollingBackAsync(DbTransaction transaction, TransactionEventData eventData, InterceptionResult result, CancellationToken cancellationToken = default)
            => throw new IOException("controlled shared-context full rollback failure");
    }

    [Theory]
    [MemberData(nameof(SharedRollbackConfigurations))]
    public async Task R04T08_LocalFailurePreservesEarlierParentWorkOrInvalidatesNativeCommit(bool mars, bool rcsi, bool fatal)
    {
        await using var f = await Database.Create(mars, rcsi); await using var owner = f.Context(); var earlier = Invoice(f); var failed = Invoice(f);
        await using var parent = await TenantAuthorizationTransactions.BeginBusinessAsync(owner, f.Tenant, [earlier.Id, failed.Id]); var native = parent.GetDbTransaction();
        await new SalesInvoiceRepository(owner).AddAsync(earlier, default, ct => Authorize(owner, f, ct));
        var afterSql = new AfterAuditSql(() => throw new IOException("controlled shared-context post-SQL failure")) { Armed = true };
        await using var second = BorrowConnection(owner, fatal ? [afterSql, new RejectSharedRollback()] : [afterSql]);
        await using var borrowed = await second.Database.UseTransactionAsync(native);
        if (fatal)
        {
            await Assert.ThrowsAsync<InvalidOperationException>(() => new SalesInvoiceRepository(second).AddAsync(failed, default, ct => Authorize(second, f, ct)));
            Assert.True(second.InvoiceTransactionDiscarded);
            await Assert.ThrowsAnyAsync<Exception>(() => parent.CommitAsync()); await Assert.ThrowsAnyAsync<Exception>(() => native.CommitAsync());
        }
        else
        {
            await Assert.ThrowsAsync<IOException>(() => new SalesInvoiceRepository(second).AddAsync(failed, default, ct => Authorize(second, f, ct)));
            Assert.DoesNotContain(second.ChangeTracker.Entries(), x => x.Entity == failed); Assert.Equal(0, await second.SaveChangesAsync());
            Assert.Equal("Shared", await LockMode(owner, TenantAuthorizationTransactions.Resource(f.Tenant))); await parent.CommitAsync();
        }
        Assert.Equal(1, afterSql.Calls); await AssertInvoiceAbsent(f, failed.Id);
        await using var check = f.Context(); Assert.Equal(!fatal, await check.SalesInvoices.AnyAsync(x => x.Id == earlier.Id));
        Assert.Equal(fatal ? 0 : 1, await check.Set<SalesInvoiceBusinessEvent>().CountAsync());
    }

    [Theory]
    [MemberData(nameof(Configurations))]
    public async Task R04T09_ReusedConnectionDoesNotInheritProtectionFromCompletedTransaction(bool mars, bool rcsi)
    {
        await using var f = await Database.Create(mars, rcsi); await using var owner = f.Context(); await owner.Database.OpenConnectionAsync(); var invoice = Invoice(f);
        DbTransaction previous;
        await using (var first = await TenantAuthorizationTransactions.BeginBusinessAsync(owner, f.Tenant, [])) { previous = first.GetDbTransaction(); await first.CommitAsync(); }
        await using (var unprotected = await owner.Database.BeginTransactionAsync())
        await using (var second = BorrowConnection(owner))
        {
            Assert.NotSame(previous, unprotected.GetDbTransaction()); await using var borrowed = await second.Database.UseTransactionAsync(unprotected.GetDbTransaction());
            Assert.Equal("NoLock", await LockMode(second, TenantAuthorizationTransactions.Resource(f.Tenant)));
            await Assert.ThrowsAsync<InvalidOperationException>(() => new SalesInvoiceRepository(second).AddAsync(invoice, default)); await unprotected.CommitAsync();
        }
        await AssertInvoiceAbsent(f, invoice.Id);
        await using (var protectedAgain = await TenantAuthorizationTransactions.BeginBusinessAsync(owner, f.Tenant, [invoice.Id]))
        await using (var second = BorrowConnection(owner))
        {
            await using var borrowed = await second.Database.UseTransactionAsync(protectedAgain.GetDbTransaction());
            await new SalesInvoiceRepository(second).AddAsync(invoice, default, ct => Authorize(second, f, ct)); await protectedAgain.CommitAsync();
        }
        await using var check = f.Context(); Assert.True(await check.SalesInvoices.AnyAsync(x => x.Id == invoice.Id));
    }
}
