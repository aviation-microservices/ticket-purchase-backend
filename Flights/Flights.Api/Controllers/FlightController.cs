using Core.Marten.Commands;
using Marten;
using MassTransit;
using Microsoft.AspNetCore.Mvc;
using Flights.Api.Requests;
using Flights.Flights;
using Marten.Linq;

namespace Flights.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class FlightController(ICommandBus commandBus, IQuerySession querySession) : ControllerBase
{
    [HttpGet("{id}")]
    public async Task<IActionResult> GetFlight(Guid id)
    {
        return Ok(await querySession.LoadAsync<Flight>(id));
    }

    [HttpGet]
    public async Task<IActionResult> GetFlights(
        string? from,
        string? to,
        DateTime? departureDate,
        DateTime? arrivalDate
        )
    {
        IQueryable<Flight> query = querySession.Query<Flight>();
        if(from != null)
            query = query.Where(x => x.DepartureAirport.Contains(from));
        if (to != null)
            query = query.Where(x => x.ArrivalAirport.Contains(to));
        if (arrivalDate != null)
            query = query.Where(x => arrivalDate.Value <= x.ArrivalDate && x.ArrivalDate <= arrivalDate.Value.AddDays(1));
        if (departureDate != null)
            query = query.Where(x => departureDate.Value <= x.DepartureDate && x.DepartureDate <= departureDate.Value.AddDays(1));
        
        return Ok(await query.ToListAsync());
    }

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
                request.Passengers,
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