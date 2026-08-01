using FleetTracker.Application.Features.Trucks.Commands.CreateTruck;
using FleetTracker.Application.Features.Trucks.Commands.UpdateTruckLocation;
using FleetTracker.Application.Features.Trucks.Queries.GetNearbyTrucks;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace FleetTracker.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize] // Must be logged in to use the endpoint
public class TrucksController : ControllerBase
{
    private readonly IMediator _mediator;
    public TrucksController(IMediator mediator) => _mediator = mediator;

    [HttpPost]
    [Authorize(Roles = "Admin")] // Only Admin can create trucks
    public async Task<IActionResult> CreateTruck([FromBody] CreateTruckCommand command)
    {
        var truckId = await _mediator.Send(command);
        return Ok(truckId);
    }

    [HttpPost("{truckId}/location")]
    public async Task<IActionResult> UpdateLocation(Guid truckId, [FromBody] UpdateLocationRequest request)
    {
        var command = new UpdateTruckLocationCommand
        {
            TruckId = truckId,
            Latitude = request.Latitude,
            Longitude = request.Longitude
        };

        await _mediator.Send(command);
        return NoContent();
    }

    [HttpGet("nearby")]
    public async Task<IActionResult> GetNearbyTrucks([FromQuery] double lat, [FromQuery] double lng, [FromQuery] double radiusKm = 50.0)
    {
        var query = new GetNearbyTrucksQuery
        {
            Latitude = lat,
            Longitude = lng,
            RadiusKm = radiusKm
        };

        var result = await _mediator.Send(query);
        return Ok(result);
    }
}

public record UpdateLocationRequest(double Latitude, double Longitude);
