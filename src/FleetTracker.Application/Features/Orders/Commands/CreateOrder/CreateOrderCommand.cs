using FleetTracker.Application.DTOs;
using FleetTracker.Application.Interfaces;
using FleetTracker.Domain.Entities;
using MediatR;

namespace FleetTracker.Application.Features.Orders.Commands.CreateOrder;

public record CreateOrderCommand : IRequest<Guid>
{
    public string Origin { get; init; } = string.Empty;
    public string Destination { get; init; } = string.Empty;
    public int WeightKg { get; init; }

}

public class CreateOrderCommandHandler : IRequestHandler<CreateOrderCommand, Guid>
{
    private readonly IOrderRepository _repository;
    public CreateOrderCommandHandler(IOrderRepository repository) => _repository = repository;

    public async Task<Guid> Handle(CreateOrderCommand request, CancellationToken cancellationToken)
    {
        var order = new Order(request.Origin, request.Destination, request.WeightKg);
        await _repository.AddAsync(order, cancellationToken);
        await _repository.SaveChangesAsync(cancellationToken);
        return order.Id;
    }
}