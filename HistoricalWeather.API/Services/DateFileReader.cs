using System.Globalization;

namespace HistoricalWeather.API.Services;

public record InvalidDate(int LineNumber, string Input, string Error);

public record DateReadResult(
    IReadOnlyList<string> Dates,
    IReadOnlyList<InvalidDate> InvalidDates,
    string? FileError);

public sealed class DateFileReader(IHostEnvironment environment, ILogger<DateFileReader> logger)
{
    private static readonly string[] Formats = ["MM/dd/yyyy", "MMMM d, yyyy", "MMM-d-yyyy"];

    public async Task<DateReadResult> ReadAsync(CancellationToken cancellationToken = default)
    {
        var path = Path.Combine(environment.ContentRootPath, "dates.txt");
        var dates = new List<string>();
        var invalidDates = new List<InvalidDate>();
        var lineNumber = 0;

        logger.LogInformation("Reading dates from {Path}", path);
        try
        {
            await foreach (var line in File.ReadLinesAsync(path, cancellationToken))
            {
                lineNumber++;
                if (DateOnly.TryParseExact(line.Trim(), Formats, CultureInfo.InvariantCulture,
                    DateTimeStyles.None, out var date))
                {
                    dates.Add(date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
                }
                else
                {
                    invalidDates.Add(new InvalidDate(lineNumber, line, "Invalid date."));
                    logger.LogWarning("Invalid date on line {LineNumber}: {Input}", lineNumber, line);
                }
            }
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            logger.LogError(ex, "Failed to read {Path} after {LineCount} lines", path, lineNumber);
            return new(dates, invalidDates, "Could not read dates.txt.");
        }

        logger.LogInformation("Read {ValidCount} valid and {InvalidCount} invalid dates",
            dates.Count, invalidDates.Count);
        return new(dates, invalidDates, null);
    }
}
