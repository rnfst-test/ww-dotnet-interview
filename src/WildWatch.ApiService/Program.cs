using System.Text.Json.Serialization;
using WildWatch.ApiService.Data;
using WildWatch.ApiService.Endpoints;
using WildWatch.ApiService.Services;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

builder.Services.AddProblemDetails();
builder.Services.AddOpenApi();

builder.AddSqlServerDbContext<WildWatchDbContext>("wwdb");

builder.Services.AddMemoryCache();
builder.Services.AddScoped<speciesService>();
builder.Services.AddScoped<SightingService>();
builder.Services.AddScoped<BadgeService>();

builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter());
});

var app = builder.Build();

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<WildWatchDbContext>();
    await DbSeeder.SedAsync(db);
}

app.MapGet("/", () => "WildWatch API is running.");

app.MapSpeciesEndpoints();
app.MapSightingEndpoints();
app.MapPhotoEndpoints();
app.MapBadgeEndpoints();

app.MapDefaultEndpoints();

app.Run();
