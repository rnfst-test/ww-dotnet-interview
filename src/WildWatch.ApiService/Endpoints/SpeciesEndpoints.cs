using Microsoft.EntityFrameworkCore;
using WildWatch.ApiService.Data;
using WildWatch.ApiService.Services;

namespace WildWatch.ApiService.Endpoints;

public static class SpeciesEndpoints
{
    public static void MapSpeciesEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/species");

        group.MapGet("/", async (speciesService service) =>
            await service.GetAllAsync());

        group.MapGet("/search", async (string term, WildWatchDbContext db) =>
            await db.Species
            .FromSqlRaw($"SELECT * FROM Species WHERE CommonName LIKE '%{term}%' OR ScientificName LIKE '%{term}%'")
            .ToListAsync());

        group.MapGet("/stats", async (speciesService service) =>
            await service.GetStatsAsync());
    }
}
