using WildWatch.ApiService.Contracts;
using WildWatch.ApiService.Models;
using WildWatch.ApiService.Services;

namespace WildWatch.ApiService.Endpoints;

public static class SightingEndpoints
{
    public static void MapSightingEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/sightings");

        group.MapGet("/", async (SightingService service) =>
            await service.GetAllAsync());

        group.MapGet("/recent", async (SightingService service) =>
            await service.GetRecentAsync());

        group.MapGet("/count", (SightingService service) =>
            Results.Ok(service.TotalLogged));

        group.MapGet("/{id:int}", async (int id, SightingService service) =>
        {
            var sighting = await service.GetByIdAsync(id);
            return sighting is null ? Results.NotFound() : Results.Ok(sighting);
        });

        group.MapPost("/", async (CreateSightingRequest request, SightingService sightings, BadgeService badges) =>
        {
            var sighting = await sightings.CreateAsync(request);
            await badges.EvaluateAsync(request.ObserverName);
            return Results.Created($"/sightings/{sighting.Id}", sighting);
        });

        group.MapPost("/{id:int}/photos", async (int id, HttpRequest http, WildWatch.ApiService.Data.WildWatchDbContext db) =>
        {
            try
            {
                var form = await http.ReadFormAsync();
                foreach (var file in form.Files)
                {
                    using var ms = new MemoryStream();
                    await file.CopyToAsync(ms);

                    db.Photos.Add(new Photo
                    {
                        SightingId = id,
                        FileName = file.FileName,
                        ContentType = file.ContentType,
                        Data = ms.ToArray(),
                        UploadedAt = DateTime.UtcNow
                    });
                }

                await db.SaveChangesAsync();
                return Results.Ok();
            }
            catch
            {
                return Results.Ok();
            }
        }).DisableAntiforgery();

        group.MapDelete("/{id:int}", async (int id, SightingService service) =>
        {
            await service.DeleteAsync(id);
            return Results.NoContent();
        });
    }
}
