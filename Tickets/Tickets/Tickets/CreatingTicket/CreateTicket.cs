using Core.Marten.Commands;
using Core.Marten.Repository;
using MassTransit;
using Tickets.Flights;

namespace Tickets.Tickets.CreatingTicket;

public record CreateTicket(
    Guid TicketId,
    string status,
    string FirstName,
    string LastName,
    int seat,
    Guid flightId
)
{
    public static CreateTicket Create(
        Guid ticketId,
        string status,
        string firstName,
        string lastName,
        int seat,
        Guid flightId) =>
        new(
            ticketId,
            status,
            firstName,
            lastName,
            seat,
            flightId
        );
}

public class HandleCreateTicket(IRepository<Ticket> ticketRepository)
    : ICommandHandler<CreateTicket>
{
    public Task Consume(ConsumeContext<CreateTicket> context)
    {
        return ticketRepository.Add(
            context.Message.TicketId,
            Ticket.Register(
                context.Message.TicketId,
                context.Message.status,
                context.Message.FirstName,
                context.Message.LastName,
                context.Message.seat,
                context.Message.flightId
            )
        );
    }
}