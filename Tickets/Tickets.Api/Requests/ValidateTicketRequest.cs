namespace Tickets.Api.Requests;

public record ValidateTicketRequest(
    Guid TicketId,
    string Status,
    string FirstName,
    string LastName,
    int Seat,
    Guid FlightId
);
