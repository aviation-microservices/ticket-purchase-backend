namespace Tickets.Tickets;

public abstract record TicketEvent
{
    public record TicketCreated(
        Guid TicketId,
        string status,
        string FirstName,
        string LastName,
        int seat
    ) :TicketEvent
    {
        public static TicketCreated Create(
            Guid ticketId,
            string status,
            string firstName,
            string lastName,
            int seat) =>
            new(
                ticketId,
                status,
                firstName,
                lastName,
                seat
            );
    }

    public record TicketValidated(
        Guid TicketId,
        string status,
        string FirstName,
        string LastName,
        int seat
    ) : TicketEvent
    {
        public static TicketValidated Create(
            Guid ticketId,
            string status,
            string firstName,
            string lastName,
            int seat) =>
            new(
                ticketId,
                status,
                firstName,
                lastName,
                seat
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