using Application.Extensions;
using Data.Contexts;
using Microsoft.EntityFrameworkCore;
using Migrator;
using Migrator.Migrations;
using MudBlazor.Services;
using Npgsql;
using Web.Components;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents()
    .AddCircuitOptions(o => o.DetailedErrors = true);

var cs = builder.Configuration.GetConnectionString("AppDb")
             ?? throw new InvalidOperationException("Missing ConnectionStrings:AppDb");

await using var connection = new NpgsqlConnection(cs);
await new MigrationRunner(connection)
    .Add(new AddWeatherReadingsTable())
    .Add(new SeedWeatherReadings())
    .ApplyMigrationsAsync();

builder.Services.AddDbContextFactory<WeatherDbContext>(opt =>
    opt.UseNpgsql(cs));

builder.Services.AddMudServices();
builder.Services.AddWeatherDataServices(builder.Configuration);

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
}

app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();



app.Run();