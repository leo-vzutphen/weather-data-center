namespace Data.Contexts;

using Data;
using Microsoft.EntityFrameworkCore;

public class WeatherDbContext : DbContext
{
    public WeatherDbContext(DbContextOptions<WeatherDbContext> options) : base(options)
    {
    }

    public DbSet<WeatherReading> WeatherReadings => Set<WeatherReading>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<WeatherReading>(e =>
        {
            e.ToTable("weather_readings");
            e.HasKey(x => x.Id);

            e.Property(x => x.Id).HasColumnName("id");
            e.Property(x => x.ObservedAt).HasColumnName("observed_at");
            e.Property(x => x.TemperatureC).HasColumnName("temperature_c").HasColumnType("numeric(6,2)");
            e.Property(x => x.Humidity).HasColumnName("humidity");
            e.Property(x => x.WindKmh).HasColumnName("wind_kmh").HasColumnType("numeric(6,2)");
            e.Property(x => x.Source).HasColumnName("source").HasMaxLength(250);
            e.Property(x => x.Notes).HasColumnName("notes").HasMaxLength(500);
            e.Property(x => x.CreatedAt).HasColumnName("created_at");
            e.Property(x => x.UpdatedAt).HasColumnName("updated_at");

            e.HasIndex(x => x.ObservedAt).HasDatabaseName("ix_weather_readings_observed_at");
        });
    }
}
