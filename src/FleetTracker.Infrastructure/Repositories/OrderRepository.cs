using FleetTracker.Application.Interfaces;
using FleetTracker.Domain.Entities;
using FleetTracker.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace FleetTracker.Infrastructure.Repositories;

public class OrderRepository : IOrderRepository
{
    private readonly FleetDbContext _context;

    public OrderRepository(FleetDbContext context)
    {
        _context = context;
    }

    public async Task<Order?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return await _context.Orders.FirstOrDefaultAsync(o => o.Id == id, cancellationToken);
    }

    public async Task UpdateAsync(Order order, CancellationToken cancellationToken)
    {
        _context.Orders.Update(order);
        await Task.CompletedTask;
    }

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken)
    {
        return await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task AddAsync(Order order, CancellationToken cancellationToken)
    {
        await _context.Orders.AddAsync(order, cancellationToken);
    }
}