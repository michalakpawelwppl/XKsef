using xKsef.Application.InvoiceNumbering;
using xKsef.Application.SalesInvoices.Snapshots;
using xKsef.Application.Tenants;
using xKsef.Domain.InvoiceNumberSeries;
using xKsef.Domain.SalesInvoices;
using NumberSeries = xKsef.Domain.InvoiceNumberSeries.InvoiceNumberSeries;

namespace xKsef.Tests.Application;

public sealed class InvoiceNumberingStateTests
{
    private static readonly DateTimeOffset Now = new(2026, 11, 29, 12, 0, 0, TimeSpan.Zero);

    [Theory]
    [InlineData(true, false)]
    [InlineData(false, false)]
    [InlineData(true, true)]
    [InlineData(false, true)]
    public async Task VerifiedOutcomeChangesInvoiceAndReservationWithinSameUnitOfWork(bool accepted, bool uncertain)
    {
        var (invoice, reservation) = Pending();
        if (uncertain) { invoice.MarkUncertain(reservation.OperationId, "worker", Now); reservation.Block("worker", Now, "Timeout"); }
        var repository = new Repository(invoice, reservation); var service = Service(repository, Evidence(invoice, reservation, accepted));
        if (accepted) await service.FinalizeAsync(invoice.TenantId, invoice.Id, reservation.OperationId, "worker");
        else await service.ReleaseAsync(invoice.TenantId, invoice.Id, reservation.OperationId, "worker");
        Assert.Equal(1, repository.UnitsOfWork);
        Assert.Equal(accepted ? DocumentStatus.Issued : DocumentStatus.Approved, invoice.DocumentStatus);
        Assert.Equal(accepted ? KsefStatus.Accepted : KsefStatus.Rejected, invoice.KsefStatus);
        Assert.Equal(accepted ? InvoiceNumberReservationState.Finalized : InvoiceNumberReservationState.Released, reservation.State);
        Assert.Equal(accepted, reservation.HoldsNumber);
        var revision = invoice.Revision;
        if (accepted) await service.FinalizeAsync(invoice.TenantId, invoice.Id, reservation.OperationId, "worker");
        else await service.ReleaseAsync(invoice.TenantId, invoice.Id, reservation.OperationId, "worker");
        Assert.Equal(revision, invoice.Revision);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task MissingOrForeignEvidenceCannotReleaseUncertainNumber(bool foreign)
    {
        var (invoice, reservation) = Pending(); invoice.MarkUncertain(reservation.OperationId, "worker", Now); reservation.Block("worker", Now, "Timeout");
        var revision = invoice.Revision;
        var service = Service(new(invoice, reservation), foreign ? Evidence(invoice, reservation, false) with { TenantId = Guid.NewGuid() } : null);
        await Assert.ThrowsAsync<InvoiceNumberingConflictException>(() => service.ReleaseAsync(invoice.TenantId, invoice.Id, reservation.OperationId, "worker"));
        Assert.Equal(revision, invoice.Revision); Assert.Equal(KsefStatus.Processing, invoice.KsefStatus);
        Assert.Equal(InvoiceNumberReservationState.Blocked, reservation.State); Assert.True(reservation.HoldsNumber);
    }

    private static (SalesInvoice, InvoiceNumberReservation) Pending()
    {
        var invoice = SalesInvoice.Create(Guid.NewGuid(), new() { NumberSeriesId = Guid.NewGuid(), PlannedIssueDate = new(2026, 11, 29), Lines = [new() { Id = Guid.NewGuid(), Quantity = 1, UnitPrice = 10 }] }, "creator", Now, new());
        invoice.Approve(invoice.Revision, "approver", Now, "{}");
        var reservation = new InvoiceNumberReservation(invoice.TenantId, invoice.Id, invoice.CurrentApprovalId!.Value, invoice.Revision, "AAAAAAAAAAA=", invoice.NumberSeriesId!.Value, 1, 2026, 1, "FV/1", invoice.PlannedIssueDate!.Value, Guid.NewGuid(), "worker", Now, "Test");
        invoice.BeginOnline(reservation, "worker", Now); return (invoice, reservation);
    }

    [Fact]
    public async Task InvalidUncertaintyReasonCannotPartiallyChangeInvoice()
    {
        var (invoice, reservation) = Pending(); var revision = invoice.Revision;
        var service = Service(new(invoice, reservation), null);
        await Assert.ThrowsAsync<ArgumentException>(() => service.MarkUncertainAsync(invoice.TenantId, invoice.Id, reservation.OperationId, "worker", ""));
        Assert.False(invoice.HasUncertainOutcome); Assert.Equal(revision, invoice.Revision);
        Assert.Equal(InvoiceNumberReservationState.Active, reservation.State);
    }
    private static VerifiedInvoiceIssuanceOutcome Evidence(SalesInvoice invoice, InvoiceNumberReservation reservation, bool accepted) => new(invoice.TenantId, invoice.Id, reservation.OperationId, reservation.Id, reservation.ApprovalId, reservation.FullNumber,
        accepted ? InvoiceIssuanceOutcomeKind.Accepted : InvoiceIssuanceOutcomeKind.DefinitelyNotAccepted, "TestOnly", accepted ? "TEST-KSEF" : null, Now);
    private static InvoiceNumberingService Service(Repository repository, VerifiedInvoiceIssuanceOutcome? evidence) => new(repository, new Permissions(), new Outcomes(evidence), TimeProvider.System, new SalesInvoiceApprovalSnapshotReader(), null!);
    private sealed class Outcomes(VerifiedInvoiceIssuanceOutcome? evidence) : IInvoiceIssuanceOutcomeSource
    {
        public Task<VerifiedInvoiceIssuanceOutcome?> GetVerifiedOutcomeAsync(Guid tenantId, Guid operationId, CancellationToken cancellationToken) => Task.FromResult(evidence);
    }
    private sealed class Permissions : ITenantPermissionService
    {
        public Task<bool> HasPermissionAsync(string userId, Guid tenantId, string permission, CancellationToken cancellationToken = default) => Task.FromResult(true);
    }
    private sealed class Repository(SalesInvoice invoice, InvoiceNumberReservation reservation) : IInvoiceNumberingRepository
    {
        public int UnitsOfWork { get; private set; }
        public async Task<T> ExecuteAsync<T>(Guid tenant, Guid invoiceId, Func<CancellationToken, Task<T>> action, Func<CancellationToken, Task> authorize, CancellationToken cancellationToken) { Assert.Equal(invoice.TenantId, tenant); Assert.Equal(invoice.Id, invoiceId); UnitsOfWork++; var result = await action(cancellationToken); await authorize(cancellationToken); return result; }
        public Task<SalesInvoice?> GetInvoiceAsync(Guid tenant, Guid id, CancellationToken cancellationToken) => Task.FromResult<SalesInvoice?>(tenant == invoice.TenantId && id == invoice.Id ? invoice : null);
        public Task<InvoiceNumberReservation?> GetOperationAsync(Guid tenant, Guid operation, CancellationToken cancellationToken) => Task.FromResult<InvoiceNumberReservation?>(tenant == reservation.TenantId && operation == reservation.OperationId ? reservation : null);
        public Task<NumberSeries?> GetSeriesAsync(Guid tenant, Guid series, CancellationToken cancellationToken) => throw new NotSupportedException();
        public Task<IReadOnlyList<InvoiceNumberReservation>> GetReservationsAsync(Guid tenant, CancellationToken cancellationToken) => throw new NotSupportedException();
        public Task<IReadOnlyList<string>> GetImportedSalesNumbersAsync(Guid tenant, CancellationToken cancellationToken) => throw new NotSupportedException();
        public Task<InvoiceNumberCounter?> GetCounterAsync(Guid tenant, Guid series, int period, CancellationToken cancellationToken) => throw new NotSupportedException();
        public void AddCounter(InvoiceNumberCounter counter) => throw new NotSupportedException();
        public void AddReservation(InvoiceNumberReservation value) => throw new NotSupportedException();
        public Task LockCounterAsync(Guid tenant, Guid series, int period, CancellationToken cancellationToken) => Task.CompletedTask;
        public Task CompleteOperationAsync(Guid tenant, Guid operation, SalesInvoice document, string code, CancellationToken cancellationToken) => Task.CompletedTask;
    }
}
