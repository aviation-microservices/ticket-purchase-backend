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
    [HttpGet("{userId}")]
    public async Task<IActionResult> GetTickets(Guid userId)
    {   
        return Ok(await querySession.Query<Ticket>().Where(e => e.UserId == userId).ToListAsync());
    }

    [HttpGet("{userId}/{id}")]
    public async Task<IActionResult> GetTicket(Guid id)
    {
        return Ok(await querySession.LoadAsync<Ticket>(id));
    }

    [HttpGet("Validate/{id}")]
    public async Task<IActionResult> ValidateTicket(Guid ticketId)
    {
        await commandBus.Publish(
            Tickets.ValidatingTicket.ValidateTicket.Create(
                ticketId
            )
        );
        return Ok();
    }
}
