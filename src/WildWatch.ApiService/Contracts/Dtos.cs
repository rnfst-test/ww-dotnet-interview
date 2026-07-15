using WildWatch.ApiService.Models;

namespace WildWatch.ApiService.Contracts;

public record CreateSightingRequest(
    int SpeciesId,
    string ObserverName,
    DateTime ObservedAt,
    string LocationName,
    double? Latitude,
    double? Longitude,
    string Notes);

public record SightingSummaryDto(
    int Id,
    string SpeciesCommonName,
    string ObserverName,
    DateTime ObservedAt,
    string LocationName,
    int PhotoCount);

public record SpeciesDto(
    int Id,
    string CommonName,
    string ScientificName,
    SpeciesCategory Category,
    ConservationStatus ConservationStatus,
    string Description);

public record BadgeDto(
    string Code,
    string Name,
    string Description,
    bool Earned,
    DateTime? AwardedAt);

public record SpeciesStatDto(
    int SpeciesId,
    string CommonName,
    int SightingCount);
