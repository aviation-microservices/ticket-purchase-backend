using Core.Marten.Commands;
using Marten;
using MassTransit;
using Microsoft.AspNetCore.Mvc;
using Flights.Api.Requests;

namespace Flights.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AirplaneController(ICommandBus commandBus, IQuerySession querySession) : ControllerBase
{
    [HttpPost("AddAirplane")]
    public async Task<IActionResult> AddAirplane(AddAirplaneRequest request)
    {
        await commandBus.Publish(
            Airplanes.AddingAirplane.AddAirplane.Create(
                Guid.NewGuid(),
                request.NumberOfSeats
            )
        );
        return Ok();
    }

    [HttpDelete("RemoveAirplane/{airplaneId}")]
    public async Task<IActionResult> RemoveAirplane(Guid airplaneId)
    {
        await commandBus.Publish(
            Airplanes.RemovingAirplane.RemoveAirplane.Create(airplaneId)
        );
        return Ok();
    }
}