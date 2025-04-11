
namespace Reservations.Passengers
{
    public abstract record PassengerEvent
    {
        public record PassengerAdded(
        Guid PassengerId,
        string FirstName,
        string LastName,
        DateTime DateOfBirth,
        string Seat
        ) : PassengerEvent
        {
            public static PassengerAdded Create(
                Guid passengerId,
                string firstName,
                string lastName,
                DateTime dateOfBirth,
                string seat) =>
                new(
                    passengerId,
                    firstName, 
                    lastName, 
                    dateOfBirth, 
                    seat
                );
        }

        public record PassengerRemoved(
        Guid PassengerId
        ) : PassengerEvent
        {
            public static PassengerRemoved Create(Guid passengerId) =>
                new(passengerId);
        }

    }
}
