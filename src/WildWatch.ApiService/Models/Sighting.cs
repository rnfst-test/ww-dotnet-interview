namespace WildWatch.ApiService.Models;

public class Sighting
{
    public int Id { get; set; }
    public int SpeciesId { get; set; }
    public Species? Species { get; set; }
    public string ObserverName { get; set; } = string.Empty;
    public DateTime ObservedAt { get; set; }
    public string LocationName { get; set; } = string.Empty;
    public double? Latitude { get; set; }
    public double? Longitude { get; set; }
    public string Notes { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public List<Photo> Photos { get; set; } = new();
}
