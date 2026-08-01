using FleetTracker.Domain.Entities;
using FleetTracker.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace FleetTracker.Infrastructure.Persistence;

public static class FleetDbContextSeed
{
    public static async Task SeedAsync(FleetDbContext context)
    {
        if (!await context.Users.AnyAsync())
        {
            var adminHash = BCrypt.Net.BCrypt.HashPassword("Admin@123");
            context.Users.Add(new User("admin", adminHash, UserRole.Admin));
            
            var driverHash = BCrypt.Net.BCrypt.HashPassword("Driver@123");
            context.Users.Add(new User("driver1", driverHash, UserRole.Driver));

            await context.SaveChangesAsync();
        }
    }
}
