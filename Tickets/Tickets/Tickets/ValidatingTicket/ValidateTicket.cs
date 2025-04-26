using Core.Marten.Commands;
using Core.Marten.Repository;
using MassTransit;
using Tickets.Flights;

namespace Tickets.Tickets.ValidatingTicket;

public record ValidateTicket(
    Guid TicketId,
    string status,
    string FirstName,
    string LastName,
    int seat,
    Guid flightId
)
{
    public static ValidateTicket Create(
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

public class HandleValidateTicket(IRepository<Ticket> ticketRepository)
    : ICommandHandler<ValidateTicket>
{
    public Task Consume(ConsumeContext<ValidateTicket> context) =>
        ticketRepository.GetAndUpdate(
            context.Message.TicketId,
            ticket => ticket.Validate(
                context.Message.TicketId,
                context.Message.status,
                context.Message.FirstName,
                context.Message.LastName,
                context.Message.seat,
                context.Message.flightId
            )
        );
}
