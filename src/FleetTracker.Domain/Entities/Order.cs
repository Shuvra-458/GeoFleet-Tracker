using FleetTracker.Domain.Common;
using FleetTracker.Domain.Enums;
using FleetTracker.Domain.Exceptions;

namespace FleetTracker.Domain.Entities;

public class Order : BaseEntity
{
    public string Origin { get; private set; } = string.Empty;
    public string Destination { get; private set; } = string.Empty;
    public int WeightKg { get; private set; }
    public OrderStatus Status { get; private set; }

    public Guid? AssignedDriverId { get; private set; }
    public Guid? AssignedTruckId { get; private set; }

    private Order() { }

    public Order(string origin, string destination, int weightKg)
    {
        if (string.IsNullOrWhiteSpace(origin) || string.IsNullOrWhiteSpace(destination))
            throw new DomainException("Origin and Destination are required.");
        
        if (weightKg <= 0)
            throw new DomainException("Weight must be greater than zero.");
        
        Origin = origin;
        Destination = destination;
        WeightKg = weightKg;
        Status = OrderStatus.Pending;
    }

    // State Machine: Pending -> Assigned
    public void AssignTruckAndDriver(Truck truck, Driver driver)
    {
        if (Status != OrderStatus.Pending)
            throw new DomainException("Order is already assigned or completed.");
        
        if (truck.CapacityKg < WeightKg)
            throw new DomainException($"Truck {truck.LicensePlate} cannot carry this load. Required: {WeightKg}kg, Capacity: {truck.CapacityKg}kg.");
        
        // Driver cannot be assigned to two trucks at once
        driver.AssignToTrip();

        AssignedTruckId = truck.Id;
        AssignedDriverId = driver.Id;
        Status = OrderStatus.Assigned;
    }

    // State Machine : Assigned -> Transit
    public void StartTransit()
    {
        if (Status != OrderStatus.Assigned)
            throw new DomainException("Order must be in 'Assigned' status to start transit.");
        
        Status = OrderStatus.InTransit;
    }

    // State Machine : InTransit -> Delivered
    public void MarkDelivered(Driver driver)
    {
        if (Status != OrderStatus.InTransit)
            throw new DomainException("Order must be 'InTransit' to be marked as delivered.");
        
        driver.CompleteTrip();
        Status = OrderStatus.Delivered;
    }

    public void Cancel()
    {
        if (Status == OrderStatus.Delivered || Status == OrderStatus.Cancelled)
            throw new DomainException("Cannot cancel a delivered or already cancelled order.");
        
        Status = OrderStatus.Cancelled;
    }
}