using FleetTracker.Application.Interfaces;
using FleetTracker.Domain.Entities;
using MediatR;

namespace FleetTracker.Application.Features.Trucks.Commands.CreateTruck;

public record CreateTruckCommand : IRequest<Guid>
{
    public string Vin { get; init; } = string.Empty;
    public string LicensePlate { get; init; } = string.Empty;
    public string Model { get; init; } = string.Empty;
    public int CapacityKg { get; init; }
}

public class CreateTruckCommandHandler : IRequestHandler<CreateTruckCommand, Guid>
{
    private readonly ITruckRepository _repository;
    public CreateTruckCommandHandler(ITruckRepository repository) => _repository = repository;

    public async Task<Guid> Handle(CreateTruckCommand request, CancellationToken cancellationToken)
    {
        var truck = new Truck(request.Vin, request.LicensePlate, request.Model, request.CapacityKg);
        await _repository.AddAsync(truck, cancellationToken);
        await _repository.SaveChangesAsync(cancellationToken);
        return truck.Id;
    }
}
