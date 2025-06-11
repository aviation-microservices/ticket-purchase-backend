using Core.Marten.Commands;
using Flights.Api.Functions;
using Marten;
using MassTransit;
using Microsoft.AspNetCore.Mvc;
using Flights.Api.Requests;
using Flights.Flights;
using Marten.Linq;
using Marten.Pagination;

namespace Flights.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class FlightController(ICommandBus commandBus, IQuerySession querySession) : ControllerBase
{

    [HttpGet("{id}")]
    public async Task<IActionResult> GetFlight(Guid id)
    {
        try
        {
            var flight = await querySession.LoadAsync<Flight>(id);
            return Ok(flight);
        }
        catch (Exception e)
        {
            return NotFound($"Flight {id} not found");
        }
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> PutFlight(Guid id,EditFlightRequest request)
    {
        await commandBus.Publish(
            Flights.EditingFlight.EditFlight.Create(
                id,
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

    [HttpGet]
    public async Task<IActionResult> GetFlights(
        string? from,
        string? to,
        DateTime? departureDate,
        DateTime? arrivalDate,
        int page = 1,
        int pageSize = 10
    ) => Ok(new
    {
        currentPage = page,
        maxPage = Math.Ceiling(querySession.Query<Flight>().Count(s => !string.IsNullOrEmpty(s.DepartureAirport)) / (float)pageSize),
        flights = await querySession
            .Query<Flight>()
            .QueryGetFilter(new Dictionary<string, object?>
            {
                { "from", from },
                { "to", to },
                { "departureDate", departureDate },
                { "arrivalDate", arrivalDate }
            })
            .ToPagedListAsync(page, pageSize)
    });

    [HttpPost("AddFlight")]
    public async Task<IActionResult> AddFlight(AddFlightRequest request)
    {
        var id = Guid.NewGuid();
        await commandBus.Publish(
            Flights.AddingFlight.AddFlight.Create(
                id,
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
        return Ok(id);
    }

    [HttpDelete("RemoveFlight/{flightId}")]
    public async Task<IActionResult> RemoveFlight(Guid flightId)
    {
        await commandBus.Publish(
            Flights.RemovingFlight.RemoveFlight.Create(flightId)
        );
        return Ok();
    }

    // [HttpGet("ReserveSeat/{flightId}")]
    // public async Task<IActionResult> Test1Flight(Guid flightId)
    // {
    //     await commandBus.Publish(
    //         Flights.ReservingSeat.ReserveSeat.Create(flightId)
    //     );
    //     return Ok();
    // }
    //
    // [HttpGet("UnreserveSeat/{flightId}")]
    // public async Task<IActionResult> Test2Flight(Guid flightId)
    // {
    //     await commandBus.Publish(
    //         Flights.UnreservingSeat.UnreserveSeat.Create(flightId)
    //     );
    //     return Ok();
    // }
}