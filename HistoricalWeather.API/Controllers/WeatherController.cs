using HistoricalWeather.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace HistoricalWeather.API.Controllers;

[ApiController]
[Route("api/weather")]
public class WeatherController(
    DateFileReader reader,
    WeatherService weatherService,
    ILogger<WeatherController> logger) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<WeatherResponse>> Get(CancellationToken cancellationToken)
    {
        var input = await reader.ReadAsync(cancellationToken);
        var entries = new List<WeatherEntry>();

        foreach (var date in input.Dates)
        {
            var result = await weatherService.GetAsync(date, cancellationToken);
            var weather = result.Weather;
            var status = weather is null ? "error" : result.Error is null ? "success" : "warning";

            entries.Add(new WeatherEntry(date, weather?.MinTemperatureC, weather?.MaxTemperatureC,
                weather?.PrecipitationMm, status, result.Error));
        }

        var response = new WeatherResponse(entries, input.InvalidDates, input.FileError);
        if (input.FileError is not null && entries.Count == 0)
        {
            return StatusCode(StatusCodes.Status500InternalServerError, response);
        }

        logger.LogInformation("Returning {EntryCount} weather entries and {InvalidCount} invalid dates",
            entries.Count, input.InvalidDates.Count);
        return Ok(response);
    }
}

public record WeatherResponse(
    IReadOnlyList<WeatherEntry> Entries,
    IReadOnlyList<InvalidDate> InvalidDates,
    string? Error);

public record WeatherEntry(
    string Date,
    decimal? MinTemperatureC,
    decimal? MaxTemperatureC,
    decimal? PrecipitationMm,
    string Status,
    string? Error);
