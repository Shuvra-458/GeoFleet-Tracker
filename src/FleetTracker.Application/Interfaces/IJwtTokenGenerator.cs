using FleetTracker.Domain.Entities;

namespace FleetTracker.Application.Interfaces;

public interface IJwtTokenGenerator
{
    string GenerateToken(User user);
}
