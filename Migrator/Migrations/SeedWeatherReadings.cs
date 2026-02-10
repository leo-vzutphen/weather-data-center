using Npgsql;

namespace Migrator.Migrations;

public sealed class SeedWeatherReadings: MigrationBase
{
    public override string Version => "20260210";
    public override string Name => "Seed weather readings";

    public override async Task ExecuteAsync(
        NpgsqlConnection connection,
        NpgsqlTransaction transaction,
        CancellationToken ct = default
    ) {
        const string sql = """
            INSERT INTO "weather_readings"
                ("observed_at", "temperature_c", "humidity", "wind_kmh", "source")
            SELECT NOW() - (i || ' hours')::interval,
                (-2 + i % 10),
                50 + (i % 30),
                10 + (i % 15),
                'Seed'
            FROM generate_series(1, 10) i
            WHERE NOT EXISTS (SELECT 1 FROM "weather_readings");
        """;

        await using var command = new NpgsqlCommand(sql, connection, transaction);
        await command.ExecuteNonQueryAsync(ct);
    }

    public override async Task RevertAsync(
        NpgsqlConnection connection,
        NpgsqlTransaction transaction,
        CancellationToken ct = default
    ) {
        const string sql = """ DELETE FROM "weather_readings" WHERE "source" = 'Seed'; """;

        await using var command = new NpgsqlCommand(sql, connection, transaction);
        await command.ExecuteNonQueryAsync(ct);
    }
}