using Npgsql;
using NpgsqlTypes;
using Common;

namespace Migrator;

public sealed class MigrationRunner
{
    private readonly NpgsqlConnection _connection;
    private readonly List<MigrationBase> _migrations = [];


    public MigrationRunner(NpgsqlConnection connection)
    {
        if (connection is null) throw new ArgumentNullException(nameof(connection));

        _connection = connection;
    }

    public MigrationRunner Add(MigrationBase migration)
    {
        if (migration is null) throw new ArgumentNullException(nameof(migration));

        _migrations.Add(migration);
        return this;
    }

    public async Task ApplyMigrationsAsync(CancellationToken ct = default)
    {
        await EnsureOpenAsync(ct);
        await EnsureHistoryTableAsync(ct);

        await AcquireAdvisoryLockAsync(DbLocks.Migrations, ct);
        try
        {
            EnsureNoDuplicateVersions();

            var applied = await GetAppliedVersionsAsync(ct);

            foreach (var migration in _migrations.OrderBy(m => m.Version))
            {
                if (applied.Contains(migration.Version))
                {
                    continue;
                }

                await using var tx = await _connection.BeginTransactionAsync(ct);
                try
                {
                    await migration.ExecuteAsync(_connection, tx, ct);

                    const string insertSql = """
                            INSERT INTO "migration_history" ("version", "name")
                            VALUES (@v, @n);
                        """;

                    await using var cmd = new NpgsqlCommand(insertSql, _connection, tx);
                    cmd.Parameters.Add("v", NpgsqlDbType.Varchar).Value = migration.Version;
                    cmd.Parameters.Add("n", NpgsqlDbType.Varchar).Value = migration.Name;

                    await cmd.ExecuteNonQueryAsync(ct);
                    await tx.CommitAsync(ct);

                    applied.Add(migration.Version);
                }
                catch
                {
                    await tx.RollbackAsync(ct);
                    throw;
                }
            }
        }
        finally
        {
            await ReleaseAdvisoryLockAsync(DbLocks.Migrations, ct);
        }
    }

    public async Task RollbackLastAsync(CancellationToken ct = default)
    {
        await EnsureOpenAsync(ct);
        await EnsureHistoryTableAsync(ct);

        await AcquireAdvisoryLockAsync(DbLocks.Migrations, ct);
        try
        {
            var last = await GetLastAppliedAsync(ct);
            if (last is null)
                return;

            var migration = _migrations.FirstOrDefault(m => m.Version == last.Value.Version)
                            ?? throw new InvalidOperationException(
                                $"Migration '{last.Value.Version}' exists in DB history but not found in code.");

            await using var tx = await _connection.BeginTransactionAsync(ct);
            try
            {
                await migration.RevertAsync(_connection, tx, ct);

                const string deleteSql = """
                        DELETE FROM "migration_history"
                        WHERE "version" = @v;
                    """;

                await using var cmd = new NpgsqlCommand(deleteSql, _connection, tx);
                cmd.Parameters.Add("v", NpgsqlDbType.Varchar).Value = migration.Version;

                await cmd.ExecuteNonQueryAsync(ct);
                await tx.CommitAsync(ct);
            }
            catch
            {
                await tx.RollbackAsync(ct);
                throw;
            }
        }
        finally
        {
            await ReleaseAdvisoryLockAsync(DbLocks.Migrations, ct);
        }
    }



    private async Task EnsureOpenAsync(CancellationToken ct)
    {
        if (_connection.State != System.Data.ConnectionState.Open)
            await _connection.OpenAsync(ct);
    }

    private void EnsureNoDuplicateVersions()
    {
        var dup = _migrations
            .GroupBy(migration => migration.Version)
            .Where(group => group.Count() > 1)
            .Select(group => group.Key)
            .ToArray();

        if (dup.Length > 0)
        {
            throw new Exception("Duplicate migration version found: " + string.Join(",", dup));
        }
    }

    private async Task EnsureHistoryTableAsync(CancellationToken ct)
    {
        const string sql = """
            CREATE TABLE IF NOT EXISTS "migration_history" (
                "version" VARCHAR(32) PRIMARY KEY,
                "name" VARCHAR(128) NOT NULL,
                "applied_at" TIMESTAMPTZ NOT NULL DEFAULT NOW()
            )
        """;

        await using var cmd = new NpgsqlCommand(sql, _connection);
        await cmd.ExecuteNonQueryAsync(ct);
    }

    private async Task<HashSet<string>> GetAppliedVersionsAsync(CancellationToken ct)
    {
        var applied = new HashSet<string>();

        const string sql = """ SELECT "version" FROM "migration_history"; """;

        await using var cmd = new NpgsqlCommand(sql, _connection);
        await using var reader = await cmd.ExecuteReaderAsync(ct);

        while (await reader.ReadAsync(ct))
        {
            applied.Add(reader.GetString(0));
        }

        return applied;
    }

    private async Task<(string Version, string Name, DateTimeOffset AppliedAt)?> GetLastAppliedAsync(CancellationToken ct)
    {
        const string sql = """
                SELECT "version", "name", "applied_at"
                FROM "migration_history"
                ORDER BY "applied_at" DESC
                LIMIT 1;
            """;

        await using var cmd = new NpgsqlCommand(sql, _connection);
        await using var reader = await cmd.ExecuteReaderAsync(ct);

        if (!await reader.ReadAsync(ct))
        {
            return null;
        }


        return (
            reader.GetString(0),
            reader.GetString(1),
            reader.GetFieldValue<DateTimeOffset>(2)
        );
    }

    private async Task AcquireAdvisoryLockAsync(long key, CancellationToken ct)
    {
        const string sql = """ SELECT pg_advisory_lock(@k); """;

        await using var cmd = new NpgsqlCommand(sql, _connection);
        cmd.Parameters.Add("k", NpgsqlDbType.Bigint).Value = key;

        await cmd.ExecuteNonQueryAsync(ct);
    }

    private async Task ReleaseAdvisoryLockAsync(long key, CancellationToken ct)
    {
        const string sql = """ SELECT pg_advisory_unlock(@k); """;

        await using var cmd = new NpgsqlCommand(sql, _connection);
        cmd.Parameters.Add("k", NpgsqlDbType.Bigint).Value = key;

        await cmd.ExecuteNonQueryAsync(ct);
    }
}
