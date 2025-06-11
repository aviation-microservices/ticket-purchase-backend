
namespace Tickets.Tickets;

public abstract record TicketEvent
{
    public record TicketCreated(
        Guid TicketId,
        string FirstName,
        string LastName,
        int Seat,
        Guid FlightId,
        Guid OrderId,
        Guid UserId
    ) :TicketEvent
    {
        public static TicketCreated Create(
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

    public record TicketValidated(Guid TicketId) : TicketEvent
    {
        public static TicketValidated Create(Guid ticketId) =>
            new(
                ticketId
            );
    }

    public record TicketCancelled(
        Guid TicketId
    ) : TicketEvent
    {
        public static TicketCancelled Create(Guid ticketId) =>
            new(ticketId);
    }
}