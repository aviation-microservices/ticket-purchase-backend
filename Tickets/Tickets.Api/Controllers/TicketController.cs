using Core.Marten.Commands;
using Marten;
using Marten.Events;
using MassTransit;
using Microsoft.AspNetCore.Mvc;
using Tickets.Api.Requests;
using Tickets.Tickets;
using Tickets.Tickets.CancellingTicket;

namespace Tickets.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TicketController(ICommandBus commandBus, IQuerySession querySession) : ControllerBase
{
    [HttpGet("{id}")]
    public async Task<IActionResult> GetTicket(Guid id)
    {
        return Ok(await querySession.LoadAsync<Ticket>(id));
    }
    [HttpDelete("{id}")]
    public async Task<IActionResult> CancelTicket(Guid id)
    {
        await commandBus.Publish(
            Tickets.CancellingTicket.CancelTicket.Create(id)
        );
        return Ok();
    }

    [HttpPost("Create")]
    public async Task<IActionResult> CreateTicket(CreateTicketRequest request)
    {
        await commandBus.Publish(
            Tickets.CreatingTicket.CreateTicket.Create(
                Guid.NewGuid(),
                request.Status,
                request.FirstName,
                request.LastName,
                request.Seat,
                request.FlightId
            )
        );
        return Ok();
    }

    [HttpPost("Validate")]
    public async Task<IActionResult> ValidateTicket(ValidateTicketRequest request)
    {
        await commandBus.Publish(
            Tickets.ValidatingTicket.ValidateTicket.Create(
                querySession.Query<Ticket>().First(t => (t.FirstName == request.FirstName && t.LastName == request.LastName)).Id,
                request.Status,
                request.FirstName,
                request.LastName,
                request.Seat,
                request.FlightId
            )
        );
        return Ok();
    }
}
