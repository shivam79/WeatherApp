namespace WeatherApp.Api.Models;

public sealed class WeatherEntry
{
    public string Date { get; init; } = "";
    public double? MinTemperature { get; init; }
    public double? MaxTemperature { get; init; }
    public double? Precipitation { get; init; }
    public string Status { get; init; } = "Success";
    public string? ErrorMessage { get; init; }
}
