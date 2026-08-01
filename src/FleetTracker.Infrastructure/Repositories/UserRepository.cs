using FleetTracker.Application.Interfaces;
using FleetTracker.Domain.Entities;
using FleetTracker.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace FleetTracker.Infrastructure.Repositories;

public class UserRepository : IUserRepository
{
    private readonly FleetDbContext _context;

    public UserRepository(FleetDbContext context)
    {
        _context = context;
    }

    public async Task<User?> GetByUsernameAsync(string username, CancellationToken cancellationToken)
    {
        // Fetch the user by their username
        return await _context.Users.FirstOrDefaultAsync(u => u.Username == username, cancellationToken);
    }

    public async Task AddAsync(User user, CancellationToken cancellationToken)
    {
        await _context.Users.AddAsync(user, cancellationToken);
    }

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken)
    {
        return await _context.SaveChangesAsync(cancellationToken);
    }
}