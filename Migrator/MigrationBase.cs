using Npgsql;

namespace Migrator;

public abstract class MigrationBase
{
    public abstract string Version { get; }

    public abstract string Name { get; }


    public abstract Task ExecuteAsync(NpgsqlConnection connectoion, NpgsqlTransaction transaction, CancellationToken ct = default);
    public abstract Task RevertAsync(NpgsqlConnection connectoion, NpgsqlTransaction transaction, CancellationToken ct = default);
}
