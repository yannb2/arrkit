using Arrkit.Data;
using Dapper;

namespace Arrkit.Tests;

[TestClass]
public sealed class DataTests
{
    private string _folder = "";

    [TestInitialize]
    public void Init() => _folder = Directory.CreateTempSubdirectory("arrkit-data-").FullName;

    [TestCleanup]
    public void Cleanup()
    {
        Microsoft.Data.Sqlite.SqliteConnection.ClearAllPools();
        Directory.Delete(_folder, true);
    }

    private SqliteDb NewDb() => new(Path.Combine(_folder, "sub", "test.db"));

    private static readonly Migration[] Scripts =
    [
        new(1, "create_jobs", "CREATE TABLE jobs (id INTEGER PRIMARY KEY, name TEXT NOT NULL, options TEXT)"),
        new(2, "add_state", "ALTER TABLE jobs ADD COLUMN state TEXT NOT NULL DEFAULT 'queued'"),
    ];

    [TestMethod]
    public void Migrations_run_once_in_order()
    {
        var db = NewDb();
        Assert.AreEqual(0, Migrations.Version(db));
        Assert.AreEqual(2, Migrations.Apply(db, Scripts.Reverse()));
        Assert.AreEqual(2, Migrations.Version(db));
        Assert.AreEqual(0, Migrations.Apply(db, Scripts));

        using var connection = db.Open();
        connection.Execute("INSERT INTO jobs (name) VALUES (@name)", new { name = "Rip disc" });
        Assert.AreEqual("queued", connection.ExecuteScalar<string>("SELECT state FROM jobs"));
        Assert.AreEqual("wal", connection.ExecuteScalar<string>("PRAGMA journal_mode"));
    }

    [TestMethod]
    public void A_failed_script_leaves_the_previous_version()
    {
        var db = NewDb();
        Migrations.Apply(db, Scripts[..1]);
        Assert.ThrowsExactly<Microsoft.Data.Sqlite.SqliteException>(() =>
            Migrations.Apply(db, [.. Scripts, new Migration(3, "broken", "ALTER TABLE nope ADD COLUMN x TEXT")]));
        Assert.AreEqual(2, Migrations.Version(db));
    }

    [TestMethod]
    public void Duplicate_versions_are_refused()
    {
        Assert.ThrowsExactly<InvalidOperationException>(() =>
            Migrations.Apply(NewDb(), [.. Scripts, new Migration(2, "again", "SELECT 1")]));
    }

    public sealed record JobOptions(string Profile, List<string> Languages);

    public sealed class Job
    {
        public long Id { get; init; }
        public string Name { get; init; } = "";
        public JobOptions? Options { get; init; }
    }

    [TestMethod]
    public void Json_columns_round_trip()
    {
        JsonColumn.Register<JobOptions>();
        var db = NewDb();
        Migrations.Apply(db, Scripts);
        using var connection = db.Open();
        connection.Execute("INSERT INTO jobs (name, options) VALUES (@Name, @Options)",
            new Job { Name = "Remux", Options = new JobOptions("Movies 4K", ["fre", "eng"]) });
        connection.Execute("INSERT INTO jobs (name) VALUES ('No options')");

        var jobs = connection.Query<Job>("SELECT id, name, options FROM jobs ORDER BY id").ToList();
        Assert.AreEqual("Movies 4K", jobs[0].Options!.Profile);
        CollectionAssert.AreEqual(new[] { "fre", "eng" }, jobs[0].Options!.Languages);
        Assert.IsNull(jobs[1].Options);
        StringAssert.Contains(connection.ExecuteScalar<string>("SELECT options FROM jobs WHERE id = 1"), "\"profile\":\"Movies 4K\"");
    }
}
