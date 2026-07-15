namespace WildWatch.ApiService.Models;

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

public enum BadgeType
{
    SightingCount,
    SpeciesCount,
    PhotoCount
}
