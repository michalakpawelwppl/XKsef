using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using xKsef.Application.SalesInvoices;
using xKsef.Application.SalesInvoices.Operations;
using xKsef.Application.Tenants;
using xKsef.Contracts.SalesInvoices;
using xKsef.Contracts.Tenants;
using xKsef.Domain.SalesInvoices;
using xKsef.Domain.SalesInvoices.History;
using xKsef.Domain.SalesInvoices.Operations;
using xKsef.Domain.Tenants;
using xKsef.Infrastructure.Persistence;

namespace xKsef.Tests.Integration;

public sealed partial class BrowserAuthenticationTests
{
    private static async Task MakeAdminAsync(Fixture f, Guid tenant)
    {
        using var scope = f.Scope(); await TestAuthorizationWrites.UpdateAsync(scope.ServiceProvider.GetRequiredService<AppDbContext>(), scope.ServiceProvider.GetRequiredService<AppDbContext>().UserTenants.Where(x => x.TenantId == tenant && x.UserId == f.UserId), x => x.Role = "Admin");
    }

    private static async Task<TenantPermissionDto> OverrideAsync(Fixture f, Guid tenant, string permission, string value, string? user = null)
    {
        using var scope = f.Scope(); var service = scope.ServiceProvider.GetRequiredService<ITenantPermissionAdministrationService>();
        var current = (await service.GetAsync(tenant, f.UserId, user ?? f.UserId)).Single(x => x.Permission == permission);
        return await service.SetAsync(tenant, f.UserId, user ?? f.UserId, permission, new(value, current.Version));
    }

    [Fact]
    public async Task SalesInvoice3EHttpCreateReplayPayloadConflictDeletionAndCurrentState()
    {
        await using var f = await Fixture.CreateAsync(); var tenant = await f.CreateTenantAsync(); var browser = f.Browser(); using var login = await browser.LoginAsync(); await browser.CsrfAsync();
        var command = new CreateSalesInvoiceRequest(Guid.NewGuid(), Guid.NewGuid(), new() { Notes = "initial" });
        using var first = await browser.SendAsync(HttpMethod.Post, "/api/sales-invoices", command, tenantId: tenant); Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        var created = (await first.Content.ReadFromJsonAsync<SalesInvoiceOperationResponseDto>())!; Assert.False(created.Replayed); Assert.Equal("Succeeded", created.Original!.Status);
        using var update = await browser.SendAsync(HttpMethod.Put, $"/api/sales-invoices/{command.InvoiceId}", new UpdateSalesInvoiceRequest(created.Current!.Version, created.Current.Draft with { Notes = "changed" }), tenantId: tenant);
        Assert.Equal(HttpStatusCode.OK, update.StatusCode); var changed = (await ReadSalesDocumentAsync(update.Content))!;
        using var repeated = await browser.SendAsync(HttpMethod.Post, "/api/sales-invoices", command, tenantId: tenant); Assert.Equal(HttpStatusCode.OK, repeated.StatusCode);
        var replay = (await repeated.Content.ReadFromJsonAsync<SalesInvoiceOperationResponseDto>())!; Assert.True(replay.Replayed); Assert.Equal(created.Original, replay.Original); Assert.Equal("changed", replay.Current!.Draft.Notes);
        using var conflict = await browser.SendAsync(HttpMethod.Post, "/api/sales-invoices", command with { Data = new() { Notes = "different" } }, tenantId: tenant);
        Assert.Equal(HttpStatusCode.Conflict, conflict.StatusCode); using var error = JsonDocument.Parse(await conflict.Content.ReadAsStringAsync()); Assert.Equal("OperationKeyReused", error.RootElement.GetProperty("code").GetString()); Assert.True(error.RootElement.TryGetProperty("traceId", out _));
        using var staleDelete = await browser.SendAsync(HttpMethod.Delete, $"/api/sales-invoices/{command.InvoiceId}", new DeleteSalesInvoiceRequest(created.Current.Version), tenantId: tenant); Assert.Equal(HttpStatusCode.Conflict, staleDelete.StatusCode);
        using var delete = await browser.SendAsync(HttpMethod.Delete, $"/api/sales-invoices/{command.InvoiceId}", new DeleteSalesInvoiceRequest(changed.Version), tenantId: tenant); Assert.Equal(HttpStatusCode.NoContent, delete.StatusCode);
        using var deletedReplay = await browser.SendAsync(HttpMethod.Post, "/api/sales-invoices", command, tenantId: tenant); Assert.Equal(HttpStatusCode.OK, deletedReplay.StatusCode);
        Assert.Null((await deletedReplay.Content.ReadFromJsonAsync<SalesInvoiceOperationResponseDto>())!.Current);
        using var history = await browser.SendAsync(HttpMethod.Get, $"/api/sales-invoices/{command.InvoiceId}/history", tenantId: tenant); Assert.Equal(HttpStatusCode.OK, history.StatusCode);
        Assert.Single((await history.Content.ReadFromJsonAsync<SalesInvoiceHistoryEntryDto[]>())!);
    }

