namespace Reservations.Api.Requests
{
    public record AddPassengerRequest(
        string FirstName,
        string LastName,
        DateTime DateOfBirth,
        string Seat
    );
}
