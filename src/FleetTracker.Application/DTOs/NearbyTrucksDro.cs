namespace FleetTracker.Application.DTOs;

public record NearbyTruckDto(
    Guid Id,
    string LicensePlate,
    string Model,
    double DistanceKm
);