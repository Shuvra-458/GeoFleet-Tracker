namespace FleetTracker.Application.DTOs;

public record AuthResultDto(
    string Username,
    string Role,
    string Token
);
