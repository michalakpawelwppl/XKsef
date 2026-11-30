using System.Text.Json;
using System.Text.RegularExpressions;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using xKsef.Application.SalesInvoices.Operations;
using xKsef.Domain.SalesInvoices;
using xKsef.Domain.SalesInvoices.Operations;
using xKsef.Infrastructure.Persistence;
using xKsef.Infrastructure.Persistence.Repositories;
using xKsef.Infrastructure.Tenants;

// Test-only second process: no runtime configuration, server override, migrations, CREATE, DROP or external services.
try
{
    if (args.Length != 1 || !Regex.IsMatch(args[0], "^xKsef_Tests_[0-9a-f]{32}$")) return 2;
    var input = JsonSerializer.Deserialize<ProbeInput>(Environment.GetEnvironmentVariable("XKSEF_TEST_REPLAY_INPUT") ?? "") ?? throw new InvalidOperationException();
    var connectionString = new SqlConnectionStringBuilder { DataSource = @"(LocalDb)\MSSQLLocalDB", InitialCatalog = args[0], IntegratedSecurity = true, TrustServerCertificate = true }.ConnectionString;
    await using var connection = new SqlConnection(connectionString); await connection.OpenAsync();
    using var verify = connection.CreateCommand(); verify.CommandText = "SELECT CASE WHEN DB_NAME()=@name AND CONVERT(int,SERVERPROPERTY('IsLocalDB'))=1 THEN 1 ELSE 0 END";
    verify.Parameters.AddWithValue("@name", args[0]); if (Convert.ToInt32(await verify.ExecuteScalarAsync()) != 1) return 2;
    await using var db = new AppDbContext(new DbContextOptionsBuilder<AppDbContext>().UseSqlServer(connectionString).Options);
    var executor = new SalesInvoiceOperationExecutor(db, new SalesInvoiceRepository(db), TimeProvider.System);
    var access = new TenantAccessService(db);
    var mode = Environment.GetEnvironmentVariable("XKSEF_TEST_PROBE_MODE");
    var result = await executor.ExecuteAsync(new(input.Tenant, input.Operation, input.Invoice, input.Actor, SalesInvoiceOperationKind.Create, null, input.Draft), async ct =>
    {
        if (!await access.HasAccessAsync(input.Actor, input.Tenant, ct)) throw new InvalidOperationException();
    }, async ct =>
    {
        if (mode is not ("uncommitted" or "committed")) throw new InvalidOperationException("Completed operation was executed again.");
        await new SalesInvoiceRepository(db).AddAsync(SalesInvoice.Create(input.Tenant, input.Draft, input.Actor, DateTimeOffset.UtcNow, new(), invoiceId: input.Invoice), ct);
        if (mode == "uncommitted") { Console.WriteLine("READY"); await Task.Delay(Timeout.Infinite, ct); }
        return new("Created");
    });
    if (mode == "committed") { Console.WriteLine("READY"); await Task.Delay(Timeout.Infinite); }
    if (!result.Replayed) return 3;
    Console.WriteLine(JsonSerializer.Serialize(new { ProcessId = Environment.ProcessId, result.Replayed, result.Original, CurrentId = result.Current?.Id })); return 0;
}
catch { Console.Error.WriteLine("Isolated replay probe failed."); return 2; }

internal sealed record ProbeInput(Guid Tenant, Guid Invoice, Guid Operation, string Actor, SalesInvoiceDraft Draft);
