using Microsoft.AspNetCore.Mvc;
using WeatherApp.Api.Models;
using WeatherApp.Api.Services;

namespace WeatherApp.Api.Controllers;

[ApiController]
[Route("api/weather")]
public sealed class WeatherController : ControllerBase
{
    private readonly WeatherService _weatherService;

    public WeatherController(WeatherService weatherService)
    {
        _weatherService = weatherService;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<WeatherEntry>>> Get(CancellationToken cancellationToken)
    {
        var entries = await _weatherService.GetWeatherAsync(cancellationToken);
        return Ok(entries);
    }
}
