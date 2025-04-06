using Core.Marten.Commands;
using Core.Marten.Repository;
using MassTransit;

namespace Tickets.RemoveTicket;

public record RemoveTicket(Guid TicketId)
{
    public static RemoveTicket Create(Guid ticketId) => new(ticketId);
}

public class HandleRemoveTicket(IRepository<Ticket> ticketRepository)
    : ICommandHandler<RemoveTicket>
{
    public Task Consume(ConsumeContext<RemoveTicket> context) =>
        ticketRepository.GetAndUpdate(
            context.Message.TicketId,
            ticket => ticket.Remove(context.Message.TicketId)
        );
}