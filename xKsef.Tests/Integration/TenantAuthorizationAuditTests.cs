using System.Data.Common;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.EntityFrameworkCore.Storage;
using xKsef.Application.SalesInvoices;
using xKsef.Domain.SalesInvoices;
using xKsef.Domain.SalesInvoices.History;
using xKsef.Domain.Tenants;
using xKsef.Infrastructure.Identity;
using xKsef.Infrastructure.Persistence;
using xKsef.Infrastructure.Persistence.Repositories;
using xKsef.Infrastructure.Tenants;

namespace xKsef.Tests.Integration;

public sealed partial class TenantAuthorizationTransactionTests
{
    private static TenantUsersService Memberships(AppDbContext db) => new(db, null!); // These tests never invoke Add/Identity lookup.

    private static async Task<string> AddSecondAdmin(Database f)
    {
        await using var db = f.Context(); var user = Guid.NewGuid().ToString("N");
        db.Users.Add(new ApplicationUser { Id = user, UserName = user, NormalizedUserName = user.ToUpperInvariant() });
        db.UserTenants.Add(new() { TenantId = f.Tenant, UserId = user, Role = "Admin" }); await db.SaveChangesAsync(); return user;
    }

    private static async Task ChangeRole(Database f, AppDbContext db, string target, string actor)
    {
        var result = await Memberships(db).SetRoleAsync(f.Tenant, actor, target, "User"); Assert.Null(result.Error);
    }

    // The barrier is after real SQL and the final permission checks, immediately before native COMMIT.
    private sealed class AuditCommitBarrier : DbTransactionInterceptor
    {
        public bool Armed { get; set; }
        public TaskCompletionSource Entered { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);
        public TaskCompletionSource Release { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);
        public override async ValueTask<InterceptionResult> TransactionCommittingAsync(DbTransaction transaction, TransactionEventData eventData, InterceptionResult result, CancellationToken cancellationToken = default)
        {
            if (Armed) { Entered.TrySetResult(); await Release.Task.WaitAsync(TimeSpan.FromSeconds(15), cancellationToken); }
            return result;
        }
    }

    private static async Task<string?> LockMode(AppDbContext db, string resource)
    {
        await using var command = db.Database.GetDbConnection().CreateCommand(); command.Transaction = db.Database.CurrentTransaction?.GetDbTransaction();
        command.CommandText = "SELECT APPLOCK_MODE('public',@resource,'Transaction')";
        var parameter = command.CreateParameter(); parameter.ParameterName = "@resource"; parameter.Value = resource; command.Parameters.Add(parameter);
        return Convert.ToString(await command.ExecuteScalarAsync());
    }

    private static SalesInvoiceService InvoiceService(AppDbContext db) => new(new SalesInvoiceRepository(db), null!, null!, new(), TimeProvider.System, new(new()), Permissions(db), new InvoiceNumberSeriesRepository(db), new xKsef.Application.SalesInvoices.Snapshots.SalesInvoiceApprovalSnapshotWriter(), new xKsef.Infrastructure.ReferenceData.VatSettingsService(db, Permissions(db)));

    private static async Task<SalesInvoice> SeedInvoice(Database f, Guid? tenant = null, bool withLine = true)
    {
        await using var db = f.Context();
        var invoice = SalesInvoice.Create(tenant ?? f.Tenant, new() { Lines = withLine ? [new() { Id = Guid.NewGuid(), Description = "audit line", Quantity = 1, UnitPrice = 10 }] : [] }, f.User, DateTimeOffset.UtcNow, new());
        await new SalesInvoiceRepository(db).AddAsync(invoice, default); return invoice;
    }

    private static async Task<Guid> AddTenant(Database f)
    {
        await using var db = f.Context(); var tenant = new Tenant { Name = "second real tenant", TaxEntity = new() { Name = "second", Nip = Guid.NewGuid().ToString("N")[..10] } };
        db.Add(tenant); db.UserTenants.Add(new() { TenantId = tenant.Id, UserId = f.User, Role = "Admin" }); await db.SaveChangesAsync(); return tenant.Id;
    }

