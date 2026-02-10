using System.ComponentModel.DataAnnotations;

namespace Data;

public class WeatherReading
{
    public long Id { get; set; }
    
    [Required] public DateTimeOffset ObservedAt { get; set; }
    [Range(-80, 80)] public decimal TemperatureC { get; set; }
    [Range(0, 100)] public int Humidity { get; set; }
    [Range(0, 400)] public decimal? WindKmh { get; set; }
    [MaxLength(250)] public string? Source { get; set; }
    [MaxLength(500)] public string? Notes { get; set; }

    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;
}
