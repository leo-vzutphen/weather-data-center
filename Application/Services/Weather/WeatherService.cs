﻿namespace Application.Services.Weather;

using Common;
using Data;
using Data.Contexts;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

public class WeatherService
{
    private readonly IDbContextFactory<WeatherDbContext> _dbFactory;
    private readonly ILogger<WeatherService> _logger;

    public WeatherService(IDbContextFactory<WeatherDbContext> dbFactory, ILogger<WeatherService> logger)
    {
        _dbFactory = dbFactory;
        _logger = logger;
    }

    public async Task<Response<WeatherReading>> CreateAsync(WeatherReading input, CancellationToken ct = default)
    {
        try
        {
            await using var db = await _dbFactory.CreateDbContextAsync(ct);

            if (input.ObservedAt == default)
                return Response<WeatherReading>.Failure(new Error("ObservedAtRequired", "ObservedAt is required."));

            // Npgsql requires UTC for timestamptz
            input.ObservedAt = input.ObservedAt.ToUniversalTime();
            input.CreatedAt = DateTimeOffset.UtcNow;
            input.UpdatedAt = DateTimeOffset.UtcNow;

            db.WeatherReadings.Add(input);
            await db.SaveChangesAsync(ct);

            return Response<WeatherReading>.Success(input);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to create WeatherReading");
            return Response<WeatherReading>.Failure(new Error("CreateFailed", "Could not save the weather reading."));
        }
    }

    public async Task<Response<WeatherReading>> GetAsync(long id, CancellationToken ct = default)
    {
        try
        {
            await using var db = await _dbFactory.CreateDbContextAsync(ct);

            var existing = await db.WeatherReadings.FindAsync(new object[] { id }, ct);
            if (existing is null)
                return Response<WeatherReading>.Failure(new Error("NotFound", "Weather reading not found."));

            return Response<WeatherReading>.Success(existing);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to get WeatherReading");
            return Response<WeatherReading>.Failure(new Error("GetFailed", "Could not load the weather reading."));
        }
    }

    public async Task<Response<WeatherReading>> EditAsync(WeatherReading input, CancellationToken ct = default)
    {
        try
        {
            await using var db = await _dbFactory.CreateDbContextAsync(ct);

            var existing = await db.WeatherReadings.FindAsync(new object[] { input.Id }, ct);
            if (existing is null)
                return Response<WeatherReading>.Failure(new Error("NotFound", "Weather reading not found."));

            existing.ObservedAt = input.ObservedAt;
            existing.TemperatureC = input.TemperatureC;
            existing.Humidity = input.Humidity;
            existing.WindKmh = input.WindKmh;
            existing.Source = input.Source;
            existing.Notes = input.Notes;
            existing.ObservedAt = existing.ObservedAt.ToUniversalTime();
            existing.UpdatedAt = DateTimeOffset.UtcNow;

            await db.SaveChangesAsync(ct);
            return Response<WeatherReading>.Success(existing);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to edit WeatherReading");
            return Response<WeatherReading>.Failure(new Error("EditFailed", "Could not update the weather reading."));
        }
    }

    public async Task<Response<bool>> DeleteAsync(long id, CancellationToken ct = default)
    {
        try
        {
            await using var db = await _dbFactory.CreateDbContextAsync(ct);

            var entity = await db.WeatherReadings.FindAsync(new object[] { id }, ct);
            if (entity is null)
                return Response<bool>.Failure(new Error("NotFound", "Weather reading not found."));

            db.WeatherReadings.Remove(entity);
            await db.SaveChangesAsync(ct);

            return Response<bool>.Success(true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to delete WeatherReading");
            return Response<bool>.Failure(new Error("DeleteFailed", "Could not delete the weather reading."));
        }
    }

    public async Task<Response<List<WeatherReading>>> ListAsync(
        DateTimeOffset? from = null,
        DateTimeOffset? to = null,
        CancellationToken ct = default
    ) {
        try
        {
            await using var db = await _dbFactory.CreateDbContextAsync(ct);

            var query = db.WeatherReadings.AsQueryable();
            if (from.HasValue)
                query = query.Where(x => x.ObservedAt >= from.Value);
            if (to.HasValue)
                query = query.Where(x => x.ObservedAt <= to.Value);

            var list = await query
                .OrderByDescending(x => x.ObservedAt)
                .Take(500)
                .ToListAsync(ct);

            return Response<List<WeatherReading>>.Success(list);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to list WeatherReadings");
            return Response<List<WeatherReading>>.Failure(new Error("ListFailed", "Could not retrieve weather readings."));
        }
    }
}