    private static async Task WaitForResource(Database f, int session, string resource, string mode)
    {
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(8));
        await using var connection = new SqlConnection(f.ConnectionString); await connection.OpenAsync(timeout.Token);
        await using var command = connection.CreateCommand();
        command.CommandText = "SELECT COUNT(*) FROM sys.dm_tran_locks WHERE resource_database_id=DB_ID() AND request_session_id=@session AND resource_type='APPLICATION' AND request_status IN ('WAIT','CONVERT') AND request_mode=@mode AND CHARINDEX(@prefix,resource_description)>0";
        command.Parameters.AddWithValue("@session", session); command.Parameters.AddWithValue("@mode", mode); command.Parameters.AddWithValue("@prefix", resource[..32]);
        while (Convert.ToInt32(await command.ExecuteScalarAsync(timeout.Token)) == 0) await Task.Delay(20, timeout.Token);
    }

    [Theory]
    [MemberData(nameof(Configurations))]
    public Task R02T01_DifferentDocumentsOfSameTenantWriteIndependently(bool mars, bool rcsi) => IndependentDocumentWrites(mars, rcsi, false);

    [Theory]
    [MemberData(nameof(Configurations))]
    public Task R02T02_DifferentRealTenantsWriteIndependently(bool mars, bool rcsi) => IndependentDocumentWrites(mars, rcsi, true);

    private async Task IndependentDocumentWrites(bool mars, bool rcsi, bool differentTenant)
    {
        await using var f = await Database.Create(mars, rcsi); var otherTenant = differentTenant ? await AddTenant(f) : f.Tenant;
        // Empty Drafts are supported real documents. With two line rows SQL Server chooses an ordinal UPDATE
        // scan that waits on the other document's KEY/U. This scenario deliberately avoids that physical resource;
        // the same-document test below retains a real line and verifies staging/optimistic concurrency.
        var a = await SeedInvoice(f, withLine: false); var b = await SeedInvoice(f, otherTenant, false); var barrier = new AuditCommitBarrier();
        await using var one = f.Context(barrier); await using var two = f.Context(); await one.Database.OpenConnectionAsync(); await two.Database.OpenConnectionAsync();
        Assert.NotEqual(((SqlConnection)one.Database.GetDbConnection()).ServerProcessId, ((SqlConnection)two.Database.GetDbConnection()).ServerProcessId);
        // Establish the controlled parent first; this avoids stopping the short preliminary authorization transaction.
        await using var parent = await TenantAuthorizationTransactions.BeginBusinessAsync(one, f.Tenant, [a.Id]);
        await InvoiceService(one).RecalculateAsync(f.Tenant, a.Id, f.User, a.RowVersion);
        barrier.Armed = true; var first = parent.CommitAsync(); Task? second = null;
        try
        {
            await barrier.Entered.Task.WaitAsync(TimeSpan.FromSeconds(8));
            second = InvoiceService(two).RecalculateAsync(otherTenant, b.Id, f.User, b.RowVersion);
            try { await second.WaitAsync(TimeSpan.FromSeconds(5)); }
            catch (TimeoutException)
            {
                await using var diagnostic = new SqlConnection(f.ConnectionString); await diagnostic.OpenAsync();
                await using var command = diagnostic.CreateCommand();
                command.CommandText = "SELECT r.session_id,r.blocking_session_id,r.wait_type,r.wait_resource,s.text FROM sys.dm_exec_requests r CROSS APPLY sys.dm_exec_sql_text(r.sql_handle) s WHERE r.session_id=@session FOR JSON PATH";
                command.Parameters.AddWithValue("@session", ((SqlConnection)two.Database.GetDbConnection()).ServerProcessId);
                output.WriteLine(Convert.ToString(await command.ExecuteScalarAsync())); throw;
            }
            Assert.False(first.IsCompleted);
        }
        finally { barrier.Release.TrySetResult(); await first; if (second is not null) await second; }
        await using var check = f.Context();
        foreach (var original in new[] { a, b })
        {
            var actual = (await new SalesInvoiceRepository(check).GetAsync(original.TenantId, original.Id, false, default))!;
            Assert.Equal(original.Revision + 1, actual.Revision); Assert.False(original.RowVersion.SequenceEqual(actual.RowVersion));
            Assert.Empty(actual.Lines); Assert.Empty(actual.Participants); Assert.Empty(actual.TaxSummaries);
            Assert.Single(await check.Set<SalesInvoiceBusinessEvent>().Where(x => x.TenantId == original.TenantId && x.InvoiceId == original.Id).ToArrayAsync());
            Assert.False(await check.SalesInvoices.AnyAsync(x => x.Id == original.Id && x.TenantId != original.TenantId));
        }
    }

    [Theory]
    [MemberData(nameof(Configurations))]
    public async Task R02T03_SameDocumentWaitsAndRejectsStaleVersionWithoutLostUpdates(bool mars, bool rcsi)
    {
        await using var f = await Database.Create(mars, rcsi); var original = await SeedInvoice(f); var barrier = new AuditCommitBarrier();
        await using var one = f.Context(barrier); await using var two = f.Context();
        await using var parent = await TenantAuthorizationTransactions.BeginBusinessAsync(one, f.Tenant, [original.Id]);
        await InvoiceService(one).RecalculateAsync(f.Tenant, original.Id, f.User, original.RowVersion); barrier.Armed = true;
        var first = parent.CommitAsync(); Task? second = null; Exception? error = null;
        try
        {
            await barrier.Entered.Task.WaitAsync(TimeSpan.FromSeconds(8)); await two.Database.OpenConnectionAsync();
            second = InvoiceService(two).RecalculateAsync(f.Tenant, original.Id, f.User, original.RowVersion);
            await WaitForResource(f, ((SqlConnection)two.Database.GetDbConnection()).ServerProcessId, $"xKsef:invoice:{f.Tenant:N}:{original.Id:N}", "S");
            Assert.False(second.IsCompleted);
        }
        finally
        {
            barrier.Release.TrySetResult(); await first;
            if (second is not null) error = await Record.ExceptionAsync(() => second.WaitAsync(TimeSpan.FromSeconds(10)));
        }
        Assert.IsType<SalesInvoiceConflictException>(error);
        await using var check = f.Context(); var actual = (await new SalesInvoiceRepository(check).GetAsync(f.Tenant, original.Id, false, default))!;
        Assert.Equal(original.Revision + 1, actual.Revision); Assert.Single(actual.Lines); Assert.Equal(1, actual.Lines.Single().Ordinal);
        Assert.Single(await check.Set<SalesInvoiceBusinessEvent>().Where(x => x.InvoiceId == original.Id).ToArrayAsync());
        Assert.False(await check.Set<xKsef.Domain.SalesInvoices.Operations.SalesInvoiceOperation>().AnyAsync());
    }

    [Theory]
    [MemberData(nameof(Configurations))]
    public async Task R01T01_UserListCompletesWhileBusinessIsPausedBeforeCommit(bool mars, bool rcsi)
    {
        await using var f = await Database.Create(mars, rcsi); var barrier = new AuditCommitBarrier { Armed = true };
        await using var business = f.Context(barrier); await using var reader = f.Context(); var invoice = Invoice(f);
        var write = new SalesInvoiceRepository(business).AddAsync(invoice, default, ct => Authorize(business, f, ct));
        try
        {
            await barrier.Entered.Task.WaitAsync(TimeSpan.FromSeconds(10));
            Assert.Equal("Shared", await LockMode(business, TenantAuthorizationTransactions.Resource(f.Tenant)));
            var result = await Memberships(reader).GetAsync(f.Tenant, f.User).WaitAsync(TimeSpan.FromSeconds(5));
            Assert.Null(result.Error); Assert.Equal(f.User, Assert.Single(result.Users!).UserId); Assert.Equal("Admin", result.CurrentUserRole);
            Assert.False(write.IsCompleted); Assert.Null(reader.Database.CurrentTransaction);
        }
        finally { barrier.Release.TrySetResult(); await write; }
    }

    [Theory]
    [MemberData(nameof(Configurations))]
    public async Task R01T02_MembershipWriterStillWaitsForBusinessShared(bool mars, bool rcsi)
    {
        await using var f = await Database.Create(mars, rcsi); var other = await AddSecondAdmin(f); var barrier = new AuditCommitBarrier { Armed = true };
        await using var business = f.Context(barrier); await using var admin = f.Context();
        var write = new SalesInvoiceRepository(business).AddAsync(Invoice(f), default, ct => Authorize(business, f, ct)); Task change = Task.CompletedTask;
        try
        {
            await barrier.Entered.Task.WaitAsync(TimeSpan.FromSeconds(10)); await admin.Database.OpenConnectionAsync();
            change = ChangeRole(f, admin, other, f.User); await WaitForGate(f, ((SqlConnection)admin.Database.GetDbConnection()).ServerProcessId);
            Assert.False(change.IsCompleted);
        }
        finally { barrier.Release.TrySetResult(); await write; await change; }
        await using var check = f.Context(); Assert.Equal("User", (await check.UserTenants.SingleAsync(x => x.UserId == other)).Role);
    }

    [Theory]
    [MemberData(nameof(Configurations))]
    public async Task R01T03_UserListHoldsSharedUntilReadCommitAndReturnsCoherentRoles(bool mars, bool rcsi)
    {
        await using var f = await Database.Create(mars, rcsi); var other = await AddSecondAdmin(f); var barrier = new AuditCommitBarrier { Armed = true };
        await using var reader = f.Context(barrier); await using var admin = f.Context();
        var read = Memberships(reader).GetAsync(f.Tenant, f.User); Task change = Task.CompletedTask;
        try
        {
            await barrier.Entered.Task.WaitAsync(TimeSpan.FromSeconds(10));
            Assert.Equal("Shared", await LockMode(reader, TenantAuthorizationTransactions.Resource(f.Tenant)));
            await admin.Database.OpenConnectionAsync(); change = ChangeRole(f, admin, f.User, other);
            await WaitForGate(f, ((SqlConnection)admin.Database.GetDbConnection()).ServerProcessId); Assert.False(change.IsCompleted);
        }
        finally { barrier.Release.TrySetResult(); await read; await change; }
        Assert.All((await read).Users!, member => Assert.Equal("Admin", member.Role));
        await using var check = f.Context(); Assert.Equal("User", (await check.UserTenants.SingleAsync(x => x.UserId == f.User)).Role);
        var denied = await Memberships(check).GetAsync(f.Tenant, f.User); Assert.Equal("Forbidden", denied.Error); Assert.Null(denied.Users);
    }

    [Theory]
    [MemberData(nameof(Configurations))]
    public async Task R01T04_ListNeverDisclosesUsersWithoutCurrentAdminMembership(bool mars, bool rcsi)
    {
        await using var f = await Database.Create(mars, rcsi); var other = await AddSecondAdmin(f); await using var db = f.Context();
        foreach (var actor in new[] { Guid.NewGuid().ToString(), other })
        {
            if (actor == other) await ChangeRole(f, db, other, f.User);
            var denied = await Memberships(db).GetAsync(f.Tenant, actor); Assert.Equal("Forbidden", denied.Error); Assert.Null(denied.Users);
        }
        Assert.Equal("Forbidden", (await Memberships(db).SetRoleAsync(f.Tenant, other, f.User, "User")).Error);
    }
}
