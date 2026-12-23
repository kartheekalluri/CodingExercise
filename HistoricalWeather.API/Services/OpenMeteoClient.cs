using System.Text.Json;
using System.Text.Json.Serialization;

namespace HistoricalWeather.API.Services;

public record DailyWeather(string Date, decimal MinTemperatureC, decimal MaxTemperatureC, decimal PrecipitationMm);

public record WeatherFetchResult(DailyWeather? Weather, string? Error);

public sealed class OpenMeteoClient(HttpClient http, ILogger<OpenMeteoClient> logger)
{
    private const string DallasArchiveUrl =
        "https://archive-api.open-meteo.com/v1/archive?latitude=32.78&longitude=-96.8" +
        "&daily=temperature_2m_min,temperature_2m_max,precipitation_sum" +
        "&temperature_unit=celsius&precipitation_unit=mm&timezone=auto";

    public async Task<WeatherFetchResult> FetchAsync(string date, CancellationToken cancellationToken = default)
    {
        logger.LogInformation("Requesting Dallas weather for {Date}", date);
        try
        {
            var url = $"{DallasArchiveUrl}&start_date={date}&end_date={date}";
            var response = await http.GetFromJsonAsync<ArchiveResponse>(url, cancellationToken);
            var daily = response?.Daily;

            if (daily?.Time is not [var returnedDate] || returnedDate != date ||
                daily.Minimum is not [decimal min] || daily.Maximum is not [decimal max] ||
                daily.Precipitation is not [decimal precipitation])
            {
                logger.LogWarning("Missing or incomplete Open-Meteo data for {Date}", date);
                return new(null, "No complete weather data available for this date.");
            }

            logger.LogInformation("Retrieved Dallas weather for {Date}", date);
            return new(new DailyWeather(date, min, max, precipitation), null);
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            logger.LogWarning("Open-Meteo request timed out for {Date}", date);
            return new(null, "Weather request timed out.");
        }
        catch (Exception ex) when (ex is HttpRequestException or IOException or JsonException)
        {
            logger.LogError(ex, "Failed to retrieve Open-Meteo weather for {Date}", date);
            return new(null, "Could not retrieve weather data.");
        }
    }

    private sealed record ArchiveResponse(DailyData? Daily);

    private sealed record DailyData(
        string[]? Time,
        [property: JsonPropertyName("temperature_2m_min")] decimal?[]? Minimum,
        [property: JsonPropertyName("temperature_2m_max")] decimal?[]? Maximum,
        [property: JsonPropertyName("precipitation_sum")] decimal?[]? Precipitation);
}
