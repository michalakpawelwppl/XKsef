using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace xKsef.Infrastructure.Persistence;

public sealed record DatabaseMigrationCompatibility(IReadOnlyList<string> Missing, IReadOnlyList<string> Unknown)
{
    public bool Compatible => Missing.Count == 0 && Unknown.Count == 0;
    public static DatabaseMigrationCompatibility Compare(IEnumerable<string> known, IEnumerable<string> applied)
    {
        var expected = known.ToHashSet(StringComparer.Ordinal); var actual = applied.ToHashSet(StringComparer.Ordinal);
        return new(expected.Except(actual).Order(StringComparer.Ordinal).ToArray(), actual.Except(expected).Order(StringComparer.Ordinal).ToArray());
    }
}

public static class DatabaseMigrationVerification
{
    public static async Task VerifyDatabaseMigrationsAsync(this IServiceProvider services, CancellationToken cancellationToken = default)
    {
        await using var scope = services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<AppDbContext>>();
        DatabaseMigrationCompatibility result;
        try { result = DatabaseMigrationCompatibility.Compare(db.Database.GetMigrations(), await db.Database.GetAppliedMigrationsAsync(cancellationToken)); }
        catch (OperationCanceledException) { throw; }
        catch (Exception)
        {
            // Do not log connection details, credentials, or raw provider exception text.
            logger.LogError("Database migration history could not be read; API startup aborted.");
            throw new InvalidOperationException("Nie można odczytać historii migracji; uruchomienie API przerwane.");
        }
        if (!result.Compatible)
        {
            var message = $"Niezgodna historia migracji. Brakujące: {string.Join(", ", result.Missing)}; nieznane: {string.Join(", ", result.Unknown)}. API nie wykonuje migracji ani rollbacku.";
            logger.LogError("{MigrationDiagnostic}", message);
            throw new InvalidOperationException(message);
        }
    }
}
