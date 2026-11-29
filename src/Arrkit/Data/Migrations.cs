using System.Reflection;
using System.Text.RegularExpressions;
using Dapper;

namespace Arrkit.Data;

/// <summary>One numbered SQL script, run once and in order.</summary>
public sealed record Migration(int Version, string Name, string Sql);

/// <summary>
/// Numbered SQL migrations, the v2 replacement for EF Core migrations. Each app keeps its scripts
/// as embedded resources named <c>0001_create_jobs.sql</c>, <c>0002_add_column.sql</c>... and calls
/// <see cref="Apply(SqliteDb, Assembly, string)"/> at start-up. The applied versions are kept in a
/// <c>schema_version</c> table; each script runs in its own transaction, so a failed script leaves the
/// database at the previous version.
/// </summary>
public static partial class Migrations
{
    [GeneratedRegex(@"(?:^|[./\\])(\d{4})_([\w-]+)\.sql$", RegexOptions.IgnoreCase)]
    private static partial Regex ScriptName();

    /// <summary>Reads the embedded <c>NNNN_name.sql</c> scripts whose resource name starts with <paramref name="prefix"/>.</summary>
    public static IReadOnlyList<Migration> FromResources(Assembly assembly, string prefix)
    {
        List<Migration> found = [];
        foreach (var resource in assembly.GetManifestResourceNames())
        {
            if (!resource.StartsWith(prefix, StringComparison.Ordinal) || ScriptName().Match(resource) is not { Success: true } match)
            {
                continue;
            }

            using var stream = assembly.GetManifestResourceStream(resource)!;
            using var reader = new StreamReader(stream);
            found.Add(new Migration(int.Parse(match.Groups[1].Value), match.Groups[2].Value, reader.ReadToEnd()));
        }

        return found;
    }

    public static int Apply(SqliteDb db, Assembly assembly, string prefix) => Apply(db, FromResources(assembly, prefix));

    /// <summary>Runs the scripts newer than the database's version, lowest first. Returns how many ran.</summary>
    public static int Apply(SqliteDb db, IEnumerable<Migration> migrations)
    {
        var ordered = migrations.OrderBy(m => m.Version).ToList();
        var duplicate = ordered.GroupBy(m => m.Version).FirstOrDefault(g => g.Count() > 1);
        if (duplicate is not null)
        {
            throw new InvalidOperationException($"Two migrations share version {duplicate.Key}: {string.Join(", ", duplicate.Select(m => m.Name))}");
        }

        using var connection = db.Open();
        connection.Execute("""
            CREATE TABLE IF NOT EXISTS schema_version (
                version    INTEGER PRIMARY KEY,
                name       TEXT NOT NULL,
                applied_at TEXT NOT NULL
            )
            """);
        var current = connection.ExecuteScalar<int?>("SELECT MAX(version) FROM schema_version") ?? 0;

        var applied = 0;
        foreach (var migration in ordered.Where(m => m.Version > current))
        {
            using var transaction = connection.BeginTransaction();
            connection.Execute(migration.Sql, transaction: transaction);
            connection.Execute(
                "INSERT INTO schema_version (version, name, applied_at) VALUES (@Version, @Name, @At)",
                new { migration.Version, migration.Name, At = DateTimeOffset.UtcNow.ToString("O") },
                transaction);
            transaction.Commit();
            applied++;
        }

        return applied;
    }

    /// <summary>The database's schema version (0 when no migration ran yet).</summary>
    public static int Version(SqliteDb db)
    {
        using var connection = db.Open();
        var exists = connection.ExecuteScalar<long>("SELECT COUNT(*) FROM sqlite_master WHERE type = 'table' AND name = 'schema_version'");
        return exists == 0 ? 0 : connection.ExecuteScalar<int?>("SELECT MAX(version) FROM schema_version") ?? 0;
    }
}
