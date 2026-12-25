using System.Text.Json;
using WeatherApp.Api.Models;

namespace WeatherApp.Api.Services;

public sealed class WeatherStorage
{
    private readonly string _directory;
    private readonly JsonSerializerOptions _jsonOptions = new()
    {
        WriteIndented = true
    };

    public WeatherStorage(IWebHostEnvironment environment)
    {
        _directory = Path.Combine(environment.ContentRootPath, "weather-data");
        Directory.CreateDirectory(_directory);
    }

    public async Task<WeatherEntry?> ReadAsync(string date, CancellationToken cancellationToken)
    {
        var path = GetPath(date);
        if (!File.Exists(path))
        {
            return null;
        }

        await using var stream = File.OpenRead(path);
        return await JsonSerializer.DeserializeAsync<WeatherEntry>(stream, cancellationToken: cancellationToken);
    }

    public async Task WriteAsync(WeatherEntry entry, CancellationToken cancellationToken)
    {
        var path = GetPath(entry.Date);
        await using var stream = File.Create(path);
        await JsonSerializer.SerializeAsync(stream, entry, _jsonOptions, cancellationToken);
    }

    private string GetPath(string date) => Path.Combine(_directory, $"{date}.json");
}
