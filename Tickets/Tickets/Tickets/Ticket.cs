using Core.Marten.Aggregate;
using OpenTelemetry.Trace;
using Tickets.Tickets.CreatingTicket;
using static Tickets.Tickets.TicketEvent;
using Tickets.Flights;

namespace Tickets.Tickets;

public class Ticket
    : Aggregate<TicketEvent>
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string status { get; set; } = string.Empty;
    public int seat { get; set; } = 0;
    public Guid flightId;
    private Ticket(
        Guid ticketId,
        string status,
        string firstName,
        string lastName,
        int seat,
        Guid flightId) =>
        Enqueue(
            TicketCreated.Create(
                ticketId,
                status,
                firstName,
                lastName,
                seat,
                flightId
            )
        );

    public Ticket() { }

    public static Ticket Register(
        Guid ticketId,
        string status,
        string firstName,
        string lastName,
        int seat,
        Guid flightId
    ) => new(ticketId, status, firstName, lastName, seat,flightId);

    public void Validate(
        Guid ticketId,
        string status,
        string firstName,
        string lastName,
        int seat,
        Guid flightId
    ) =>
        Enqueue(
            TicketValidated.Create(
                ticketId,
                status,
                firstName,
                lastName,
                seat,
                flightId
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
                status = ticketCreated.status;
                FirstName = ticketCreated.FirstName;
                LastName = ticketCreated.LastName;
                seat = ticketCreated.seat;
                break;
            case TicketValidated ticketValidated:
                Id = ticketValidated.TicketId;
                status = ticketValidated.status;
                FirstName = ticketValidated.FirstName;
                LastName = ticketValidated.LastName;
                seat = ticketValidated.seat;
                break;
            case TicketCancelled:
                status = "Cancelled";
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(@event), @event, null);
        }
    }
}
