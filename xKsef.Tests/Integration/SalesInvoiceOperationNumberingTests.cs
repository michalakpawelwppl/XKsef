using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using xKsef.Application.InvoiceNumbering;
using xKsef.Application.SalesInvoices;
using xKsef.Application.SalesInvoices.Snapshots;
using xKsef.Application.Tenants;
using xKsef.Domain.InvoiceNumberSeries;
using xKsef.Domain.SalesInvoices;
using xKsef.Domain.SalesInvoices.Operations;
using xKsef.Infrastructure.Persistence;
using xKsef.Infrastructure.Persistence.Repositories;
using NumberSeries = xKsef.Domain.InvoiceNumberSeries.InvoiceNumberSeries;
using System.Data.Common;
using Microsoft.EntityFrameworkCore.Diagnostics;
using xKsef.Contracts.InvoiceNumberSeries;

namespace xKsef.Tests.Integration;

public sealed partial class BrowserAuthenticationTests
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task SalesInvoiceOperationCounterLockTimeoutOrCancellationRollsBackAndAllowsSameKey(bool cancel)
    {
        await using var f = await Fixture.CreateAsync(); var (tenant, browser, series) = await NumberingScenarioAsync(f);
        var invoice = await NumberingInvoiceAsync(browser, tenant, series.Id); var command = NumberCommand(invoice);
        using var scope = f.Scope(); var provider = scope.ServiceProvider; var connection = provider.GetRequiredService<AppDbContext>().Database.GetConnectionString();
        await using var holder = new AppDbContext(new DbContextOptionsBuilder<AppDbContext>().UseSqlServer(connection).Options); await using var hold = await holder.Database.BeginTransactionAsync();
        var resource = $"xKsef:counter:{tenant:N}:{series.Id:N}:2026";
        await holder.Database.ExecuteSqlInterpolatedAsync($"DECLARE @r int; EXEC @r=sys.sp_getapplock @Resource={resource},@LockMode='Exclusive',@LockOwner='Transaction',@LockTimeout=1000; IF @r<0 THROW 51090,'Test lock unavailable',1;");
        await using var worker = new AppDbContext(new DbContextOptionsBuilder<AppDbContext>().UseSqlServer(connection).Options); var invoices = new SalesInvoiceRepository(worker);
        var entered = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var repository = new ObservedCounterRepository(new InvoiceNumberingRepository(worker, invoices, f.Clock), entered);
        var service = new InvoiceNumberingService(repository, provider.GetRequiredService<ITenantPermissionService>(), new UnavailableInvoiceIssuanceOutcomeSource(), f.Clock, provider.GetRequiredService<ISalesInvoiceApprovalSnapshotReader>(), new SalesInvoiceOperationExecutor(worker, invoices, f.Clock));
        using var cancellation = new CancellationTokenSource(); var call = service.ReserveAsync(tenant, f.UserId, command, cancellation.Token);
        await entered.Task.WaitAsync(TimeSpan.FromSeconds(10)); if (cancel) cancellation.Cancel();
        try
        {
            if (cancel) await Assert.ThrowsAnyAsync<OperationCanceledException>(() => call);
            else Assert.Equal("ConcurrencyConflict", (await Assert.ThrowsAsync<InvoiceNumberingConflictException>(() => call)).Code);
        }
        finally { await hold.RollbackAsync(); }
        var db = provider.GetRequiredService<AppDbContext>();
        Assert.False(await db.Set<SalesInvoiceOperation>().AnyAsync(x => x.TenantId == tenant && x.OperationId == command.OperationId));
        Assert.False(await db.Set<InvoiceNumberReservation>().AnyAsync(x => x.TenantId == tenant));
        Assert.False(await db.Set<InvoiceNumberCounter>().AnyAsync(x => x.TenantId == tenant));
        var retry = await ReserveNumberAsync(f, tenant, command); Assert.Equal(1, retry.NumericValue);
        Assert.Equal(retry.Id, (await ReserveNumberAsync(f, tenant, command)).Id);
    }

    [Fact]
    public async Task SalesInvoiceOperationUncertainCounterStopsNewAllocationButOtherCountersContinue()
    {
        await using var f = await Fixture.CreateAsync(); var (tenant, browser, series) = await NumberingScenarioAsync(f); var independent = await CreateSeriesAsync(browser, tenant, SeriesConfiguration("OTHER"));
        var first = await ReserveNumberAsync(f, tenant, NumberCommand(await NumberingInvoiceAsync(browser, tenant, series.Id)));
        await NumberActionAsync(f, s => s.MarkUncertainAsync(tenant, first.InvoiceId, first.OperationId, f.UserId, "Test timeout"));
        var next = await NumberingInvoiceAsync(browser, tenant, series.Id); var blockedCommand = NumberCommand(next);
        var conflict = await Assert.ThrowsAsync<InvoiceNumberingConflictException>(() => ReserveNumberAsync(f, tenant, blockedCommand)); Assert.Equal("CounterOutcomeUnresolved", conflict.Code);
        var other = await ReserveNumberAsync(f, tenant, NumberCommand(await NumberingInvoiceAsync(browser, tenant, independent.Id))); Assert.Equal(1, other.NumericValue);
        using (var scope = f.Scope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            Assert.Equal(SalesInvoiceOperationStatus.InProgress, (await db.Set<SalesInvoiceOperation>().SingleAsync(x => x.TenantId == tenant && x.OperationId == first.OperationId)).Status);
            Assert.Equal(2, (await db.Set<InvoiceNumberCounter>().SingleAsync(x => x.TenantId == tenant && x.SeriesId == series.Id)).NextValue);
        }
        await ResolveTestNumberAsync(f, tenant, first, false);
        var resumed = await ReserveNumberAsync(f, tenant, NumberCommand(next)); Assert.Equal(first.NumericValue, resumed.NumericValue);
        // A terminal business rejection is replayed; explicitly starting again uses a new OperationId.
        var repeated = await Assert.ThrowsAsync<InvoiceNumberingConflictException>(() => ReserveNumberAsync(f, tenant, blockedCommand)); Assert.Equal("CounterOutcomeUnresolved", repeated.Code);
    }

    [Fact]
    public async Task SalesInvoiceOperationHeldCounterDoesNotSerializeAnIndependentCounterInSameTenant()
    {
        await using var f = await Fixture.CreateAsync(); var (tenant, browser, series) = await NumberingScenarioAsync(f); var independent = await CreateSeriesAsync(browser, tenant, SeriesConfiguration("OTHER"));
        var one = NumberCommand(await NumberingInvoiceAsync(browser, tenant, series.Id)); var two = NumberCommand(await NumberingInvoiceAsync(browser, tenant, independent.Id));
        using var scope = f.Scope(); var provider = scope.ServiceProvider; var connection = provider.GetRequiredService<AppDbContext>().Database.GetConnectionString();
        await using var holder = new AppDbContext(new DbContextOptionsBuilder<AppDbContext>().UseSqlServer(connection).Options); await using var hold = await holder.Database.BeginTransactionAsync();
        var resource = $"xKsef:counter:{tenant:N}:{series.Id:N}:2026";
        await holder.Database.ExecuteSqlInterpolatedAsync($"DECLARE @r int; EXEC @r=sys.sp_getapplock @Resource={resource},@LockMode='Exclusive',@LockOwner='Transaction',@LockTimeout=1000; IF @r<0 THROW 51090,'Test lock unavailable',1;");
        await using var worker = new AppDbContext(new DbContextOptionsBuilder<AppDbContext>().UseSqlServer(connection).Options); var invoices = new SalesInvoiceRepository(worker);
        var entered = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously); var repository = new ObservedCounterRepository(new InvoiceNumberingRepository(worker, invoices, f.Clock), entered);
        var service = new InvoiceNumberingService(repository, provider.GetRequiredService<ITenantPermissionService>(), new UnavailableInvoiceIssuanceOutcomeSource(), f.Clock, provider.GetRequiredService<ISalesInvoiceApprovalSnapshotReader>(), new SalesInvoiceOperationExecutor(worker, invoices, f.Clock));
        var waiting = service.ReserveAsync(tenant, f.UserId, one);
        try
        {
            await entered.Task.WaitAsync(TimeSpan.FromSeconds(10));
            var parallel = await ReserveNumberAsync(f, tenant, two).WaitAsync(TimeSpan.FromSeconds(5));
            Assert.Equal(1, parallel.NumericValue); Assert.False(waiting.IsCompleted);
        }
        finally { await hold.RollbackAsync(); }
        Assert.Equal(1, (await waiting).NumericValue);
    }

    [Fact]
    public async Task SalesInvoiceOperationUnapprovalAndReservationCannotBothWinTheSameVersion()
    {
        await using var f = await Fixture.CreateAsync(); var (tenant, browser, series) = await NumberingScenarioAsync(f); var invoice = await NumberingInvoiceAsync(browser, tenant, series.Id);
        var start = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        async Task<bool> Reserve() { await start.Task; try { await ReserveNumberAsync(f, tenant, NumberCommand(invoice)); return true; } catch (InvoiceNumberingConflictException) { return false; } }
        async Task<bool> Unapprove() { await start.Task; var result = await OperationAsync(f, s => s.UnapproveAsync(tenant, f.UserId, invoice.Id, Guid.NewGuid(), Convert.FromBase64String(invoice.Version), invoice.Revision)); return result.Original?.Status == SalesInvoiceOperationStatus.Succeeded; }
        var reserve = Reserve(); var unapprove = Unapprove(); start.SetResult(); var results = await Task.WhenAll(reserve, unapprove); Assert.Single(results, x => x);
        using var scope = f.Scope(); var db = scope.ServiceProvider.GetRequiredService<AppDbContext>(); var row = await db.SalesInvoices.AsNoTracking().SingleAsync(x => x.Id == invoice.Id);
        Assert.Equal(results[0] ? DocumentStatus.Approved : DocumentStatus.Draft, row.DocumentStatus);
        Assert.Equal(results[0] ? 1 : 0, await db.Set<InvoiceNumberReservation>().CountAsync(x => x.InvoiceId == invoice.Id));
    }

    [Fact]
    public async Task SalesInvoiceOperationFirstAllocationPreventsAConcurrentResetModeChange()
    {
        await using var f = await Fixture.CreateAsync(); var (tenant, browser, series) = await NumberingScenarioAsync(f); var command = NumberCommand(await NumberingInvoiceAsync(browser, tenant, series.Id));
        using var scope = f.Scope(); var provider = scope.ServiceProvider; var connection = provider.GetRequiredService<AppDbContext>().Database.GetConnectionString();
        var read = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously); var release = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously); var updateEntered = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        await using var worker = new AppDbContext(new DbContextOptionsBuilder<AppDbContext>().UseSqlServer(connection).Options); var invoices = new SalesInvoiceRepository(worker);
        var repository = new ObservedCounterRepository(new InvoiceNumberingRepository(worker, invoices, f.Clock), new(TaskCreationOptions.RunContinuationsAsynchronously), read, release.Task);
        var numbering = new InvoiceNumberingService(repository, provider.GetRequiredService<ITenantPermissionService>(), new UnavailableInvoiceIssuanceOutcomeSource(), f.Clock, provider.GetRequiredService<ISalesInvoiceApprovalSnapshotReader>(), new SalesInvoiceOperationExecutor(worker, invoices, f.Clock));
        await using var editor = new AppDbContext(new DbContextOptionsBuilder<AppDbContext>().UseSqlServer(connection).AddInterceptors(new SeriesWriteObserved(updateEntered)).Options);
        var administration = new InvoiceNumberSeriesService(new InvoiceNumberSeriesRepository(editor), provider.GetRequiredService<ITenantPermissionService>(), f.Clock);
        var allocation = numbering.ReserveAsync(tenant, f.UserId, command); await read.Task.WaitAsync(TimeSpan.FromSeconds(10));
        var update = administration.UpdateAsync(tenant, series.Id, f.UserId, new UpdateInvoiceNumberSeriesRequest(series.Version, series.Configuration with { ResetMode = 0 }));
        try { await updateEntered.Task.WaitAsync(TimeSpan.FromSeconds(10)); Assert.False(update.IsCompleted); }
        finally { release.TrySetResult(); }
        Assert.Equal(1, (await allocation).NumericValue);
        var conflict = await Assert.ThrowsAsync<InvoiceNumberSeriesConflictException>(() => update); Assert.Equal("ResetModeLocked", conflict.Code);
    }

    private sealed class SeriesWriteObserved(TaskCompletionSource entered) : DbCommandInterceptor
    {
        public override ValueTask<InterceptionResult<DbDataReader>> ReaderExecutingAsync(DbCommand command, CommandEventData eventData, InterceptionResult<DbDataReader> result, CancellationToken cancellationToken = default)
        {
            if (command.CommandText.Contains("XLOCK,HOLDLOCK", StringComparison.Ordinal)) entered.TrySetResult(); return ValueTask.FromResult(result);
        }
    }

    private sealed class ObservedCounterRepository(IInvoiceNumberingRepository inner, TaskCompletionSource entered, TaskCompletionSource? seriesRead = null, Task? continueSeries = null) : IInvoiceNumberingRepository
    {
        public Task<T> ExecuteAsync<T>(Guid tenant, Func<CancellationToken, Task<T>> action, CancellationToken ct) => inner.ExecuteAsync(tenant, action, ct);
        public Task<SalesInvoice?> GetInvoiceAsync(Guid tenant, Guid invoice, CancellationToken ct) => inner.GetInvoiceAsync(tenant, invoice, ct);
        public async Task<NumberSeries?> GetSeriesAsync(Guid tenant, Guid series, CancellationToken ct)
        {
            var result = await inner.GetSeriesAsync(tenant, series, ct); seriesRead?.TrySetResult(); if (continueSeries is not null) await continueSeries.WaitAsync(TimeSpan.FromSeconds(15), ct); return result;
        }
        public Task<InvoiceNumberReservation?> GetOperationAsync(Guid tenant, Guid operation, CancellationToken ct) => inner.GetOperationAsync(tenant, operation, ct);
        public Task<IReadOnlyList<InvoiceNumberReservation>> GetReservationsAsync(Guid tenant, CancellationToken ct) => inner.GetReservationsAsync(tenant, ct);
        public Task<IReadOnlyList<string>> GetImportedSalesNumbersAsync(Guid tenant, CancellationToken ct) => inner.GetImportedSalesNumbersAsync(tenant, ct);
        public Task<InvoiceNumberCounter?> GetCounterAsync(Guid tenant, Guid series, int period, CancellationToken ct) => inner.GetCounterAsync(tenant, series, period, ct);
        public Task LockCounterAsync(Guid tenant, Guid series, int period, CancellationToken ct) { entered.TrySetResult(); return inner.LockCounterAsync(tenant, series, period, ct); }
        public Task CompleteOperationAsync(Guid tenant, Guid operation, SalesInvoice invoice, string code, CancellationToken ct) => inner.CompleteOperationAsync(tenant, operation, invoice, code, ct);
        public void AddCounter(InvoiceNumberCounter counter) => inner.AddCounter(counter);
        public void AddReservation(InvoiceNumberReservation reservation) => inner.AddReservation(reservation);
    }
}
