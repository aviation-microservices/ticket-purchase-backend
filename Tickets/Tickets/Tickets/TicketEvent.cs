using Tickets.Flights;

namespace Tickets.Tickets;

public abstract record TicketEvent
{
    public record TicketCreated(
        Guid TicketId,
        string status,
        string FirstName,
        string LastName,
        int seat,
        Guid flightId
    ) :TicketEvent
    {
        public static TicketCreated Create(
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

    public record TicketValidated(
        Guid TicketId,
        string status,
        string FirstName,
        string LastName,
        int seat,
        Guid flightId
    ) : TicketEvent
    {
        public static TicketValidated Create(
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

    public record TicketCancelled(
        Guid TicketId
    ) : TicketEvent
    {
        public static TicketCancelled Create(Guid ticketId) =>
            new(ticketId);
    }
}