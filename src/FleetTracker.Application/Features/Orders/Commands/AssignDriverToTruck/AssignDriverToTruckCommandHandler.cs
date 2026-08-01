using FleetTracker.Application.DTOs;
using FleetTracker.Application.Exceptions;
using FleetTracker.Application.Interfaces;
using FleetTracker.Domain.Entities;
using MediatR;

namespace FleetTracker.Application.Features.Orders.Commands.AssignDriverToTruck;

public class AssignDriverToTruckCommandHandler : IRequestHandler<AssignDriverToTruckCommand, AssignmentResultDto>
{
    private readonly IOrderRepository _orderRepository;
    private readonly ITruckRepository _truckRepository;
    private readonly IDriverRepository _driverRepository;

    public AssignDriverToTruckCommandHandler(
        IOrderRepository orderRepository, 
        ITruckRepository truckRepository, 
        IDriverRepository driverRepository)
    {
        _orderRepository = orderRepository;
        _truckRepository = truckRepository;
        _driverRepository = driverRepository;
    }

    public async Task<AssignmentResultDto> Handle(AssignDriverToTruckCommand request, CancellationToken cancellationToken)
    {
        // 1. Fetch Entities
        var order = await _orderRepository.GetByIdAsync(request.OrderId, cancellationToken);
        if (order is null) throw new NotFoundException(nameof(Order), request.OrderId);

        var truck = await _truckRepository.GetByIdAsync(request.TruckId, cancellationToken);
        if (truck is null) throw new NotFoundException(nameof(Truck), request.TruckId);

        var driver = await _driverRepository.GetByIdAsync(request.DriverId, cancellationToken);
        if (driver is null) throw new NotFoundException(nameof(Driver), request.DriverId);

        // 2. Execute Domain Logic (The State Machine we built in Phase 2!)
        // If this fails (e.g., truck is broken, driver is busy), it throws a DomainException
        order.AssignTruckAndDriver(truck, driver);

        // 3. Persist Changes
        await _orderRepository.UpdateAsync(order, cancellationToken);
        await _orderRepository.SaveChangesAsync(cancellationToken);

        // 4. Return DTO
        return new AssignmentResultDto(
            order.Id, 
            order.Status.ToString(), 
            order.AssignedDriverId!.Value, 
            order.AssignedTruckId!.Value);
    }
}