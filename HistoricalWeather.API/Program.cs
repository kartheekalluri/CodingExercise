using HistoricalWeather.API.Services;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddSingleton<DateFileReader>();
builder.Services.AddHttpClient<OpenMeteoClient>();
builder.Services.AddScoped<WeatherService>();

if (builder.Environment.IsDevelopment())
{
    var uiOrigin = builder.Configuration["UiOrigin"]
        ?? throw new InvalidOperationException("UiOrigin is required for local development.");
    builder.Services.AddCors(options => options.AddDefaultPolicy(policy =>
        policy.WithOrigins(uiOrigin).WithMethods(HttpMethods.Get)));
}

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseCors();
}

app.MapControllers();
app.Run();
