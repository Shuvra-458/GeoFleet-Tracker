using FleetTracker.Api.BackgroundServices;
using FleetTracker.Application.Features.Orders.Commands.AssignDriverToTruck;
using FleetTracker.Application.Features.Orders.Commands.CreateOrder;
using FleetTracker.Application.Features.Orders.Commands.StartTrip;
using FleetTracker.Application.Features.Orders.Queries.GetOrderDetails;
using FleetTracker.Application.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FleetTracker.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin")]
public class OrdersController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ITripQueue _tripQueue;

    public OrdersController(IMediator mediator, ITripQueue tripQueue)
    {
        _mediator = mediator;
        _tripQueue = tripQueue;
    }

    [HttpPost]
    public async Task<IActionResult> CreateOrder([FromBody] CreateOrderCommand command)
    {
        var orderId = await _mediator.Send(command);
        return CreatedAtAction(nameof(CreateOrder), new { id = orderId }, orderId);
    }

    [HttpPost("{orderId}/assign")]
    public async Task<IActionResult> AssignDriverToTruck(Guid orderId, [FromBody] AssignDriverRequest request)
    {
        var command = new AssignDriverToTruckCommand
        {
            OrderId = orderId,
            TruckId = request.TruckId,
            DriverId = request.DriverId
        };

        var result = await _mediator.Send(command);
        return Ok(result);
    }

    [HttpPost("{orderId}/start-trip")]
    public async Task<IActionResult> StartTrip(Guid orderId, [FromServices] IGeocodingService geocoder)
    {
        // 1. Update DB status to InTransit
        await _mediator.Send(new StartTripCommand { OrderId = orderId });

        // 2. Get Order Details
        var orderDetails = await _mediator.Send(new GetOrderDetailsQuery { OrderId = orderId });

        // 3. Geocode Origin and Destination
        var startCoords = await geocoder.GetCoordinatesAsync(orderDetails.Origin);
        var endCoords = await geocoder.GetCoordinatesAsync(orderDetails.Destination);

        if (startCoords == null || endCoords == null)
            return BadRequest("Could not find coordinates for the origin or destination.");

        var (startLat, startLng) = startCoords.Value;
        var (endLat, endLng) = endCoords.Value;

        // 4. Queue the background trip simulation
        var trip = new TripDetails(orderId, orderDetails.Destination, startLat, startLng, endLat, endLng);
        
        // Fixed: Changed Channel to TripChannel
        await _tripQueue.TripChannel.Writer.WriteAsync(trip);

        return Ok(new { message = "Trip started. Open the live map dashboard!" });
    }
}

// Helper class for the request body
public record AssignDriverRequest(Guid TruckId, Guid DriverId);