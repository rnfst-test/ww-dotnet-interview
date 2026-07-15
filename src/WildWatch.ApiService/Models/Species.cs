namespace WildWatch.ApiService.Models;

public class Species
{
    public int Id { get; set; }
    public string CommonName { get; set; } = string.Empty;
    public string ScientificName { get; set; } = string.Empty;
    public SpeciesCategory Category { get; set; }
    public ConservationStatus ConservationStatus { get; set; }
    public string Description { get; set; } = string.Empty;
    public List<Sighting> Sightings { get; set; } = new();
}
