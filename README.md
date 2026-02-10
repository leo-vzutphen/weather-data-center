# Weather Data Center

Weather Data Center is a .NET 8 Blazor Server app for storing and managing weather readings in PostgreSQL.
It uses MudBlazor for UI, a custom SQL migration runner, and `user-secrets` for local connection settings.

## Features

- Add weather readings (`/weather/add`)
- List and delete readings (`/weather`)
- Edit readings (`/weather/edit/{id}`)
- Overview dashboard with chart and radar image (`/`, `/weather/overview`)
- Automatic database migrations on app startup
- Seed data migration for local demo data

## Tech Stack

- ASP.NET Core / Blazor Server (`net8.0`)
- MudBlazor
- PostgreSQL + Npgsql
- Custom migration runner (`Migrator` project)

## Project Structure

- `Web` - UI and app startup
- `Application` - service layer (`WeatherService`)
- `Data` - entity and EF Core context
- `Migrator` - custom migration system
- `Common` - shared response/error primitives

## Prerequisites

- .NET SDK 8+
- Docker (optional, for local PostgreSQL)
- PostgreSQL running locally or remotely

## Run Locally

1. Start PostgreSQL (Docker option):
```bash
docker compose up -d
```

2. Configure connection string for the `Web` project:
```bash
dotnet user-secrets init --project Web
dotnet user-secrets set "ConnectionStrings:AppDb" "Host=localhost;Port=5432;Username=app_weather_user;Password=app_weather_password;Database=app_weather" --project Web
```

3. Run the web app:
```bash
dotnet run --project Web
```

4. Open:
- `http://localhost:5214/` - Overview
- `http://localhost:5214/weather` - Readings list
- `http://localhost:5214/weather/add` - Add form

## Notes

- Migrations are applied on startup in `Web/Program.cs`.
- Seed migration inserts demo rows only when `weather_readings` is empty.
