using Core.Marten.Commands;
using Core.Marten.Repository;
using MassTransit;

namespace Tickets.Tickets.CreatingTicket;

public record CreateTicket(
    Guid TicketId,
    string FirstName,
    string LastName,
    int Seat,
    Guid FlightId,
    Guid OrderId,
    Guid UserId
)
{
    public static CreateTicket Create(
        Guid ticketId,
        string firstName,
        string lastName,
        int seat,
        Guid flightId,
        Guid orderId,
        Guid userId) =>
        new(
            ticketId,
            firstName,
            lastName,
            seat,
            flightId,
            orderId,
            userId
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
                context.Message.FirstName,
                context.Message.LastName,
                context.Message.Seat,
                context.Message.FlightId,
                context.Message.OrderId,
                context.Message.UserId
            )
        );
    }
}