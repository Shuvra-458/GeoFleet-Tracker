using FleetTracker.Application.Features.Drivers.Commands.CreateDriver;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace FleetTracker.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DriversController : ControllerBase
{
    private readonly IMediator _mediator;
    public DriversController(IMediator mediator) => _mediator = mediator;

    [HttpPost]
    public async Task<IActionResult> CreateDriver([FromBody] CreateDriverCommand command)
    {
        var driverId = await _mediator.Send(command);
        return Ok(driverId);
    }
}