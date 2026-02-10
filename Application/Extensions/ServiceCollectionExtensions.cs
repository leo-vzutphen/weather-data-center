namespace Application.Extensions;

using Services.Weather;
using Data.Contexts;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddWeatherDataServices(
        this IServiceCollection services,
        IConfiguration configuration
    ) {
        var connectionString = configuration.GetConnectionString("AppDb")
                               ?? throw new InvalidOperationException("Missing ConnectionStrings:AppDb");

        services.AddDbContextFactory<WeatherDbContext>(options =>
            options.UseNpgsql(connectionString));

        services.AddScoped<WeatherService>();

        return services;
    }
}
