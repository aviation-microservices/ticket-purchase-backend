using Core.Marten.Commands;
using Marten;
using Marten.Events;
using MassTransit;
using Microsoft.AspNetCore.Mvc;
using Flights.Api.Requests;
using Flights.Airplanes;
using Flights.Airplanes.AddingAirplane;

namespace Users.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AirplaneController(ICommandBus commandBus, IQuerySession querySession) : ControllerBase
{
    [HttpPost("AddAirplane")]
    public async Task<IActionResult> AddAirplane(AddAirplaneRequest request)
    {
        await commandBus.Publish(
            Flights.Airplanes.AddingAirplane.AddAirplane.Create(
                Guid.NewGuid(),
                request.NumberOfSeats
            )
        );
        return Ok();
    }
}
