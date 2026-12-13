using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using xKsef.Infrastructure.Persistence;
using xKsef.Infrastructure.ReferenceData;

namespace xKsef.DevelopmentTools;

internal static class ReferenceCatalogCommand
{
    internal static async Task<int> RunAsync(string[] args)
    {
        try
        {
            var package = BundledReferenceCatalog.Read();
            if (args is ["--verify-reference-data"])
            {
                Console.WriteLine($"{package.Version}: VAT={package.VatRates.Count}, exemptions={package.Exemptions.Count}, currencies={package.Currencies.Count}, SHA256={package.ContentHash()}");
                package.Validate(); return 0;
            }
            if (args is not ["--publish-reference-data", "--connection-file", var file, "--expected-database", var expected] || string.IsNullOrWhiteSpace(expected))
                throw new InvalidOperationException("Invalid reference data command arguments.");
            var connection = new SqlConnectionStringBuilder((await File.ReadAllTextAsync(file)).Trim());
            if (!string.Equals(connection.InitialCatalog, expected, StringComparison.Ordinal) || expected.Equals("master", StringComparison.OrdinalIgnoreCase)) throw new InvalidOperationException("Unexpected target database.");
            await using var db = new AppDbContext(new DbContextOptionsBuilder<AppDbContext>().UseSqlServer(connection.ConnectionString).Options);
            // Deliberately no Migrate(), API startup, hosted services or tenant data access.
            var published = await new ReferenceCatalogPublisher(db).PublishAsync(package);
            Console.WriteLine(published ? "Reference data published." : "Identical publication already exists."); return 0;
        }
        catch (Exception ex)
        {
            // Never echo SQL exceptions or connection strings from operator files.
            Console.Error.WriteLine(ex is xKsef.Domain.ReferenceData.ReferenceCatalogException e ? e.Code : "Reference data command failed; verify arguments, schema and target. No credentials are logged."); return 1;
        }
    }
}
