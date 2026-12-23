using System.Text.Json;

namespace HistoricalWeather.API.Services;

public sealed class WeatherService(
    IHostEnvironment environment,
    OpenMeteoClient client,
    ILogger<WeatherService> logger)
{
    private readonly string directory = Path.Combine(environment.ContentRootPath, "weather-data");
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        RespectRequiredConstructorParameters = true,
        WriteIndented = true
    };

    public async Task<WeatherFetchResult> GetAsync(string date, CancellationToken cancellationToken = default)
    {
        var path = Path.Combine(directory, $"{date}.json");
        if (File.Exists(path))
        {
            try
            {
                var json = await File.ReadAllTextAsync(path, cancellationToken);
                var stored = JsonSerializer.Deserialize<DailyWeather>(json, JsonOptions);
                if (stored?.Date == date)
                {
                    logger.LogInformation("Reusing stored weather for {Date}", date);
                    return new(stored, null);
                }

                logger.LogWarning("Stored weather does not match {Date}", date);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException)
            {
                logger.LogWarning(ex, "Could not read stored weather for {Date}", date);
            }
        }

        var result = await client.FetchAsync(date, cancellationToken);
        if (result.Weather is null)
        {
            return result;
        }

        try
        {
            Directory.CreateDirectory(directory);
            var json = JsonSerializer.Serialize(result.Weather, JsonOptions);
            await SaveAsync(path, json, cancellationToken);
            logger.LogInformation("Saved weather for {Date}", date);
            return result;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            logger.LogError(ex, "Could not save weather for {Date}", date);
            return result with { Error = "Weather retrieved but could not be saved locally." };
        }
    }

    private static async Task SaveAsync(string path, string json, CancellationToken cancellationToken)
    {
        // Publish only complete files so concurrent readers never see partial JSON.
        var temporaryPath = $"{path}.{Guid.NewGuid():N}.tmp";
        try
        {
            await File.WriteAllTextAsync(temporaryPath, json, cancellationToken);
            File.Move(temporaryPath, path, overwrite: true);
        }
        finally
        {
            File.Delete(temporaryPath);
        }
    }
}