    [Fact]
    public async Task SalesInvoice3EReadDenyBlocksApiServicesHistoryAndReplayButAdminCanRestoreRights()
    {
        await using var f = await Fixture.CreateAsync(); var tenant = await f.CreateTenantAsync(); await MakeAdminAsync(f, tenant); var other = await f.CreateTenantAsync(); var browser = f.Browser(); using var login = await browser.LoginAsync(); await browser.CsrfAsync();
        var request = new CreateSalesInvoiceRequest(Guid.NewGuid(), Guid.NewGuid(), new());
        using var create = await browser.SendAsync(HttpMethod.Post, "/api/sales-invoices", request, tenantId: tenant); Assert.Equal(HttpStatusCode.Created, create.StatusCode);
        await OverrideAsync(f, tenant, TenantPermissions.SalesInvoicesRead, "Deny");
        foreach (var path in new[] { "/api/sales-invoices", $"/api/sales-invoices/{request.InvoiceId}", $"/api/sales-invoices/{request.InvoiceId}/history", $"/api/sales-invoices/{request.InvoiceId}/operations/{request.OperationId}" })
        { using var denied = await browser.SendAsync(HttpMethod.Get, path, tenantId: tenant); Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode); }
        using var replay = await browser.SendAsync(HttpMethod.Post, "/api/sales-invoices", request, tenantId: tenant); Assert.Equal(HttpStatusCode.Forbidden, replay.StatusCode);
        using (var scope = f.Scope())
        {
            var service = scope.ServiceProvider.GetRequiredService<ISalesInvoiceService>();
            await Assert.ThrowsAsync<TenantPermissionDeniedException>(() => service.GetAsync(tenant, request.InvoiceId, f.UserId));
            await Assert.ThrowsAsync<TenantPermissionDeniedException>(() => service.CreateAsync(tenant, f.UserId, new()));
            Assert.True(await scope.ServiceProvider.GetRequiredService<ITenantPermissionService>().HasPermissionAsync(f.UserId, other, TenantPermissions.SalesInvoicesRead));
        }
        using var admin = await browser.SendAsync(HttpMethod.Get, $"/api/tenants/{tenant}/users/{f.UserId}/permissions"); Assert.Equal(HttpStatusCode.OK, admin.StatusCode);
        await OverrideAsync(f, tenant, TenantPermissions.SalesInvoicesRead, "Inherit");
        using var restored = await browser.SendAsync(HttpMethod.Post, "/api/sales-invoices", request, tenantId: tenant); Assert.Equal(HttpStatusCode.OK, restored.StatusCode);
        Assert.True((await restored.Content.ReadFromJsonAsync<SalesInvoiceOperationResponseDto>())!.Replayed);
    }

    [Fact]
    public async Task SalesInvoice3EPermissionAdministrationRequiresActualAdminAndVersionAndRejectsAdministrativeOverrides()
    {
        await using var f = await Fixture.CreateAsync(); var tenant = await f.CreateTenantAsync(); await MakeAdminAsync(f, tenant);
        using (var scope = f.Scope()) { var db = scope.ServiceProvider.GetRequiredService<AppDbContext>(); db.UserTenants.Add(new() { TenantId = tenant, UserId = f.OtherId, Role = "User" }); await db.SaveChangesAsync(); }
        var member = f.Browser(); using var login = await member.LoginAsync(f.OtherLogin); await member.CsrfAsync();
        using var denied = await member.SendAsync(HttpMethod.Put, $"/api/tenants/{tenant}/users/{f.OtherId}/permissions/SalesInvoices.Approve", new SetTenantPermissionRequest("Allow")); Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
        var admin = f.Browser(); using var adminLogin = await admin.LoginAsync(); await admin.CsrfAsync();
        using var first = await admin.SendAsync(HttpMethod.Put, $"/api/tenants/{tenant}/users/{f.OtherId}/permissions/SalesInvoices.Approve", new SetTenantPermissionRequest("Allow")); Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        var granted = (await first.Content.ReadFromJsonAsync<TenantPermissionDto>())!; Assert.True(granted.Effective); Assert.NotNull(granted.Version);
        using var stale = await admin.SendAsync(HttpMethod.Put, $"/api/tenants/{tenant}/users/{f.OtherId}/permissions/SalesInvoices.Approve", new SetTenantPermissionRequest("Deny")); Assert.Equal(HttpStatusCode.Conflict, stale.StatusCode);
        using var unknown = await admin.SendAsync(HttpMethod.Put, $"/api/tenants/{tenant}/users/{f.OtherId}/permissions/Tenant.PermissionsManage", new SetTenantPermissionRequest("Allow")); Assert.Equal(HttpStatusCode.BadRequest, unknown.StatusCode);
        using var scope2 = f.Scope(); var rights = scope2.ServiceProvider.GetRequiredService<ITenantPermissionService>();
        Assert.True(await rights.HasPermissionAsync(f.OtherId, tenant, TenantPermissions.SalesInvoicesApprove)); Assert.False(await rights.HasPermissionAsync(f.OtherId, tenant, TenantPermissions.SalesInvoicesIssue));
        var dbCheck = scope2.ServiceProvider.GetRequiredService<AppDbContext>();
        Assert.Equal(547, (await Assert.ThrowsAsync<Microsoft.Data.SqlClient.SqlException>(() => SqlServerTestDatabase.ExecuteAuthorizationMaintenanceAsync(dbCheck, tenant, $"UPDATE TenantPermissionOverrides SET Value=3 WHERE TenantId={tenant} AND UserId={f.OtherId}"))).Number);
        var missingUser = Guid.NewGuid().ToString();
        Assert.Equal(547, (await Assert.ThrowsAsync<Microsoft.Data.SqlClient.SqlException>(() => SqlServerTestDatabase.ExecuteAuthorizationMaintenanceAsync(dbCheck, tenant, $"UPDATE TenantPermissionOverrides SET UserId={missingUser} WHERE TenantId={tenant} AND UserId={f.OtherId}"))).Number);
        Assert.Equal(granted.Version, Convert.ToBase64String((await dbCheck.Set<TenantPermissionOverride>().AsNoTracking().SingleAsync(x => x.TenantId == tenant && x.UserId == f.OtherId)).RowVersion));
    }

    [Fact]
    public async Task SalesInvoice3ECombinedApprovalIsAtomicAndRequiresAllRights()
    {
        await using var f = await Fixture.CreateAsync(); var (tenant, browser, series) = await NumberingScenarioAsync(f); var invoice = Guid.NewGuid(); var operation = Guid.NewGuid();
        var invalid = new SaveAndApproveSalesInvoiceRequest(operation, new() { NumberSeriesId = series.Id });
        using var rejected = await browser.SendAsync(HttpMethod.Post, $"/api/sales-invoices/{invoice}/save-and-approve", invalid, tenantId: tenant); Assert.Equal(HttpStatusCode.UnprocessableEntity, rejected.StatusCode);
        using (var scope = f.Scope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>(); Assert.False(await db.SalesInvoices.AnyAsync(x => x.Id == invoice));
            Assert.False(await db.Set<SalesInvoiceBusinessEvent>().AnyAsync(x => x.InvoiceId == invoice)); Assert.Equal(SalesInvoiceOperationStatus.Failed, (await db.Set<SalesInvoiceOperation>().SingleAsync(x => x.OperationId == operation)).Status);
        }
        var valid = invalid with { Data = IssuanceDraft() with { NumberSeriesId = series.Id } };
        using var changedKey = await browser.SendAsync(HttpMethod.Post, $"/api/sales-invoices/{invoice}/save-and-approve", valid, tenantId: tenant); Assert.Equal(HttpStatusCode.Conflict, changedKey.StatusCode);
        valid = valid with { OperationId = Guid.NewGuid() };
        using var created = await browser.SendAsync(HttpMethod.Post, $"/api/sales-invoices/{invoice}/save-and-approve", valid, tenantId: tenant); Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        var approved = (await created.Content.ReadFromJsonAsync<SalesInvoiceOperationResponseDto>())!; Assert.Equal(1, approved.Current!.DocumentStatus);
        using var repeat = await browser.SendAsync(HttpMethod.Post, $"/api/sales-invoices/{invoice}/save-and-approve", valid, tenantId: tenant); Assert.Equal(HttpStatusCode.OK, repeat.StatusCode); Assert.True((await repeat.Content.ReadFromJsonAsync<SalesInvoiceOperationResponseDto>())!.Replayed);
        using var status = await browser.SendAsync(HttpMethod.Get, $"/api/sales-invoices/{invoice}/status", tenantId: tenant); Assert.Equal("Approved", (await status.Content.ReadFromJsonAsync<SalesInvoiceStatusDto>())!.DocumentStatus);
        using var events = await browser.SendAsync(HttpMethod.Get, $"/api/sales-invoices/{invoice}/history", tenantId: tenant); Assert.Equal(2, (await events.Content.ReadFromJsonAsync<SalesInvoiceHistoryEntryDto[]>())!.Length);
        var existing = await CreateSalesAsync(browser, tenant, new() { NumberSeriesId = series.Id });
        var updateRequest = new SaveAndApproveSalesInvoiceRequest(Guid.NewGuid(), new() { NumberSeriesId = series.Id, Notes = "must not survive failed approval" }, existing.Version, existing.Revision);
        using var rejectedUpdate = await browser.SendAsync(HttpMethod.Post, $"/api/sales-invoices/{existing.Id}/save-and-approve", updateRequest, tenantId: tenant); Assert.Equal(HttpStatusCode.UnprocessableEntity, rejectedUpdate.StatusCode);
        using var unchanged = await browser.SendAsync(HttpMethod.Get, $"/api/sales-invoices/{existing.Id}", tenantId: tenant);
        var retained = (await ReadSalesDocumentAsync(unchanged.Content))!; Assert.Equal(existing.Version, retained.Version); Assert.Equal(existing.Revision, retained.Revision); Assert.Equal(existing.Draft.Notes, retained.Draft.Notes);
        updateRequest = updateRequest with { OperationId = Guid.NewGuid(), Data = valid.Data with { Notes = "updated and approved" } };
        using var updatedApproval = await browser.SendAsync(HttpMethod.Post, $"/api/sales-invoices/{existing.Id}/save-and-approve", updateRequest, tenantId: tenant); Assert.True(updatedApproval.StatusCode == HttpStatusCode.OK, await updatedApproval.Content.ReadAsStringAsync());
        var updatedDocument = (await ReadSalesDocumentAsync(updatedApproval.Content))!; Assert.Equal(existing.Revision + 2, updatedDocument.Revision); Assert.Equal(1, updatedDocument.DocumentStatus); Assert.Equal("updated and approved", updatedDocument.Draft.Notes);
        using var updatedReplay = await browser.SendAsync(HttpMethod.Post, $"/api/sales-invoices/{existing.Id}/save-and-approve", updateRequest, tenantId: tenant); Assert.Equal(HttpStatusCode.OK, updatedReplay.StatusCode); Assert.True((await updatedReplay.Content.ReadFromJsonAsync<SalesInvoiceOperationResponseDto>())!.Replayed);
        using var staleUpdate = await browser.SendAsync(HttpMethod.Post, $"/api/sales-invoices/{existing.Id}/save-and-approve", updateRequest with { OperationId = Guid.NewGuid() }, tenantId: tenant); Assert.Equal(HttpStatusCode.Conflict, staleUpdate.StatusCode);
        await OverrideAsync(f, tenant, TenantPermissions.SalesInvoicesEditDraft, "Deny");
        using var denied = await browser.SendAsync(HttpMethod.Post, $"/api/sales-invoices/{Guid.NewGuid()}/save-and-approve", valid with { OperationId = Guid.NewGuid() }, tenantId: tenant); Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
    }

    [Fact]
    public async Task SalesInvoice3EAllowedActionsMatchGuardsAndForeignResourcesRemainUnavailable()
    {
        await using var f = await Fixture.CreateAsync(); var (tenant, browser, series) = await NumberingScenarioAsync(f); var foreign = await f.CreateTenantAsync();
        var invoice = await CreateSalesAsync(browser, tenant, IssuanceDraft() with { NumberSeriesId = series.Id });
        Assert.True(invoice.AllowedActions!.Single(x => x.Action == "approve").Allowed); Assert.False(invoice.AllowedActions!.Single(x => x.Action == "issue").Allowed);
        using var approve = await browser.SendAsync(HttpMethod.Post, $"/api/sales-invoices/{invoice.Id}/approve", new ApproveSalesInvoiceRequest(invoice.Version, invoice.Revision, Guid.NewGuid()), tenantId: tenant); Assert.Equal(HttpStatusCode.OK, approve.StatusCode);
        var approved = (await ReadSalesDocumentAsync(approve.Content))!; Assert.False(approved.AllowedActions!.Single(x => x.Action == "updateDraft").Allowed);
        Assert.True(approved.AllowedActions!.Single(x => x.Action == "unapprove").Allowed);
        using var update = await browser.SendAsync(HttpMethod.Put, $"/api/sales-invoices/{invoice.Id}", new UpdateSalesInvoiceRequest(approved.Version, approved.Draft), tenantId: tenant); Assert.Equal(HttpStatusCode.Conflict, update.StatusCode);
        var operation = (await approve.Content.ReadFromJsonAsync<SalesInvoiceOperationResponseDto>())!.OperationId;
        await OverrideAsync(f, tenant, TenantPermissions.SalesInvoicesApprove, "Deny");
        using var deniedReplay = await browser.SendAsync(HttpMethod.Post, $"/api/sales-invoices/{invoice.Id}/approve", new ApproveSalesInvoiceRequest(invoice.Version, invoice.Revision, operation), tenantId: tenant); Assert.Equal(HttpStatusCode.Forbidden, deniedReplay.StatusCode);
        await OverrideAsync(f, tenant, TenantPermissions.SalesInvoicesApprove, "Inherit");
        using var allowedReplay = await browser.SendAsync(HttpMethod.Post, $"/api/sales-invoices/{invoice.Id}/approve", new ApproveSalesInvoiceRequest(invoice.Version, invoice.Revision, operation), tenantId: tenant); Assert.Equal(HttpStatusCode.OK, allowedReplay.StatusCode);
        Assert.True((await allowedReplay.Content.ReadFromJsonAsync<SalesInvoiceOperationResponseDto>())!.Replayed);
        foreach (var suffix in new[] { "", "/status", "/history", $"/operations/{operation}" })
        { using var response = await browser.SendAsync(HttpMethod.Get, $"/api/sales-invoices/{invoice.Id}{suffix}", tenantId: foreign); Assert.Equal(HttpStatusCode.NotFound, response.StatusCode); }
        using var forged = await browser.SendAsync(HttpMethod.Post, "/api/sales-invoices", new { InvoiceId = Guid.NewGuid(), OperationId = Guid.NewGuid(), Data = new { }, TenantId = tenant, UserId = f.UserId }, tenantId: foreign);
        Assert.Equal(HttpStatusCode.BadRequest, forged.StatusCode);
    }

    [Fact]
    public async Task SalesInvoice3EReplaySelectsStoredV1WhileNewOperationsUseV2()
    {
        await using var f = await Fixture.CreateAsync(); var tenant = await f.CreateTenantAsync(); var invoice = Guid.NewGuid(); var operation = Guid.NewGuid(); var data = new SalesInvoiceDraft();
        var first = await CreateOperationAsync(f, tenant, invoice, operation, data);
        using var scope = f.Scope(); var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        Assert.Equal("sales-invoice/v2", (await db.Set<SalesInvoiceOperation>().SingleAsync(x => x.OperationId == operation)).HashVersion);
        var hash = SalesInvoiceOperationHash.Compute(new(tenant, operation, invoice, f.UserId, SalesInvoiceOperationKind.Create, null, data), "sales-invoice/v1");
        await db.Database.ExecuteSqlInterpolatedAsync($"UPDATE SalesInvoiceOperations SET HashVersion='sales-invoice/v1',InputHash={hash} WHERE TenantId={tenant} AND OperationId={operation}");
        var replay = await CreateOperationAsync(f, tenant, invoice, operation, data); Assert.True(replay.Replayed); Assert.Equal(first.Original, replay.Original);
        Assert.Single(await db.Set<SalesInvoiceBusinessEvent>().Where(x => x.InvoiceId == invoice).ToArrayAsync());
    }

    [Fact]
    public async Task SalesInvoice3EConcurrentHttpCreatesExecuteOnceAndExposeOperationStatus()
    {
        await using var f = await Fixture.CreateAsync(); var tenant = await f.CreateTenantAsync(); var browser = f.Browser(); using var login = await browser.LoginAsync(); await browser.CsrfAsync();
        var command = new CreateSalesInvoiceRequest(Guid.NewGuid(), Guid.NewGuid(), new());
        var responses = await Task.WhenAll(Enumerable.Range(0, 3).Select(_ => browser.SendAsync(HttpMethod.Post, "/api/sales-invoices", command, tenantId: tenant)));
        try
        {
            Assert.Single(responses, x => x.StatusCode == HttpStatusCode.Created);
            Assert.All(responses, x => Assert.Contains(x.StatusCode, new[] { HttpStatusCode.Created, HttpStatusCode.OK, HttpStatusCode.Accepted }));
        }
        finally { foreach (var response in responses) response.Dispose(); }
        using var repeat = await browser.SendAsync(HttpMethod.Post, "/api/sales-invoices", command, tenantId: tenant); Assert.Equal(HttpStatusCode.OK, repeat.StatusCode);
        var original = (await repeat.Content.ReadFromJsonAsync<SalesInvoiceOperationResponseDto>())!.Original!;
        using var status = await browser.SendAsync(HttpMethod.Get, $"/api/sales-invoices/{command.InvoiceId}/operations/{command.OperationId}", tenantId: tenant); Assert.Equal(HttpStatusCode.OK, status.StatusCode);
        var state = (await status.Content.ReadFromJsonAsync<SalesInvoiceOperationStatusDto>())!; Assert.Equal(original, state.Original); Assert.Equal("Draft", state.Current!.DocumentStatus); Assert.False(state.InProgress);
        using var scope = f.Scope(); var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        Assert.Single(await db.Set<SalesInvoiceBusinessEvent>().Where(x => x.InvoiceId == command.InvoiceId).ToArrayAsync());
        Assert.Single(await db.Set<SalesInvoiceOperation>().Where(x => x.TenantId == tenant).ToArrayAsync());
    }

    [Fact]
    public async Task SalesInvoice3EHttpReportsBusyKeyWithoutWritingOrConfirmingAnInvoice()
    {
        await using var f = await Fixture.CreateAsync(); var tenant = await f.CreateTenantAsync(); var browser = f.Browser(); using var login = await browser.LoginAsync(); await browser.CsrfAsync();
        var command = new CreateSalesInvoiceRequest(Guid.NewGuid(), Guid.NewGuid(), new());
        using var scope = f.Scope(); var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        await using (var transaction = await db.Database.BeginTransactionAsync())
        {
            var resource = $"xKsef:operation:{tenant:N}:{command.OperationId:N}";
            await db.Database.ExecuteSqlInterpolatedAsync($"DECLARE @r int; EXEC @r=sys.sp_getapplock @Resource={resource},@LockMode='Exclusive',@LockOwner='Transaction',@LockTimeout=1000; IF @r<0 THROW 51090,'Test lock unavailable',1;");
            using var busy = await browser.SendAsync(HttpMethod.Post, "/api/sales-invoices", command, tenantId: tenant); Assert.Equal(HttpStatusCode.Accepted, busy.StatusCode); Assert.NotNull(busy.Headers.Location);
            var result = (await busy.Content.ReadFromJsonAsync<SalesInvoiceOperationResponseDto>())!; Assert.True(result.InProgress); Assert.Null(result.Current); Assert.Null(result.Original);
            Assert.False(await db.SalesInvoices.AnyAsync(x => x.Id == command.InvoiceId)); Assert.False(await db.Set<SalesInvoiceOperation>().AnyAsync(x => x.OperationId == command.OperationId));
            await transaction.RollbackAsync();
        }
        using var completed = await browser.SendAsync(HttpMethod.Post, "/api/sales-invoices", command, tenantId: tenant); Assert.Equal(HttpStatusCode.Created, completed.StatusCode);
    }

    [Fact]
    public async Task SalesInvoice3ECorrectedInvalidModelConflictsAndExplicitClientIdsSurviveUpdates()
    {
        await using var f = await Fixture.CreateAsync(); var tenant = await f.CreateTenantAsync(); var browser = f.Browser(); using var login = await browser.LoginAsync(); await browser.CsrfAsync();
        var line = Guid.NewGuid(); var request = new CreateSalesInvoiceRequest(Guid.NewGuid(), Guid.NewGuid(), new() { ModelVersion = 0, IssuePlace = "X", Lines = [new() { Id = line }] });
        using var invalid = await browser.SendAsync(HttpMethod.Post, "/api/sales-invoices", request, tenantId: tenant); Assert.Equal(HttpStatusCode.BadRequest, invalid.StatusCode);
        request = request with { Data = request.Data with { ModelVersion = 2 } };
        using var conflict = await browser.SendAsync(HttpMethod.Post, "/api/sales-invoices", request, tenantId: tenant); Assert.Equal(HttpStatusCode.Conflict, conflict.StatusCode);
        request = request with { OperationId = Guid.NewGuid() };
        using var create = await browser.SendAsync(HttpMethod.Post, "/api/sales-invoices", request, tenantId: tenant); Assert.Equal(HttpStatusCode.Created, create.StatusCode);
        var current = (await ReadSalesDocumentAsync(create.Content))!; Assert.Equal(line, current.Draft.Lines[0].Id);
        var added = Guid.NewGuid();
        using var update = await browser.SendAsync(HttpMethod.Put, $"/api/sales-invoices/{current.Id}", new UpdateSalesInvoiceRequest(current.Version, current.Draft with { Lines = [new() { Id = added }, current.Draft.Lines[0]] }), tenantId: tenant);
        Assert.Equal(HttpStatusCode.OK, update.StatusCode); var changed = (await ReadSalesDocumentAsync(update.Content))!; Assert.Equal(new[] { added, line }, changed.Draft.Lines.Select(x => x.Id));
        using var foreign = await browser.SendAsync(HttpMethod.Post, "/api/sales-invoices", new CreateSalesInvoiceRequest(Guid.NewGuid(), Guid.NewGuid(), new() { Lines = [new() { Id = line }] }), tenantId: tenant);
        Assert.Equal(HttpStatusCode.BadRequest, foreign.StatusCode);
    }

    [Fact]
    public async Task SalesInvoice3EHistorySnapshotsStayImmutableAndAreScopedToTheirDocument()
    {
        await using var f = await Fixture.CreateAsync(); var (tenant, browser, series) = await NumberingScenarioAsync(f);
        var invoice = await NumberingInvoiceAsync(browser, tenant, series.Id);
        using var events = await browser.SendAsync(HttpMethod.Get, $"/api/sales-invoices/{invoice.Id}/history", tenantId: tenant);
        var snapshot = (await events.Content.ReadFromJsonAsync<SalesInvoiceHistoryEntryDto[]>())!.Single(x => x.Kind == "Approved").AfterSnapshotId!.Value;
        var path = $"/api/sales-invoices/{invoice.Id}/history/snapshots/{snapshot}";
        using var before = await browser.SendAsync(HttpMethod.Get, path, tenantId: tenant); Assert.Equal(HttpStatusCode.OK, before.StatusCode); var json = await before.Content.ReadAsStringAsync();
        var original = (await before.Content.ReadFromJsonAsync<SalesInvoiceHistorySnapshotDto>())!; Assert.Equal("Approved", original.DocumentStatus); Assert.NotEmpty(original.Lines); Assert.NotEmpty(original.QualificationDecisions);
        using var revoke = await browser.SendAsync(HttpMethod.Post, $"/api/sales-invoices/{invoice.Id}/unapprove", new ApproveSalesInvoiceRequest(invoice.Version, invoice.Revision), tenantId: tenant); Assert.Equal(HttpStatusCode.OK, revoke.StatusCode);
        var draft = (await ReadSalesDocumentAsync(revoke.Content))!;
        using var update = await browser.SendAsync(HttpMethod.Put, $"/api/sales-invoices/{invoice.Id}", new UpdateSalesInvoiceRequest(draft.Version, draft.Draft with { Notes = "later" }), tenantId: tenant); Assert.Equal(HttpStatusCode.OK, update.StatusCode);
        using var after = await browser.SendAsync(HttpMethod.Get, path, tenantId: tenant); Assert.Equal(json, await after.Content.ReadAsStringAsync());
        using var comparison = await browser.SendAsync(HttpMethod.Get, $"/api/sales-invoices/{invoice.Id}/history/compare?before={snapshot}&after={snapshot}", tenantId: tenant);
        Assert.Equal(HttpStatusCode.OK, comparison.StatusCode); var delta = (await comparison.Content.ReadFromJsonAsync<SalesInvoiceSnapshotDifferenceDto>())!; Assert.Empty(delta.ChangedFields); Assert.Empty(delta.Lines);
        using var wrong = await browser.SendAsync(HttpMethod.Get, $"/api/sales-invoices/{Guid.NewGuid()}/history/snapshots/{snapshot}", tenantId: tenant); Assert.Equal(HttpStatusCode.NotFound, wrong.StatusCode);
        using var illegal = await browser.SendAsync(HttpMethod.Put, path, original, tenantId: tenant); Assert.Contains(illegal.StatusCode, new[] { HttpStatusCode.NotFound, HttpStatusCode.MethodNotAllowed });
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task SalesInvoice3ERevocationBeforeScopeRejectsAndAfterSqlWaitsForCommit(bool afterSqlWrite)
    {
        await using var f = await Fixture.CreateAsync(); var tenant = await f.CreateTenantAsync(); await MakeAdminAsync(f, tenant);
        var browser = f.Browser(); using var login = await browser.LoginAsync(); await browser.CsrfAsync(); var original = await CreateSalesAsync(browser, tenant);
        using var scope = f.Scope(); var provider = scope.ServiceProvider;
        var arrived = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously); var release = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        await using var worker = new AppDbContext(new DbContextOptionsBuilder<AppDbContext>().UseSqlServer(provider.GetRequiredService<AppDbContext>().Database.GetConnectionString()).AddInterceptors(new PermissionSaveGate(arrived, release.Task)).Options);
        var before = new ApprovalSaveGate(provider.GetRequiredService<ISalesInvoiceRepository>());
        var repository = afterSqlWrite ? new xKsef.Infrastructure.Persistence.Repositories.SalesInvoiceRepository(worker) : (ISalesInvoiceRepository)before;
        var service = afterSqlWrite ? ActivatorUtilities.CreateInstance<SalesInvoiceService>(provider, repository, C1Permissions(worker), new xKsef.Infrastructure.ReferenceData.VatSettingsService(worker, C1Permissions(worker))) : ActivatorUtilities.CreateInstance<SalesInvoiceService>(provider, repository);
        var writing = service.UpdateAsync(tenant, original.Id, f.UserId, Convert.FromBase64String(original.Version), SalesInvoiceContractMapper.ToDomain(original.Draft with { Notes = "must roll back" }));
        await (afterSqlWrite ? arrived.Task : before.Arrived.Task).WaitAsync(TimeSpan.FromSeconds(15));
        Task revocation = Task.CompletedTask;
        try
        {
            if (!afterSqlWrite) await OverrideAsync(f, tenant, TenantPermissions.SalesInvoicesEditDraft, "Deny");
            else
            {
                var entered = new TaskCompletionSource<int>(TaskCreationOptions.RunContinuationsAsynchronously);
                async Task Revoke()
                {
                    using var adminScope = f.Scope(); var admin = adminScope.ServiceProvider.GetRequiredService<AppDbContext>(); await admin.Database.OpenConnectionAsync();
                    entered.TrySetResult(((Microsoft.Data.SqlClient.SqlConnection)admin.Database.GetDbConnection()).ServerProcessId);
                    await adminScope.ServiceProvider.GetRequiredService<ITenantPermissionAdministrationService>().SetAsync(tenant, f.UserId, f.UserId, TenantPermissions.SalesInvoicesEditDraft, new("Deny", null));
                }
                revocation = Revoke(); Assert.True(await C1AuthorizationWait(worker.Database.GetConnectionString()!, await entered.Task, tenant)); Assert.False(revocation.IsCompleted);
            }
        }
        finally { release.TrySetResult(); before.Release.TrySetResult(); }
        if (afterSqlWrite) await writing; else await Assert.ThrowsAsync<TenantPermissionDeniedException>(() => writing);
        await revocation;
        using var checkScope = f.Scope(); var db = checkScope.ServiceProvider.GetRequiredService<AppDbContext>();
        var current = await db.SalesInvoices.AsNoTracking().SingleAsync(x => x.TenantId == tenant && x.Id == original.Id);
        Assert.Equal(original.Revision + (afterSqlWrite ? 1 : 0), current.Revision);
        Assert.Equal(afterSqlWrite ? "must roll back" : original.Draft.Notes, current.Notes);
        if (!afterSqlWrite) Assert.Equal(original.Version, Convert.ToBase64String(current.RowVersion));
        Assert.Single(await db.Set<SalesInvoiceBusinessEvent>().Where(x => x.InvoiceId == original.Id).ToArrayAsync());
        await Assert.ThrowsAsync<TenantPermissionDeniedException>(() => service.UpdateAsync(tenant, original.Id, f.UserId, current.RowVersion, SalesInvoiceContractMapper.ToDomain(original.Draft)));
        await OverrideAsync(f, tenant, TenantPermissions.SalesInvoicesEditDraft, "Allow");
        var retry = await service.UpdateAsync(tenant, original.Id, f.UserId, current.RowVersion, SalesInvoiceContractMapper.ToDomain(original.Draft with { Notes = "retry" }));
        Assert.Equal(current.Revision + 1, retry.Revision); Assert.Equal("retry", retry.Notes);
    }

    [Fact]
    public async Task SalesInvoice3EDelayedDraftSaveRejectsStaleVersionBeforeChangingChildrenOrHistory()
    {
        await using var f = await Fixture.CreateAsync(); var tenant = await f.CreateTenantAsync(); var browser = f.Browser(); using var login = await browser.LoginAsync(); await browser.CsrfAsync();
        var original = await CreateSalesAsync(browser, tenant, Fa3Draft());
        using var scope = f.Scope(); var provider = scope.ServiceProvider; var gate = new ApprovalSaveGate(provider.GetRequiredService<ISalesInvoiceRepository>());
        var service = ActivatorUtilities.CreateInstance<SalesInvoiceService>(provider, gate);
        var delayed = service.UpdateAsync(tenant, original.Id, f.UserId, Convert.FromBase64String(original.Version), SalesInvoiceContractMapper.ToDomain(original.Draft with { Notes = "stale", Participants = original.Draft.Participants.Reverse().ToArray() }));
        await gate.Arrived.Task.WaitAsync(TimeSpan.FromSeconds(15));
        try
        {
            using var winner = await browser.SendAsync(HttpMethod.Put, $"/api/sales-invoices/{original.Id}", new UpdateSalesInvoiceRequest(original.Version, original.Draft with { Notes = "winner", Participants = [original.Draft.Participants[0]] }), tenantId: tenant);
            Assert.Equal(HttpStatusCode.OK, winner.StatusCode);
        }
        finally { gate.Release.TrySetResult(); }
        await Assert.ThrowsAsync<SalesInvoiceConflictException>(() => delayed);
        using var read = await browser.SendAsync(HttpMethod.Get, $"/api/sales-invoices/{original.Id}", tenantId: tenant); var current = (await ReadSalesDocumentAsync(read.Content))!;
        Assert.Equal(original.Revision + 1, current.Revision); Assert.Equal("winner", current.Draft.Notes); Assert.Single(current.Draft.Participants); Assert.Equal(original.Draft.Participants[0].Id, current.Draft.Participants[0].Id);
        using var check = f.Scope(); var db = check.ServiceProvider.GetRequiredService<AppDbContext>(); Assert.Single(await db.Set<SalesInvoiceBusinessEvent>().Where(x => x.TenantId == tenant && x.InvoiceId == original.Id).ToArrayAsync());
    }

    [Fact]
    public async Task SalesInvoice3ESplitReadAllowsParallelReadersAndDelaysWriterUntilTheImageIsComplete()
    {
        await using var f = await Fixture.CreateAsync(); var tenant = await f.CreateTenantAsync(); var browser = f.Browser(); using var login = await browser.LoginAsync(); await browser.CsrfAsync(); var original = await CreateSalesAsync(browser, tenant, Fa3Draft());
        using var scope = f.Scope(); var provider = scope.ServiceProvider; var gate = new SalesInvoiceSplitReadGate();
        await using var readerDb = new AppDbContext(new DbContextOptionsBuilder<AppDbContext>().UseSqlServer(provider.GetRequiredService<AppDbContext>().Database.GetConnectionString()).AddInterceptors(gate).Options);
        var reader = ActivatorUtilities.CreateInstance<SalesInvoiceService>(provider, new xKsef.Infrastructure.Persistence.Repositories.SalesInvoiceRepository(readerDb));
        var reading = reader.GetAsync(tenant, original.Id, f.UserId); await gate.Arrived.Task.WaitAsync(TimeSpan.FromSeconds(15));
        Task<HttpResponseMessage>? writing = null; var observedWait = false;
        try
        {
            using var parallelScope = f.Scope(); var parallel = await parallelScope.ServiceProvider.GetRequiredService<ISalesInvoiceService>().GetAsync(tenant, original.Id, f.UserId).WaitAsync(TimeSpan.FromSeconds(5));
            Assert.NotNull(parallel); Assert.Equal(original.Revision, parallel.Revision);
            writing = browser.SendAsync(HttpMethod.Put, $"/api/sales-invoices/{original.Id}", new UpdateSalesInvoiceRequest(original.Version, original.Draft with { Notes = "after read", Participants = [original.Draft.Participants[0]] }), tenantId: tenant);
            observedWait = await SqlServerLockObserver.InvoiceWriterAsync(provider.GetRequiredService<AppDbContext>().Database.GetConnectionString()!, tenant, original.Id);
        }
        finally { gate.Release.TrySetResult(); await reading.WaitAsync(TimeSpan.FromSeconds(10)); if (writing is not null) await writing.WaitAsync(TimeSpan.FromSeconds(10)); }
        var image = await reading; Assert.NotNull(image); Assert.Equal(original.Revision, image.Revision); Assert.Equal(2, image.Participants.Count);
        using var saved = await writing!; Assert.True(observedWait, "The writer never reached an observed SQL applock wait."); Assert.Equal(HttpStatusCode.OK, saved.StatusCode); var changed = (await ReadSalesDocumentAsync(saved.Content))!; Assert.Equal(original.Revision + 1, changed.Revision); Assert.Single(changed.Draft.Participants);
    }

    [Fact]
    public async Task SalesInvoice3ECancelledReadWaitingForWriterLeavesNoLockOrPartialImage()
    {
        await using var f = await Fixture.CreateAsync(); var tenant = await f.CreateTenantAsync(); var browser = f.Browser(); using var login = await browser.LoginAsync(); await browser.CsrfAsync(); var original = await CreateSalesAsync(browser, tenant);
        using var scope = f.Scope(); var provider = scope.ServiceProvider; var arrived = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously); var release = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        await using var writerDb = new AppDbContext(new DbContextOptionsBuilder<AppDbContext>().UseSqlServer(provider.GetRequiredService<AppDbContext>().Database.GetConnectionString()).AddInterceptors(new PermissionSaveGate(arrived, release.Task)).Options);
        var writer = ActivatorUtilities.CreateInstance<SalesInvoiceService>(provider, new xKsef.Infrastructure.Persistence.Repositories.SalesInvoiceRepository(writerDb));
        var writing = writer.UpdateAsync(tenant, original.Id, f.UserId, Convert.FromBase64String(original.Version), SalesInvoiceContractMapper.ToDomain(original.Draft with { Notes = "committed" }));
        await arrived.Task.WaitAsync(TimeSpan.FromSeconds(15));
        try
        {
            using var readerScope = f.Scope(); using var cancelled = new CancellationTokenSource(TimeSpan.FromMilliseconds(150));
            await Assert.ThrowsAnyAsync<OperationCanceledException>(() => readerScope.ServiceProvider.GetRequiredService<ISalesInvoiceService>().GetAsync(tenant, original.Id, f.UserId, cancelled.Token));
        }
        finally { release.TrySetResult(); }
        await writing;
        using var check = await browser.SendAsync(HttpMethod.Get, $"/api/sales-invoices/{original.Id}", tenantId: tenant); Assert.Equal(HttpStatusCode.OK, check.StatusCode); Assert.Equal("committed", (await ReadSalesDocumentAsync(check.Content))!.Draft.Notes);
    }

    private sealed class SalesInvoiceSplitReadGate : Microsoft.EntityFrameworkCore.Diagnostics.DbCommandInterceptor
    {
        public TaskCompletionSource Arrived { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);
        public TaskCompletionSource Release { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);
        private int _paused;
        public override async ValueTask<Microsoft.EntityFrameworkCore.Diagnostics.InterceptionResult<System.Data.Common.DbDataReader>> ReaderExecutingAsync(System.Data.Common.DbCommand command, Microsoft.EntityFrameworkCore.Diagnostics.CommandEventData eventData, Microsoft.EntityFrameworkCore.Diagnostics.InterceptionResult<System.Data.Common.DbDataReader> result, CancellationToken cancellationToken = default)
        {
            if (command.CommandText.Contains("FROM [SalesInvoices]", StringComparison.Ordinal) && Interlocked.Exchange(ref _paused, 1) == 0)
            { Arrived.TrySetResult(); await Release.Task.WaitAsync(TimeSpan.FromSeconds(15), cancellationToken); }
            return result;
        }
    }

    private sealed class PermissionSaveGate(TaskCompletionSource arrived, Task release) : Microsoft.EntityFrameworkCore.Diagnostics.SaveChangesInterceptor
    {
        public override async ValueTask<int> SavedChangesAsync(Microsoft.EntityFrameworkCore.Diagnostics.SaveChangesCompletedEventData eventData, int result, CancellationToken cancellationToken = default)
        { arrived.TrySetResult(); await release.WaitAsync(TimeSpan.FromSeconds(15), cancellationToken); return result; }
    }
}
