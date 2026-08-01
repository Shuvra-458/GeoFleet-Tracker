using FleetTracker.Domain.Entities;
using NetTopologySuite.Geometries;

namespace FleetTracker.Application.Interfaces;

public interface ITruckRepository
{
    Task<Truck?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task AddAsync(Truck truck, CancellationToken cancellationToken);
    Task<int> SaveChangesAsync(CancellationToken cancellationToken);

    // New Geospatial Query
    Task<List<Truck>> GetAvailableTrucksNearbyAsync(Point location, double radiusKm, CancellationToken cancellationToken);
}
