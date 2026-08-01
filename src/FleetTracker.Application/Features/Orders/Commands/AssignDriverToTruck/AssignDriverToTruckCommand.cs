using FleetTracker.Application.DTOs;
using MediatR;

namespace FleetTracker.Application.Features.Orders.Commands.AssignDriverToTruck;

public record AssignDriverToTruckCommand : IRequest<AssignmentResultDto>
{
    public Guid OrderId { get; init; }
    public Guid TruckId { get; init; }
    public Guid DriverId { get; init; }
}

