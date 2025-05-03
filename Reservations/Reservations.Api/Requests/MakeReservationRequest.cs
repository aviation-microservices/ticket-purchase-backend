namespace Reservations.Api.Requests
{
    public record MakeReservationRequest(
        DateTime ReservationDate,
        Guid UserId,
        Guid FlightId
    );
}
