using System.Data.Common;
using System.Diagnostics;
using System.Text.Json;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.DependencyInjection;
using xKsef.Application.SalesInvoices;
using xKsef.Application.SalesInvoices.Operations;
using xKsef.Domain.SalesInvoices;
using xKsef.Domain.SalesInvoices.History;
using xKsef.Domain.SalesInvoices.Operations;
using xKsef.Infrastructure.Persistence;
using xKsef.Infrastructure.Persistence.Repositories;

namespace xKsef.Tests.Integration;

public sealed partial class BrowserAuthenticationTests
{
    [Theory]
    [InlineData("model")]
    [InlineData("participants")]
    public async Task SalesInvoiceOperationCorrectedInvalidInputConflictsInsteadOfReplayingFailure(string field)
    {
        await using var f = await Fixture.CreateAsync(); var tenant = await f.CreateTenantAsync(); var id = Guid.NewGuid(); var operation = Guid.NewGuid();
        var valid = new SalesInvoiceDraft { ModelVersion = 2, IssuePlace = "Warszawa" };
        var invalid = field == "model" ? valid with { ModelVersion = 0 } : valid with { Participants = null! };
        var failure = await CreateOperationAsync(f, tenant, id, operation, invalid);
        Assert.Equal(SalesInvoiceOperationStatus.Failed, failure.Original!.Status); Assert.Equal("ValidationFailed", failure.Original.Code);
        Assert.True((await CreateOperationAsync(f, tenant, id, operation, invalid)).Replayed);
        var conflict = await Assert.ThrowsAsync<SalesInvoiceOperationConflictException>(() => CreateOperationAsync(f, tenant, id, operation, valid));
        Assert.Equal("OperationKeyReused", conflict.Code);
        Assert.Equal(SalesInvoiceOperationStatus.Succeeded, (await CreateOperationAsync(f, tenant, id, Guid.NewGuid(), valid)).Original!.Status);
    }

