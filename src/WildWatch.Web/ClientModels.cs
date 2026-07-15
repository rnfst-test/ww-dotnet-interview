namespace WildWatch.Web;

public enum SpeciesCategory
{
    Bird,
    Mammal,
    Reptile,
    Amphibian,
    Fish,
    Insect,
    Arachnid
}

public enum ConservationStatus
{
    LeastConcern,
    NearThreatened,
    Vulnerable,
    Endangered,
    CriticallyEndangered
}

public record SpeciesModel(
    int Id,
    string CommonName,
    string ScientificName,
    SpeciesCategory Category,
    ConservationStatus ConservationStatus,
    string Description);

public record SpeciesStatModel(
    int SpeciesId,
    string CommonName,
    int SightingCount);

public record SightingSummaryModel(
    int Id,
    string SpeciesCommonName,
    string ObserverName,
    DateTime ObservedAt,
    string LocationName,
    int PhotoCount);

public record BadgeModel(
    string Code,
    string Name,
    string Description,
    bool Earned,
    DateTime? AwardedAt);

public record CreateSightingModel(
    int SpeciesId,
    string ObserverName,
    DateTime ObservedAt,
    string LocationName,
    double? Latitude,
    double? Longitude,
    string Notes);
