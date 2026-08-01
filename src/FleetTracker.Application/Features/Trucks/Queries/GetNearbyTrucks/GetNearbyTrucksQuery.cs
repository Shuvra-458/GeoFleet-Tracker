using FleetTracker.Application.DTOs;
using FleetTracker.Application.Interfaces;
using MediatR;
using NetTopologySuite.Geometries;

namespace FleetTracker.Application.Features.Trucks.Queries.GetNearbyTrucks;

public record GetNearbyTrucksQuery : IRequest<List<NearbyTruckDto>>
{
    public double Latitude { get; init; }
    public double Longitude { get; init; }
    public double RadiusKm { get; init; } = 50.0;
}

public class GetNearbyTrucksQueryHandler : IRequestHandler<GetNearbyTrucksQuery, List<NearbyTruckDto>>
{
    private readonly ITruckRepository _repository;
    public GetNearbyTrucksQueryHandler(ITruckRepository repository) => _repository = repository;

    public async Task<List<NearbyTruckDto>> Handle(GetNearbyTrucksQuery request, CancellationToken cancellationToken)
    {
        var point = new Point(request.Longitude, request.Latitude) { SRID = 4326 };

        var trucks = await _repository.GetAvailableTrucksNearbyAsync(point, request.RadiusKm, cancellationToken);

        return trucks.Select(t => new NearbyTruckDto(
            t.Id,
            t.LicensePlate,
            t.Model,
            Math.Round(t.CurrentLocation!.Distance(point) * 111.32, 2) // Convert degrees back to KM
        )).ToList();
    }
}