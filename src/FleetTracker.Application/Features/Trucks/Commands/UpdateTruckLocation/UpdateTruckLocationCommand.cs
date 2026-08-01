using FleetTracker.Application.Exceptions;
using FleetTracker.Application.Interfaces;
using FleetTracker.Domain.Entities;
using MediatR;

namespace FleetTracker.Application.Features.Trucks.Commands.UpdateTruckLocation;

public record UpdateTruckLocationCommand : IRequest
{
    public Guid TruckId { get; init; }
    public double Latitude { get; init; }
    public double Longitude { get; init; }
}

public class UpdateTruckLocationCommandHandler : IRequestHandler<UpdateTruckLocationCommand>
{
    private readonly ITruckRepository _repository;
    public UpdateTruckLocationCommandHandler(ITruckRepository repository) => _repository = repository;

    public async Task Handle(UpdateTruckLocationCommand request, CancellationToken cancellationToken)
    {
        var truck = await _repository.GetByIdAsync(request.TruckId, cancellationToken)
            ?? throw new NotFoundException(nameof(Truck), request.TruckId);

        truck.UpdateLocation(request.Latitude, request.Longitude);
        await _repository.SaveChangesAsync(cancellationToken);

    }
}