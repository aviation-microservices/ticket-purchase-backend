using Core.Marten.Commands;
using Core.Marten.Repository;
using MassTransit;

namespace Tickets.CreateTicket;

public record CreateTicket(
    Guid TicketId,
    string TicketStatus,
    string FirstName,
    string LastName,
    int SeatNumber
)
{
    public static CreateTicket Create(
        Guid ticketId,
        string ticketStatus,
        string firstName,
        string lastName,
        int seatNumber) =>
        new(
            ticketId,
            ticketStatus,
            firstName,
            lastName,
            seatNumber
        );
}

public class HandleCreateTicket(IRepository<Ticket> ticketRepository)
    : ICommandHandler<CreateTicket>
{
    public Task Consume(ConsumeContext<CreateTicket> context)
    {
        Console.WriteLine("test");
        return ticketRepository.Add(
            context.Message.TicketId,
            Ticket.Create(
                context.Message.TicketId,
                context.Message.TicketStatus,
                context.Message.FirstName,
                context.Message.LastName,
                context.Message.SeatNumber
            )
        );
    }
}
