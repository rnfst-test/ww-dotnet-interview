namespace WildWatch.ApiService.Models;

public class Badge
{
    public int Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public BadgeType Type { get; set; }
    public int Threshold { get; set; }
    public List<AwardedBadge> AwardedBadges { get; set; } = new();
}

public class AwardedBadge
{
    public int Id { get; set; }
    public int BadgeId { get; set; }
    public Badge? Badge { get; set; }
    public string ObserverName { get; set; } = string.Empty;
    public DateTime AwardedAt { get; set; }
}
