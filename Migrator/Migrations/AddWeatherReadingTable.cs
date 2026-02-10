using Npgsql;

namespace Migrator.Migrations;

public sealed class AddWeatherReadingsTable: MigrationBase
{
    public override string Version => "20260204";
    public override string Name => "Create weather readings table";


    public override async Task ExecuteAsync(
        NpgsqlConnection connection,
        NpgsqlTransaction transaction,
        CancellationToken ct = default
    ) {
        var sql = """
                CREATE TABLE IF NOT EXISTS "weather_readings" (
                    "id" BIGSERIAL PRIMARY KEY,
                    "observed_at" TIMESTAMPTZ NOT NULL,
                    "temperature_c" NUMERIC(6,2) NOT NULL,
                    "humidity" INT NOT NULL,
                    "wind_kmh" NUMERIC(6,2) NULL,
                    "source" VARCHAR(250) NULL,
                    "notes" VARCHAR(500) NULL,
                    "created_at" TIMESTAMPTZ NOT NULL DEFAULT NOW(),
                    "updated_at" TIMESTAMPTZ NOT NULL DEFAULT NOW()
                );

                CREATE INDEX IF NOT EXISTS "ix_weather_readings_observed_at"
                    ON "weather_readings" ("observed_at");
            """;


        await using var command = new NpgsqlCommand(sql, connection, transaction);
        await command.ExecuteNonQueryAsync(ct);
    }

    public override async Task RevertAsync(
        NpgsqlConnection connection,
        NpgsqlTransaction transaction,
        CancellationToken ct = default
    ) {
        const string sql = """ DROP TABLE IF EXISTS weather_readings; """;

        await using var command = new NpgsqlCommand(sql, connection, transaction);
        await command.ExecuteNonQueryAsync(ct);
    }
}
