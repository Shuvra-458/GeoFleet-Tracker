using FleetTracker.Application.Interfaces;
using FleetTracker.Domain.Entities;
using FleetTracker.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using NetTopologySuite.Geometries;

namespace FleetTracker.Infrastructure.Repositories;

public class TruckRepository : ITruckRepository
{
    private readonly FleetDbContext _context;

    public TruckRepository(FleetDbContext context)
    {
        _context = context;
    }

    public async Task<Truck?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return await _context.Trucks.FirstOrDefaultAsync(t => t.Id == id, cancellationToken);
    }

    public async Task AddAsync(Truck truck, CancellationToken cancellationToken)
    {
        await _context.Trucks.AddAsync(truck, cancellationToken);
    }

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken)
    {
        return await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task<List<Truck>> GetAvailableTrucksNearbyAsync(Point location, double radiusKm, CancellationToken cancellationToken)
    {
        double radiusDegrees = radiusKm / 111.32;

        return await _context.Trucks
            .Where(t => t.Status == Domain.Enums.TruckStatus.Idle)
            // Combining the checks removes the CS8602 warning entirely
            .Where(t => t.CurrentLocation != null && t.CurrentLocation.IsWithinDistance(location, radiusDegrees))
            .ToListAsync(cancellationToken);
    }
}