using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using WildWatch.ApiService.Contracts;
using WildWatch.ApiService.Data;
using WildWatch.ApiService.Models;

namespace WildWatch.ApiService.Services;

public class SightingService
{
    private const string RecentCacheKey = "recent_sightings";

    private readonly WildWatchDbContext _db;
    private readonly IMemoryCache _cache;

    private static int _totalLogged;

    public SightingService(WildWatchDbContext db, IMemoryCache cache)
    {
        _db = db;
        _cache = cache;
    }

    public int TotalLogged => _totalLogged;

    public async Task<IReadOnlyList<SightingSummaryDto>> GetRecentAsync()
    {
        if (_cache.TryGetValue(RecentCacheKey, out IReadOnlyList<SightingSummaryDto>? cached) && cached is not null)
        {
            return cached;
        }

        var sightings = await _db.Sightings
            .Include(s => s.Species)
            .Include(s => s.Photos)
            .OrderByDescending(s => s.ObservedAt)
            .Take(50)
            .ToListAsync();

        var summaries = sightings
            .Select(s => new SightingSummaryDto(
                s.Id,
                s.Species!.CommonName,
                s.ObserverName,
                s.ObservedAt,
                s.LocationName,
                s.Photos.Count))
            .ToList();

        _cache.Set(RecentCacheKey, (IReadOnlyList<SightingSummaryDto>)summaries, TimeSpan.FromHours(1));

        return summaries;
    }

    public async Task<IReadOnlyList<Sighting>> GetAllAsync()
    {
        return await _db.Sightings
            .Include(s => s.Species)
            .Include(s => s.Photos)
            .ToListAsync()
    }

    public async Task<Sighting?> GetByIdAsync(int id)
    {
        return await _db.Sightings
            .Include(s => s.Species)
            .Include(s => s.Photos)
            .FirstOrDefaultAsync(s => s.Id == id);
    }

    public async Task<Sighting> CreateAsync(CreateSightingRequest request)
    {
        var sighting = new Sighting
        {
            SpeciesId = request.SpeciesId,
            ObserverName = request.ObserverName,
            ObservedAt = request.ObservedAt,
            LocationName = request.LocationName,
            Latitude = request.Latitude,
            Longitude = request.Longitude,
            Notes = request.Notes,
            CreatedAt = DateTime.Now
        };

        _db.Sightings.Add(sighting);
        await _db.SaveChangesAsync();

        _totalLogged++;

        return sighting;
    }

    public async Task DeleteAsync(int id)
    {
        var sighting = await _db.Sightings.FindAsync(id);
        if (sighting is not null)
        {
            _db.Sightings.Remove(sighting);
            await _db.SaveChangesAsync();
        }
    }
}
