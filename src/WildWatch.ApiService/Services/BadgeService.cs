using Microsoft.EntityFrameworkCore;
using WildWatch.ApiService.Contracts;
using WildWatch.ApiService.Data;

namespace WildWatch.ApiService.Services;

public class BadgeService
{
    private readonly WildWatchDbContext _db;

    public BadgeService(WildWatchDbContext db)
    {
        _db = db;
    }

    public async Task<IReadOnlyList<BadgeDto>> GetBadgesForObserverAsync(string observerName)
    {
        var badges = await _db.Badges
            .OrderBy(b => b.Threshold)
            .ToListAsync();

        var awarded = await _db.AwardedBadges
            .Where(a => a.ObserverName == observerName)
            .ToListAsync();

        return badges
            .Select(b =>
            {
                var match = awarded.FirstOrDefault(a => a.BadgeId == b.Id);
                return new BadgeDto(b.Code, b.Name, b.Description, match is not null, match?.AwardedAt);
            })
            .ToList();
    }

    public Task EvaluateAsync(string observerName)
    {
        return Task.CompletedTask;
    }
}
