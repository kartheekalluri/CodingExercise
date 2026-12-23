# Historical Weather for Dallas, Texas

A .NET 10 Web API reads dates from a text file and retrieves daily weather from the [Open-Meteo Historical Weather API](https://open-meteo.com/en/docs/historical-weather-api). A separate Razor Pages app displays the results using Bootstrap and vanilla JavaScript.

## Solution structure and request flow

`HistoricalWeather.sln` contains two independently runnable projects.

- **HistoricalWeather.UI** — `Pages/Index.cshtml` renders the page. On load, `wwwroot/weather.js` calls `GET /api/weather`, displays the results and handles date sorting.
- **HistoricalWeather.API** — `Controllers/WeatherController.cs` coordinates three classes in `Services/`. `DateFileReader` validates and normalizes dates. For each valid date, `WeatherService` reuses local JSON or calls `OpenMeteoClient` and saves successful results. The controller returns weather entries and invalid inputs separately.

## Run locally

Install the .NET 10 SDK. The first lookup for each date needs internet access. No API key, database or Node.js installation is required.

From the directory containing `HistoricalWeather.sln`, build both projects.

```sh
dotnet build
```

**Build troubleshooting**

If the build stalls, retry with a single worker and build servers disabled.

```sh
dotnet build HistoricalWeather.sln -m:1 --disable-build-servers
```

Start the API in one terminal.

```sh
dotnet run --project HistoricalWeather.API --no-build --launch-profile http
```

Start the UI in a second terminal from the same directory.

```sh
dotnet run --project HistoricalWeather.UI --no-build --launch-profile http
```

Open [the weather page](http://localhost:5200/) or inspect [the JSON response](http://localhost:5100/api/weather). Use Ctrl+C in each terminal to stop the apps.

For Visual Studio 2026 on Windows, install the [ASP.NET and web development workload](https://learn.microsoft.com/en-us/aspnet/core/tutorials/razor-pages/razor-pages-start?tabs=visual-studio&view=aspnetcore-10.0) and the .NET 10 SDK. Open `HistoricalWeather.sln`, configure both projects as startup projects and select the HTTP profiles. Start the API first if running them separately. Local verification used the .NET CLI. Visual Studio execution was not tested.

The HTTP profiles use Development settings. If you change ports in either project's `Properties/launchSettings.json`, keep `WeatherApiUrl` in [UI configuration](HistoricalWeather.UI/appsettings.json) and `UiOrigin` in [API development configuration](HistoricalWeather.API/appsettings.Development.json) aligned. The browser calls the API directly. Development CORS permits GET requests from the configured UI origin.

## Check the results

1. Open the page. With the supplied [dates.txt](HistoricalWeather.API/dates.txt) and a successful lookup, expect three rows in ascending order. The page lists April 31, 2022 separately as invalid on line 4.
2. Select **Date** to reverse the order. Select it again to restore ascending order. Sorting runs in the browser.
3. Check `HistoricalWeather.API/weather-data/` for three JSON files. Refresh the page and check the API console for reuse messages. Existing complete records with matching dates avoid further Open-Meteo calls.
4. Stop the API and refresh the page to verify the connection error. Restart the API and reload to recover.

## Input and assumptions

- The API reads `HistoricalWeather.API/dates.txt` on each request. Edit that file to change the dates. Use one date per line in `MM/dd/yyyy`, `MMMM d, yyyy` or `MMM-d-yyyy` format. English month names are parsed independently of system locale. Blank or invalid lines are reported with their line numbers.
- Dallas coordinates are 32.78, −96.8. Each request covers one local calendar day using Open-Meteo's automatic timezone. Temperatures are in °C and precipitation totals in mm.
- The API needs write access to its content root to create `weather-data/yyyy-MM-dd.json` files. Stored results have no expiration. Unreadable, incomplete or mismatched records trigger a fresh lookup. Generated files are ignored by Git.

## API response

`GET /api/weather` returns `entries`, `invalidDates` and a top-level `error` for input file failures. Each valid date has a normalized `date`, `minTemperatureC`, `maxTemperatureC`, `precipitationMm`, `status` and `error`.

| Status | Meaning |
| --- | --- |
| `success` | Weather was loaded from disk or retrieved and saved. |
| `warning` | Weather is available, but the local save failed. |
| `error` | Weather could not be retrieved. Values are null and shown as dashes. |

Individual failures allow other dates to continue. Partial results return HTTP 200. An input file read failure with no valid entries returns HTTP 500.

## Application logging

The API uses built-in `ILogger<T>` structured console logging. It records validation counts and invalid line numbers, Open-Meteo requests and outcomes, JSON creation and reuse, and file or network failures. To check a refresh, look for `Reusing stored weather for {Date}` with no new `Requesting Dallas weather for {Date}` for the same date.

## Verified scenarios

- Temporary API and service harnesses checked date parsing, missing files, HTTP failures, timeouts, incomplete responses, JSON reuse and recovery from corrupt files.
- Headless Firefox checks used a temporary API fixture and the running application. They covered loading, sorting, invalid dates, partial failures and an offline API. With live Open-Meteo data, all three displayed rows matched the saved JSON. The second load reused all three files.

These were development checks. The repository contains no permanent automated test suite.

See [AI_NOTES.md](AI_NOTES.md) for the development workflow.
