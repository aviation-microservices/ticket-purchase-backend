namespace Reservations.Api.Requests
{
    public record MakeReservationRequest(
        DateTime ReservationDate
        // context.Message.Flight,
        // context.Message.Passengers
    );
}
