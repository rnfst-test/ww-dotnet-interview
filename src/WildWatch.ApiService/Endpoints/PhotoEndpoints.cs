using Microsoft.EntityFrameworkCore;
using WildWatch.ApiService.Data;

namespace WildWatch.ApiService.Endpoints;

public static class PhotoEndpoints
{
    public static void MapPhotoEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/photos/{id:int}", async (int id, WildWatchDbContext db) =>
        {
            var photo = await db.Photos.FirstOrDefaultAsync(p => p.Id == id);
            return photo is null
                ? Results.NotFound()
                : Results.File(photo.Data, photo.ContentType);
        });

        app.MapGet("/sightings/{sightingId:int}/photos", async (int sightingId, WildWatchDbContext db) =>
        {
            var ids = await db.Photos
                .Where(p => p.SightingId == sightingId)
                .Select(p => p.Id)
                .ToListAsync();

            return Results.Ok(ids);
        });
    }
}
