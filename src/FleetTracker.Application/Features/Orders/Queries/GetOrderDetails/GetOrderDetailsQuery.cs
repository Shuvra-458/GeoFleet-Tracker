using FleetTracker.Application.Exceptions;
using FleetTracker.Application.Interfaces;
using FleetTracker.Domain.Entities;
using MediatR;

namespace FleetTracker.Application.Features.Orders.Queries.GetOrderDetails;

public record GetOrderDetailsQuery : IRequest<OrderDetailsDto>
{
    public Guid OrderId { get; init; }
}

public record OrderDetailsDto(string Origin, string Destination);

public class GetOrderDetailsQueryHandler : IRequestHandler<GetOrderDetailsQuery, OrderDetailsDto>
{
    private readonly IOrderRepository _repo;
    public GetOrderDetailsQueryHandler(IOrderRepository repo) => _repo = repo;

    public async Task<OrderDetailsDto> Handle(GetOrderDetailsQuery request, CancellationToken cancellationToken)
    {
        var order = await _repo.GetByIdAsync(request.OrderId, cancellationToken)
            ?? throw new NotFoundException(nameof(Order), request.OrderId);
        
        return new OrderDetailsDto(order.Origin, order.Destination);
    }
}