namespace Tickets.Api.Requests;

public record CreateTicketRequest(
    Guid TicketId,
    string Status,
    string FirstName,
    string LastName,
    int Seat,
    Guid FlightId
);