    [Fact]
    public async Task SalesInvoiceOperationUnknownStoredHashVersionNeverExecutesOrRewritesOutcome()
    {
        await using var f = await Fixture.CreateAsync(); var tenant = await f.CreateTenantAsync(); var id = Guid.NewGuid(); var operation = Guid.NewGuid();
        var first = await CreateOperationAsync(f, tenant, id, operation, new());
        using var scope = f.Scope(); var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        await db.Database.ExecuteSqlInterpolatedAsync($"UPDATE SalesInvoiceOperations SET HashVersion='unsupported/test' WHERE TenantId={tenant} AND OperationId={operation}");
        var before = await db.Set<SalesInvoiceOperation>().AsNoTracking().SingleAsync(x => x.TenantId == tenant && x.OperationId == operation);
        var error = await Assert.ThrowsAsync<SalesInvoiceOperationConflictException>(() => CreateOperationAsync(f, tenant, id, operation, new()));
        Assert.Equal("UnsupportedHashVersion", error.Code);
        var after = await db.Set<SalesInvoiceOperation>().AsNoTracking().SingleAsync(x => x.TenantId == tenant && x.OperationId == operation);
        Assert.Equal(before.RowVersion, after.RowVersion); Assert.Equal(first.Original!.Version, Convert.ToBase64String(after.ResultVersion!));
        Assert.Single(await db.Set<SalesInvoiceBusinessEvent>().Where(x => x.InvoiceId == id).ToArrayAsync());
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task SalesInvoiceOperationHardProcessKillRollsBackUncommittedWorkOrReplaysCommittedWork(bool committed)
    {
        await using var f = await Fixture.CreateAsync(); var tenant = await f.CreateTenantAsync(); var id = Guid.NewGuid(); var operation = Guid.NewGuid(); var draft = new SalesInvoiceDraft();
        var root = new DirectoryInfo(AppContext.BaseDirectory); while (root is not null && !File.Exists(Path.Combine(root.FullName, "xKsef.slnx"))) root = root.Parent;
        Assert.NotNull(root); var configuration = new DirectoryInfo(AppContext.BaseDirectory).Parent!.Name;
        var assembly = Path.Combine(root.FullName, "xKsef.Tests.OperationReplayProbe", "bin", configuration, "net10.0", "xKsef.Tests.OperationReplayProbe.dll");
        var start = new ProcessStartInfo("dotnet") { RedirectStandardOutput = true, RedirectStandardError = true, UseShellExecute = false, CreateNoWindow = true };
        start.ArgumentList.Add(assembly); start.ArgumentList.Add(SqlServerTestDatabase.DatabaseName);
        start.Environment["XKSEF_TEST_REPLAY_INPUT"] = JsonSerializer.Serialize(new { Tenant = tenant, Invoice = id, Operation = operation, Actor = f.UserId, Draft = draft });
        start.Environment["XKSEF_TEST_PROBE_MODE"] = committed ? "committed" : "uncommitted";
        using var process = Process.Start(start)!;
        try { Assert.Equal("READY", await process.StandardOutput.ReadLineAsync().WaitAsync(TimeSpan.FromSeconds(30))); }
        finally { if (!process.HasExited) process.Kill(entireProcessTree: true); await process.WaitForExitAsync().WaitAsync(TimeSpan.FromSeconds(10)); }
        Assert.NotEqual(Environment.ProcessId, process.Id); Assert.NotEqual(0, process.ExitCode);
        var retry = await CreateOperationAsync(f, tenant, id, operation, draft);
        Assert.Equal(committed, retry.Replayed); Assert.Equal(SalesInvoiceOperationStatus.Succeeded, retry.Original!.Status);
        using var scope = f.Scope(); var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        Assert.Single(await db.SalesInvoices.Where(x => x.Id == id).ToArrayAsync());
        Assert.Single(await db.Set<SalesInvoiceBusinessEvent>().Where(x => x.InvoiceId == id).ToArrayAsync());
        Assert.Equal(SalesInvoiceOperationStatus.Succeeded, Assert.Single(await db.Set<SalesInvoiceOperation>().Where(x => x.TenantId == tenant).ToArrayAsync()).Status);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task SalesInvoiceOperationAmbiguousCommitExceptionIsResolvedByRetryWithoutDuplicateWrites(bool afterCommit)
    {
        await using var f = await Fixture.CreateAsync(); var tenant = await f.CreateTenantAsync(); var id = Guid.NewGuid(); var operation = Guid.NewGuid();
        using var scope = f.Scope(); var connection = scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.GetConnectionString();
        await using (var db = new AppDbContext(new DbContextOptionsBuilder<AppDbContext>().UseSqlServer(connection).AddInterceptors(new CommitResponseFailure(afterCommit)).Options))
        {
            var repository = new SalesInvoiceRepository(db); var executor = new SalesInvoiceOperationExecutor(db, repository, f.Clock);
            await Assert.ThrowsAsync<IOException>(() => executor.ExecuteAsync(new(tenant, operation, id, f.UserId, SalesInvoiceOperationKind.Create, null, new SalesInvoiceDraft()), _ => Task.CompletedTask, async ct =>
            {
                await repository.AddAsync(SalesInvoice.Create(tenant, new(), f.UserId, f.Clock.GetUtcNow(), new(), invoiceId: id), ct); return new("Created");
            }));
        }
        var result = await CreateOperationAsync(f, tenant, id, operation, new()); Assert.Equal(afterCommit, result.Replayed);
        var check = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        Assert.Single(await check.SalesInvoices.Where(x => x.Id == id).ToArrayAsync());
        Assert.Single(await check.Set<SalesInvoiceBusinessEvent>().Where(x => x.InvoiceId == id).ToArrayAsync());
        Assert.Single(await check.Set<SalesInvoiceOperation>().Where(x => x.TenantId == tenant).ToArrayAsync());
    }

    private sealed class CommitResponseFailure(bool afterCommit) : DbTransactionInterceptor
    {
        public override ValueTask<InterceptionResult> TransactionCommittingAsync(DbTransaction transaction, TransactionEventData eventData, InterceptionResult result, CancellationToken cancellationToken = default)
            => afterCommit ? ValueTask.FromResult(result) : throw new IOException("Simulated unknown commit result before SQL COMMIT.");
        public override Task TransactionCommittedAsync(DbTransaction transaction, TransactionEndEventData eventData, CancellationToken cancellationToken = default)
            => afterCommit ? throw new IOException("Simulated lost commit acknowledgement after SQL COMMIT.") : Task.CompletedTask;
    }

    [Theory]
    [InlineData("approve")]
    [InlineData("delete")]
    [InlineData("save")]
    public async Task SalesInvoiceOperationOrdinaryDraftSaveLocksHeaderBeforeChildrenAndCompetingWrites(string other)
    {
        await using var f = await Fixture.CreateAsync(); var (tenant, browser, series) = await NumberingScenarioAsync(f);
        var created = await CreateSalesAsync(browser, tenant, IssuanceDraft() with { NumberSeriesId = series.Id });
        using var scope = f.Scope(); var provider = scope.ServiceProvider; var connection = provider.GetRequiredService<AppDbContext>().Database.GetConnectionString();
        var staged = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously); var release = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        await using var writer = new AppDbContext(new DbContextOptionsBuilder<AppDbContext>().UseSqlServer(connection).AddInterceptors(new DraftWriteGate(staged, release.Task)).Options);
        var repository = new SalesInvoiceRepository(writer); var invoice = (await repository.GetAsync(tenant, created.Id, true, default))!;
        invoice.UpdateDraft(invoice.ToDraft() with { Notes = "ordinary save" }, f.UserId, f.Clock.GetUtcNow(), new());
        await using var competitor = new AppDbContext(new DbContextOptionsBuilder<AppDbContext>().UseSqlServer(connection).Options);
        var competingRepository = new SalesInvoiceRepository(competitor);
        var stale = other == "approve" ? null : (await competingRepository.GetAsync(tenant, created.Id, true, default))!;
        var saving = repository.SaveAsync(invoice, Convert.FromBase64String(created.Version), default);
        await staged.Task.WaitAsync(TimeSpan.FromSeconds(10));
        Task competing;
        if (other == "approve") competing = OperationAsync(f, s => s.ApproveAsync(tenant, f.UserId, created.Id, Guid.NewGuid(), Convert.FromBase64String(created.Version), created.Revision));
        else
        {

            if (other == "delete") { competitor.Remove(stale!); competing = competitor.SaveChangesAsync(); }
            else { stale!.UpdateDraft(stale.ToDraft() with { Notes = "competing save" }, f.UserId, f.Clock.GetUtcNow(), new()); competing = competingRepository.SaveAsync(stale, stale.RowVersion, default); }
        }
        try { await Task.Delay(150); Assert.False(competing.IsCompleted); }
        finally { release.TrySetResult(); }
        await saving.WaitAsync(TimeSpan.FromSeconds(10));
        if (other == "approve") Assert.Equal(SalesInvoiceOperationStatus.Failed, (await ((Task<SalesInvoiceOperationResult>)competing).WaitAsync(TimeSpan.FromSeconds(10))).Original!.Status);
        else if (other == "delete") await Assert.ThrowsAsync<DbUpdateConcurrencyException>(() => competing);
        else await Assert.ThrowsAsync<SalesInvoiceConflictException>(() => competing);
        using var checkScope = f.Scope(); var check = checkScope.ServiceProvider.GetRequiredService<AppDbContext>();
        var saved = await new SalesInvoiceRepository(check).GetAsync(tenant, created.Id, false, default);
        Assert.Equal("ordinary save", saved!.ToDraft().Notes); Assert.Equal(DocumentStatus.Draft, saved.DocumentStatus); Assert.Empty(saved.Approvals);
        Assert.Single(await check.Set<SalesInvoiceBusinessEvent>().Where(x => x.InvoiceId == created.Id).ToArrayAsync());
        Assert.Equal(created.Revision + 1, saved.Revision);
    }

    private sealed class DraftWriteGate(TaskCompletionSource staged, Task release) : SaveChangesInterceptor
    {
        public override async ValueTask<InterceptionResult<int>> SavingChangesAsync(DbContextEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default)
        {
            // AppDbContext calls base.SaveChanges after the document/header guards, before any EF child DML.
            // A noncolliding edit no longer executes an ordinal staging UPDATE.
            staged.TrySetResult(); await release.WaitAsync(TimeSpan.FromSeconds(15), cancellationToken);
            return result;
        }
    }

    [Fact]
    public async Task SalesInvoiceOperationHeldOrdinaryDraftWriteAllowsIndependentDraftCreationAndUpdate()
    {
        await using var f = await Fixture.CreateAsync(); var tenant = await f.CreateTenantAsync(); var id = Guid.NewGuid();
        await CreateOperationAsync(f, tenant, id, Guid.NewGuid(), new());
        var independent = await CreateOperationAsync(f, tenant, Guid.NewGuid(), Guid.NewGuid(), new());
        using var scope = f.Scope(); var connection = scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.GetConnectionString();
        var staged = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously); var release = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        await using var writer = new AppDbContext(new DbContextOptionsBuilder<AppDbContext>().UseSqlServer(connection).AddInterceptors(new DraftWriteGate(staged, release.Task)).Options);
        var repository = new SalesInvoiceRepository(writer); var invoice = (await repository.GetAsync(tenant, id, true, default))!;
        invoice.UpdateDraft(invoice.ToDraft() with { Notes = "held" }, f.UserId, f.Clock.GetUtcNow(), new());
        var saving = repository.SaveAsync(invoice, invoice.RowVersion, default); await staged.Task.WaitAsync(TimeSpan.FromSeconds(10));
        try
        {
            var created = await CreateOperationAsync(f, tenant, Guid.NewGuid(), Guid.NewGuid(), new()).WaitAsync(TimeSpan.FromSeconds(5));
            Assert.Equal(SalesInvoiceOperationStatus.Succeeded, created.Original!.Status);
            using var otherScope = f.Scope();
            var changed = await otherScope.ServiceProvider.GetRequiredService<ISalesInvoiceService>().UpdateAsync(tenant, independent.Current!.Id, f.UserId, independent.Current.RowVersion, independent.Current.ToDraft() with { Notes = "parallel" }).WaitAsync(TimeSpan.FromSeconds(5));
            Assert.Equal("parallel", changed.ToDraft().Notes); Assert.False(saving.IsCompleted);
        }
        finally { release.TrySetResult(); }
        await saving.WaitAsync(TimeSpan.FromSeconds(10));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task SalesInvoiceOperationDocumentLockTimeoutAndCancellationLeaveNoOutcome(bool cancel)
    {
        await using var f = await Fixture.CreateAsync(); var tenant = await f.CreateTenantAsync(); var id = Guid.NewGuid(); var operation = Guid.NewGuid();
        using var scope = f.Scope(); var connection = scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.GetConnectionString();
        await using var holder = new AppDbContext(new DbContextOptionsBuilder<AppDbContext>().UseSqlServer(connection).Options);
        await using var transaction = await holder.Database.BeginTransactionAsync();
        var resource = $"xKsef:invoice:{tenant:N}:{id:N}";
        await holder.Database.ExecuteSqlInterpolatedAsync($"DECLARE @r int; EXEC @r=sys.sp_getapplock @Resource={resource},@LockMode='Exclusive',@LockOwner='Transaction',@LockTimeout=1000; IF @r<0 THROW 51090,'Test lock unavailable',1;");
        using var workerScope = f.Scope(); var service = workerScope.ServiceProvider.GetRequiredService<ISalesInvoiceOperations>();
        using var cancellation = new CancellationTokenSource(); if (cancel) cancellation.CancelAfter(TimeSpan.FromMilliseconds(300));
        var call = service.CreateAsync(tenant, f.UserId, id, operation, new(), cancellation.Token);
        try
        {
            if (cancel) await Assert.ThrowsAnyAsync<OperationCanceledException>(() => call);
            else Assert.Equal("InvoiceOperationInProgress", (await Assert.ThrowsAsync<SalesInvoiceOperationConflictException>(() => call)).Code);
        }
        finally { await transaction.RollbackAsync(); }
        Assert.Equal(SalesInvoiceOperationStatus.Succeeded, (await CreateOperationAsync(f, tenant, id, operation, new())).Original!.Status);
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        Assert.Single(await db.Set<SalesInvoiceBusinessEvent>().Where(x => x.InvoiceId == id).ToArrayAsync());
        Assert.Single(await db.Set<SalesInvoiceOperation>().Where(x => x.TenantId == tenant).ToArrayAsync());
    }

    [Fact]
    public async Task SalesInvoiceOperationRealSqlDeadlock1205RollsBackWorkAndSameKeyCanRetry()
    {
        await using var f = await Fixture.CreateAsync(); var tenant = await f.CreateTenantAsync(); var id = Guid.NewGuid(); var otherId = Guid.NewGuid(); var operation = Guid.NewGuid();
        var first = await CreateOperationAsync(f, tenant, id, Guid.NewGuid(), new()); await CreateOperationAsync(f, tenant, otherId, Guid.NewGuid(), new());
        using var scope = f.Scope(); var connection = scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.GetConnectionString();
        await using var worker = new AppDbContext(new DbContextOptionsBuilder<AppDbContext>().UseSqlServer(connection).Options);
        await using var blocker = new AppDbContext(new DbContextOptionsBuilder<AppDbContext>().UseSqlServer(connection).Options);
        await worker.Database.OpenConnectionAsync(); await worker.Database.ExecuteSqlRawAsync("SET DEADLOCK_PRIORITY LOW");
        await using var blockingTransaction = await blocker.Database.BeginTransactionAsync();
        await blocker.Database.SqlQuery<int>($"SELECT COUNT(*) AS Value FROM SalesInvoices WITH(UPDLOCK,ROWLOCK) WHERE TenantId={tenant} AND Id={otherId}").SingleAsync();
        var written = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously); var proceed = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var repository = new SalesInvoiceRepository(worker); var executor = new SalesInvoiceOperationExecutor(worker, repository, f.Clock);
        var command = new SalesInvoiceOperationCommand(tenant, operation, id, f.UserId, SalesInvoiceOperationKind.Approve, first.Current!.RowVersion, new SalesInvoiceRevisionInput(first.Current.Revision));
        var call = executor.ExecuteAsync(command, _ => Task.CompletedTask, async ct =>
        {
            var invoice = (await repository.GetAsync(tenant, id, true, ct))!;
            invoice.UpdateDraft(invoice.ToDraft() with { Notes = "must roll back" }, f.UserId, f.Clock.GetUtcNow(), new());
            await repository.SaveAsync(invoice, invoice.RowVersion, ct); written.SetResult(); await proceed.Task;
            // Deliberately inverted raw SQL in the test creates a real SQL Server deadlock, not a synthetic exception.
            await worker.Database.SqlQuery<int>($"SELECT COUNT(*) AS Value FROM SalesInvoices WITH(UPDLOCK,ROWLOCK) WHERE TenantId={tenant} AND Id={otherId}").SingleAsync(ct);
            return new("Test");
        });
        await written.Task.WaitAsync(TimeSpan.FromSeconds(10));
        var competing = blocker.Database.SqlQuery<int>($"SELECT COUNT(*) AS Value FROM SalesInvoices WITH(UPDLOCK,ROWLOCK) WHERE TenantId={tenant} AND Id={id}").SingleAsync();
        proceed.SetResult();
        var deadlock = await Assert.ThrowsAsync<SalesInvoiceOperationConflictException>(() => call.WaitAsync(TimeSpan.FromSeconds(20)));
        Assert.Equal("ConcurrencyConflict", deadlock.Code);
        var cause = deadlock.InnerException; while (cause is not SqlException && cause?.InnerException is not null) cause = cause.InnerException;
        Assert.Equal(1205, Assert.IsType<SqlException>(cause).Number);
        await competing.WaitAsync(TimeSpan.FromSeconds(10)); await blockingTransaction.RollbackAsync();
        var check = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        Assert.False(await check.Set<SalesInvoiceOperation>().AnyAsync(x => x.TenantId == tenant && x.OperationId == operation));
        Assert.Single(await check.Set<SalesInvoiceBusinessEvent>().Where(x => x.InvoiceId == id).ToArrayAsync());
        Assert.Null((await new SalesInvoiceRepository(check).GetAsync(tenant, id, false, default))!.ToDraft().Notes);
        var retry = await executor.ExecuteAsync(command, _ => Task.CompletedTask, _ => Task.FromResult(new SalesInvoiceOperationEffect("Retried")));
        Assert.False(retry.Replayed); Assert.Equal(SalesInvoiceOperationStatus.Succeeded, retry.Original!.Status);
    }

