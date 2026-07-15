using Microsoft.EntityFrameworkCore;
using WildWatch.ApiService.Contracts;
using WildWatch.ApiService.Data;
using WildWatch.ApiService.Models;

namespace WildWatch.ApiService.Services;

public class speciesService
{
    private readonly WildWatchDbContext _db;

    public speciesService(WildWatchDbContext db)
    {
        _db = db;
    }

    public async Task<IReadOnlyList<SpeciesDto>> GetAllAsync()
    {
        return await _db.Species
            .OrderBy(s => s.CommonName)
            .Select(s => new SpeciesDto(
                s.Id,
                s.CommonName,
                s.ScientificName,
                s.Category,
                s.ConservationStatus,
                s.Description))
            .ToListAsync();
    }

    public async Task<IReadOnlyList<SpeciesStatDto>> GetStatsAsync()
    {
        var species = await _db.Species.OrderBy(s => s.CommonName).ToListAsync();
        var stats = new List<SpeciesStatDto>();

        foreach (var s in species)
        {
            var count = await _db.Sightings.CountAsync(x => x.SpeciesId == s.Id);
            stats.Add(new SpeciesStatDto(s.Id, s.CommonName, count));
        }

        return stats;
    }
}
