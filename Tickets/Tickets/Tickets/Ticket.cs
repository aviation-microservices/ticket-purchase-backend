using Core.Marten.Aggregate;
using OpenTelemetry.Trace;
using Tickets.Tickets.CreatingTicket;
using static Tickets.Tickets.TicketEvent;

namespace Tickets.Tickets;

public class Ticket
    : Aggregate<TicketEvent>
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public int Seat { get; set; } = 0;
    public string Status { get; set; } = string.Empty;
    public Guid FlightId { get; set; }
    public Guid OrderId { get; set; }
    public Guid UserId { get; set; }
    private Ticket(
        Guid ticketId,
        string firstName,
        string lastName,
        int seat,
        Guid flightId,
        Guid orderId,
        Guid userId) =>
        Enqueue(
            TicketCreated.Create(
                ticketId,
                firstName,
                lastName,
                seat,
                flightId,
                orderId,
                userId
            )
        );

    public Ticket() { }

    public static Ticket Register(
        Guid ticketId,
        string firstName,
        string lastName,
        int seat,
        Guid flightId,
        Guid orderId,
        Guid userId
    ) => new(ticketId, firstName, lastName, seat, flightId, orderId, userId);

    public void Validate(
        Guid ticketId
    ) =>
        Enqueue(
            TicketValidated.Create(
                ticketId
            )
        );

    public void Cancel(Guid ticketId) =>
        Enqueue(
            TicketCancelled.Create(ticketId)
        );

    public override void Apply(TicketEvent @event)
    {
        switch (@event)
        {
            case TicketCreated ticketCreated:
                Id = ticketCreated.TicketId;
                Status = "Created";
                FirstName = ticketCreated.FirstName;
                LastName = ticketCreated.LastName;
                Seat = ticketCreated.Seat;
                FlightId = ticketCreated.FlightId;
                OrderId = ticketCreated.OrderId;
                UserId = ticketCreated.UserId;
                break;
            case TicketValidated ticketValidated:
                Status = "Validated";
                break;
            case TicketCancelled:
                Status = "Cancelled";
                break;
        }
    }
}
