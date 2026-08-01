using System;
using FluentAssertions;
using FleetTracker.Domain.Entities;
using FleetTracker.Domain.Enums; // <-- This was missing!
using FleetTracker.Domain.Exceptions;
using Xunit;

namespace FleetTracker.Tests;

public class OrderTests
{
    private readonly Driver _availableDriver = new("John Doe", "ABC-12345", "555-1234");
    private readonly Truck _idleTruck = new("1HGCM82633A123456", "TRK-100", "Volvo", 5000);

    [Fact]
    public void AssignTruckAndDriver_ShouldSucceed_WhenTruckHasCapacityAndDriverIsAvailable()
    {
        // Arrange
        var order = new Order("Warehouse A", "Warehouse B", 3000);

        // Act
        order.AssignTruckAndDriver(_idleTruck, _availableDriver);

        // Assert
        order.Status.Should().Be(OrderStatus.Assigned);
        order.AssignedDriverId.Should().Be(_availableDriver.Id);
        order.AssignedTruckId.Should().Be(_idleTruck.Id);
    }

    [Fact]
    public void AssignTruckAndDriver_ShouldThrow_WhenTruckCapacityIsTooLow()
    {
        // Arrange
        var smallTruck = new Truck("1HGCM82633A123457", "TRK-200", "Ford", 1000);
        var order = new Order("Warehouse A", "Warehouse B", 3000);

        // Act
        Action act = () => order.AssignTruckAndDriver(smallTruck, _availableDriver);

        // Assert
        act.Should().Throw<DomainException>()
           .WithMessage("*cannot carry this load*");
    }

    [Fact]
    public void StartTransit_ShouldThrow_WhenOrderIsNotAssigned()
    {
        // Arrange
        var order = new Order("Warehouse A", "Warehouse B", 3000);

        // Act
        Action act = () => order.StartTransit();

        // Assert
        act.Should().Throw<DomainException>()
           .WithMessage("*must be in 'Assigned' status*");
    }
}