using Core.Marten.Commands;
using Marten;
using MassTransit;
using Microsoft.AspNetCore.Mvc;
using Flights.Api.Requests;

namespace Flights.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class FlightController(ICommandBus commandBus, IQuerySession querySession) : ControllerBase
{
    [HttpPost("AddFlight")]
    public async Task<IActionResult> AddFlight(AddFlightRequest request)
    {
        await commandBus.Publish(
            Flights.AddingFlight.AddFlight.Create(
                Guid.NewGuid(),
                request.DepartureDate,
                request.ArrivalDate,
                request.DepartureAirport,
                request.ArrivalAirport,
                request.AdultPrice,
                request.ChildPrice,
                request.AvailableSeats,
                request.Airplane
            )
        );
        return Ok();
    }

    [HttpDelete("RemoveFlight/{flightId}")]
    public async Task<IActionResult> RemoveFlight(Guid flightId)
    {
        await commandBus.Publish(
            Flights.RemovingFlight.RemoveFlight.Create(flightId)
        );
        return Ok();
    }
}