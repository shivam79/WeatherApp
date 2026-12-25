using System.Globalization;
using System.Text.Json;
using WeatherApp.Api.Models;

namespace WeatherApp.Api.Services;

public sealed class WeatherService
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly DateParser _dateParser;
    private readonly WeatherStorage _storage;
    private readonly IWebHostEnvironment _environment;

    public WeatherService(
        IHttpClientFactory httpClientFactory,
        DateParser dateParser,
        WeatherStorage storage,
        IWebHostEnvironment environment)
    {
        _httpClientFactory = httpClientFactory;
        _dateParser = dateParser;
        _storage = storage;
        _environment = environment;
    }

    public async Task<IReadOnlyList<WeatherEntry>> GetWeatherAsync(CancellationToken cancellationToken)
    {
        var datesPath = Path.Combine(_environment.ContentRootPath, "dates.txt");
        var lines = File.Exists(datesPath)
            ? await File.ReadAllLinesAsync(datesPath, cancellationToken)
            : [];

        var entries = new List<WeatherEntry>();

        foreach (var parsed in _dateParser.ParseLines(lines))
        {
            if (parsed.Error is not null)
            {
                entries.Add(new WeatherEntry
                {
                    Date = parsed.Original,
                    Status = "Error",
                    ErrorMessage = parsed.Error
                });
                continue;
            }

            var date = parsed.NormalizedDate!;
            var cached = await _storage.ReadAsync(date, cancellationToken);
            if (cached is not null)
            {
                entries.Add(cached);
                continue;
            }

            entries.Add(await FetchAsync(date, cancellationToken));
        }

        return entries;
    }

    private async Task<WeatherEntry> FetchAsync(string date, CancellationToken cancellationToken)
    {
        try
        {
            var url = $"https://archive-api.open-meteo.com/v1/archive" +
                      $"?latitude=32.78&longitude=-96.8&start_date={date}&end_date={date}" +
                      "&daily=temperature_2m_max,temperature_2m_min,precipitation_sum&timezone=auto";

            using var client = _httpClientFactory.CreateClient();
            client.Timeout = TimeSpan.FromSeconds(20);

            using var response = await client.GetAsync(url, cancellationToken);
            if (!response.IsSuccessStatusCode)
            {
                return await StoreErrorAsync(date,
                    $"Open-Meteo returned HTTP {(int)response.StatusCode} ({response.ReasonPhrase}).",
                    cancellationToken);
            }

            await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
            using var document = await JsonDocument.ParseAsync(stream, cancellationToken: cancellationToken);
            var root = document.RootElement;

            if (root.TryGetProperty("error", out var apiError) &&
                apiError.GetBoolean())
            {
                var message = root.TryGetProperty("reason", out var reason)
                    ? reason.GetString()
                    : "The weather API returned an error.";
                return await StoreErrorAsync(date, message ?? "The weather API returned an error.", cancellationToken);
            }

            if (!root.TryGetProperty("daily", out var daily))
            {
                return await StoreErrorAsync(date, "The API response did not contain daily weather data.", cancellationToken);
            }

            var min = ReadFirstNumber(daily, "temperature_2m_min");
            var max = ReadFirstNumber(daily, "temperature_2m_max");
            var precipitation = ReadFirstNumber(daily, "precipitation_sum");

            if (min is null && max is null && precipitation is null)
            {
                return await StoreErrorAsync(date, "No weather data was returned for this date.", cancellationToken);
            }

            var entry = new WeatherEntry
            {
                Date = date,
                MinTemperature = min,
                MaxTemperature = max,
                Precipitation = precipitation,
                Status = "Success"
            };

            await _storage.WriteAsync(entry, cancellationToken);
            return entry;
        }
        catch (TaskCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            return await StoreErrorAsync(date, "The weather API request timed out.", cancellationToken);
        }
        catch (HttpRequestException ex)
        {
            return await StoreErrorAsync(date, $"Network error: {ex.Message}", cancellationToken);
        }
        catch (JsonException ex)
        {
            return await StoreErrorAsync(date, $"Invalid JSON response: {ex.Message}", cancellationToken);
        }
        catch (IOException ex)
        {
            return await StoreErrorAsync(date, $"Could not store weather data: {ex.Message}", cancellationToken);
        }
    }

    private async Task<WeatherEntry> StoreErrorAsync(string date, string message, CancellationToken cancellationToken)
    {
        var entry = new WeatherEntry
        {
            Date = date,
            Status = "Error",
            ErrorMessage = message
        };

        try
        {
            await _storage.WriteAsync(entry, cancellationToken);
        }
        catch
        {
            // The API can still return an actionable error even if local persistence fails.
        }

        return entry;
    }

    private static double? ReadFirstNumber(JsonElement daily, string propertyName)
    {
        if (!daily.TryGetProperty(propertyName, out var values) || values.ValueKind != JsonValueKind.Array)
        {
            return null;
        }

        foreach (var value in values.EnumerateArray())
        {
            if (value.ValueKind == JsonValueKind.Number &&
                value.TryGetDouble(out var number))
            {
                return number;
            }
        }

        return null;
    }
}
