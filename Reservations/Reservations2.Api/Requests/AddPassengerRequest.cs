namespace Reservations.Api.Requests
{
    public record AddPassengerRequest(
        Guid ReservationId,
        string FirstName,
        string LastName,
        DateTime DateOfBirth,
        string Seat
    );
}
