using FleetTracker.Application.Interfaces;
using FleetTracker.Domain.Entities;
using FleetTracker.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace FleetTracker.Infrastructure.Repositories;

public class DriverRepository : IDriverRepository
{
    private readonly FleetDbContext _context;

    public DriverRepository(FleetDbContext context)
    {
        _context = context;
    }

    public async Task<Driver?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return await _context.Drivers.FirstOrDefaultAsync(d => d.Id == id, cancellationToken);
    }

    public async Task AddAsync(Driver driver, CancellationToken cancellationToken)
    {
        await _context.Drivers.AddAsync(driver, cancellationToken);
    }

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken)
    {
        return await _context.SaveChangesAsync(cancellationToken);
    }
}
