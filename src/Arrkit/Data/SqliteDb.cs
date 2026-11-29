using Microsoft.Data.Sqlite;

namespace Arrkit.Data;

/// <summary>
/// One SQLite database file: the app's own database or the shared store (<c>/shared/shared.db</c>).
/// Every connection runs in WAL mode with foreign keys on and waits up to 5 seconds when another
/// app or thread holds the write lock, so several apps can share one file safely.
/// Use it with Dapper: <c>using var db = store.Open(); db.Query&lt;Job&gt;("SELECT ...", new { ... });</c>
/// </summary>
public sealed class SqliteDb
{
    public SqliteDb(string path)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        Path = path;
        var folder = System.IO.Path.GetDirectoryName(System.IO.Path.GetFullPath(path));
        if (!string.IsNullOrEmpty(folder))
        {
            Directory.CreateDirectory(folder);
        }

        ConnectionString = new SqliteConnectionStringBuilder
        {
            DataSource = path,
            ForeignKeys = true,
            Pooling = true,
            DefaultTimeout = 5,
        }.ToString();
    }

    /// <summary>Full path of the database file.</summary>
    public string Path { get; }

    public string ConnectionString { get; }

    /// <summary>Opens a connection; dispose it when done (pooling keeps it cheap).</summary>
    public SqliteConnection Open()
    {
        var connection = new SqliteConnection(ConnectionString);
        connection.Open();
        using var pragma = connection.CreateCommand();
        pragma.CommandText = "PRAGMA journal_mode = WAL; PRAGMA busy_timeout = 5000; PRAGMA synchronous = NORMAL;";
        pragma.ExecuteNonQuery();
        return connection;
    }
}
