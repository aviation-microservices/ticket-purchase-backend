using Core.Marten.Commands;
using Core.Marten.Repository;
using MassTransit;

namespace Tickets.Tickets.ValidatingTicket;

public record ValidateTicket(
    Guid TicketId
)
{
    public static ValidateTicket Create(
        Guid ticketId) =>
        new(
            ticketId
        );
}

public class HandleValidateTicket(IRepository<Ticket> ticketRepository)
    : ICommandHandler<ValidateTicket>
{
    public Task Consume(ConsumeContext<ValidateTicket> context) =>
        ticketRepository.GetAndUpdate(
            context.Message.TicketId,
            ticket => ticket.Validate(
                context.Message.TicketId
            )
        );
}
