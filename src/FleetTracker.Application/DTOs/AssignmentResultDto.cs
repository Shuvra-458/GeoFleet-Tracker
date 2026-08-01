namespace FleetTracker.Application.DTOs;

public record AssignmentResultDto(
    Guid OrderId,
    string Status,
    Guid AssignedDriverId,
    Guid AssignedTruckId
);