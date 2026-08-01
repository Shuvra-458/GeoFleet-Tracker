using FleetTracker.Application.Features.Orders.Commands.AssignDriverToTruck;
using FleetTracker.Application.Features.Orders.Commands.CreateOrder;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FleetTracker.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin")] // Only Admins can manage orders
public class OrdersController : ControllerBase
{
    private readonly IMediator _mediator;
    public OrdersController(IMediator mediator) => _mediator = mediator;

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
}

// Helper class for the request body
public record AssignDriverRequest(Guid TruckId, Guid DriverId);