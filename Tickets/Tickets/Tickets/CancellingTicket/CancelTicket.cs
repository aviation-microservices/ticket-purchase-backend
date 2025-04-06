using Core.Marten.Commands;
using Core.Marten.Repository;
using MassTransit;

namespace Tickets.Tickets.CancellingTicket;

public record CancelTicket(Guid TicketId)
{
    public static CancelTicket Create(Guid ticketId) => new(ticketId);
}

public class HandleCancelTicket(IRepository<Ticket> ticketRepository)
    : ICommandHandler<CancelTicket>
{
    public Task Consume(ConsumeContext<CancelTicket> context) =>
        ticketRepository.GetAndUpdate(
            context.Message.TicketId,
            ticket => ticket.Cancel(context.Message.TicketId)
        );
}