    [Fact]
    public async Task SalesInvoiceOperationSqlHeaderLockTimeout1222RollsBackAndCanRetry()
    {
        await using var f = await Fixture.CreateAsync(); var tenant = await f.CreateTenantAsync(); var id = Guid.NewGuid(); var operation = Guid.NewGuid();
        var first = await CreateOperationAsync(f, tenant, id, Guid.NewGuid(), new());
        using var scope = f.Scope(); var connection = scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.GetConnectionString();
        await using var holder = new AppDbContext(new DbContextOptionsBuilder<AppDbContext>().UseSqlServer(connection).Options);
        await using var hold = await holder.Database.BeginTransactionAsync();
        await holder.Database.SqlQuery<int>($"SELECT COUNT(*) AS Value FROM SalesInvoices WITH(UPDLOCK,ROWLOCK) WHERE TenantId={tenant} AND Id={id}").SingleAsync();
        await using var worker = new AppDbContext(new DbContextOptionsBuilder<AppDbContext>().UseSqlServer(connection).Options);
        await worker.Database.OpenConnectionAsync(); await worker.Database.ExecuteSqlRawAsync("SET LOCK_TIMEOUT 300");
        var executor = new SalesInvoiceOperationExecutor(worker, new SalesInvoiceRepository(worker), f.Clock);
        var command = new SalesInvoiceOperationCommand(tenant, operation, id, f.UserId, SalesInvoiceOperationKind.Approve, first.Current!.RowVersion, new SalesInvoiceRevisionInput(first.Current.Revision));
        var error = await Assert.ThrowsAsync<SalesInvoiceOperationConflictException>(() => executor.ExecuteAsync(command, _ => Task.CompletedTask, _ => throw new IOException("Must not execute while the header is locked.")));
        Assert.Equal("ConcurrencyConflict", error.Code); await hold.RollbackAsync();
        var retry = await executor.ExecuteAsync(command, _ => Task.CompletedTask, _ => Task.FromResult(new SalesInvoiceOperationEffect("Retried")));
        Assert.False(retry.Replayed); Assert.Equal(SalesInvoiceOperationStatus.Succeeded, retry.Original!.Status);
        Assert.Single(await worker.Set<SalesInvoiceBusinessEvent>().Where(x => x.InvoiceId == id).ToArrayAsync());
    }
}
