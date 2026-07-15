using WildWatch.ApiService.Services;

namespace WildWatch.ApiService.Endpoints;

public static class BadgeEndpoints
{
    public static void MapBadgeEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/badges");

        group.MapGet("/{observerName}", async (string observerName, BadgeService service) =>
            await service.GetBadgesForObserverAsync(observerName));
    }
}
