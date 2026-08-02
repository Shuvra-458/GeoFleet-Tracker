using FleetTracker.Application.Exceptions;
using FleetTracker.Application.Interfaces;
using FleetTracker.Domain.Entities;
using MediatR;

namespace FleetTracker.Application.Features.Orders.Commands.StartTrip;

public record StartTripCommand : IRequest
{
    public Guid OrderId { get; init; }
}

public class StartTripCommandHandler : IRequestHandler<StartTripCommand>
{
    private readonly IOrderRepository _orderRepository;
    private readonly ITruckRepository _truckRepository;

    public StartTripCommandHandler(IOrderRepository orderRepository, ITruckRepository truckRepository)
    {
        _orderRepository = orderRepository;
        _truckRepository = truckRepository;
    }

    public async Task Handle(StartTripCommand request, CancellationToken cancellationToken)
    {
        var order = await _orderRepository.GetByIdAsync(request.OrderId, cancellationToken)
            ?? throw new NotFoundException(nameof(Order), request.OrderId);
        
        // Domain State Machine: Assigned -> InTransit
        order.StartTransit();

        await _orderRepository.SaveChangesAsync(cancellationToken);
    }
}
