using Npgsql;
using Migrator;
using Migrator.Migrations;



var connectionString = Environment.GetEnvironmentVariable("ConnectionStrings__AppDb") ?? throw new Exception("Missing ConnectionSetings__AppDb");


await using var connection = new NpgsqlConnection(connectionString);
await connection.OpenAsync();

await new MigrationRunner(connection)
    .Add(new AddWeatherReadingsTable())
    .ApplyMigrationsAsync();

Console.WriteLine("Migrations applied.");
