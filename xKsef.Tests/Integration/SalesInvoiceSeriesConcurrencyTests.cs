using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using xKsef.Application.InvoiceNumbering;
using xKsef.Application.SalesInvoices;
using xKsef.Contracts.InvoiceNumberSeries;
using xKsef.Domain.SalesInvoices;
using xKsef.Infrastructure.Persistence;
using xKsef.Infrastructure.Persistence.Repositories;

namespace xKsef.Tests.Integration;

public sealed partial class BrowserAuthenticationTests
{
    [Fact]
    public async Task SalesInvoice3ELightSeriesValidationWaitsForConcurrentDeactivationAndRetainsTenantIsolation()
    {
        await using var f = await Fixture.CreateAsync(); var (tenant, browser, series) = await NumberingScenarioAsync(f); var foreign = await f.CreateTenantAsync();
        var invoice = await CreateSalesAsync(browser, tenant, IssuanceDraft() with { NumberSeriesId = series.Id });
        using var scope = f.Scope(); var provider = scope.ServiceProvider; var connection = provider.GetRequiredService<AppDbContext>().Database.GetConnectionString()!;
        var arrived = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously); var release = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        await using var writerDb = new AppDbContext(new DbContextOptionsBuilder<AppDbContext>().UseSqlServer(connection).AddInterceptors(new PermissionSaveGate(arrived, release.Task)).Options);
        await using var readerDb = new AppDbContext(new DbContextOptionsBuilder<AppDbContext>().UseSqlServer(connection).Options); await readerDb.Database.OpenConnectionAsync();
        var readerSeries = new InvoiceNumberSeriesRepository(readerDb);
        Assert.True(await readerSeries.IsActiveAsync(tenant, series.Id, default)); Assert.False(await readerSeries.IsActiveAsync(foreign, series.Id, default)); Assert.False(await readerSeries.IsActiveAsync(tenant, Guid.NewGuid(), default));
        var writer = ActivatorUtilities.CreateInstance<InvoiceNumberSeriesService>(provider, new InvoiceNumberSeriesRepository(writerDb));
        var validator = ActivatorUtilities.CreateInstance<SalesInvoiceService>(provider, new SalesInvoiceRepository(readerDb), readerSeries);
        var writing = writer.SetActiveAsync(tenant, series.Id, f.UserId, new SetInvoiceNumberSeriesActiveRequest(series.Version, false));
        await arrived.Task.WaitAsync(TimeSpan.FromSeconds(15));
        Task<SalesInvoiceIssuanceValidationResult>? validating = null; var observedWait = false;
        try
        {
            validating = validator.ValidateIssuanceAsync(tenant, invoice.Id, f.UserId);
            observedWait = await SqlServerLockObserver.SessionAsync(connection, ((SqlConnection)readerDb.Database.GetDbConnection()).ServerProcessId);
        }
        finally
        {
            release.TrySetResult(); await writing.WaitAsync(TimeSpan.FromSeconds(15)); if (validating is not null) await validating.WaitAsync(TimeSpan.FromSeconds(15));
        }
        Assert.True(observedWait, "The validator never reached an observed SQL row/key lock wait.");
        Assert.False((await writing).IsActive); var result = await validating!; Assert.False(result.IsReadyForIssuance); Assert.Contains(result.Errors, x => x.Code == "ActiveSeriesRequired");
        Assert.False(await readerSeries.IsActiveAsync(tenant, series.Id, default)); Assert.False(await readerSeries.IsActiveAsync(foreign, series.Id, default));
        var current = await readerDb.SalesInvoices.AsNoTracking().SingleAsync(x => x.TenantId == tenant && x.Id == invoice.Id);
        Assert.Equal(invoice.Version, Convert.ToBase64String(current.RowVersion)); Assert.Equal(DocumentStatus.Draft, current.DocumentStatus);
        await Assert.ThrowsAsync<KeyNotFoundException>(() => validator.ValidateIssuanceAsync(foreign, invoice.Id, f.UserId));
    }
}
