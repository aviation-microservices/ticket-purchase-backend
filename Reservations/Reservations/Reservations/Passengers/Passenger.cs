using Core.Marten.Aggregate;

namespace Reservations.Reservations.Passengers
{
    public class Passenger
    {

        public Guid Id { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public DateTime DateOfBirth { get; set; } = DateTime.Now;
        public string Seat { get; set; } = string.Empty;

        private Passenger(
            Guid passengerId,
            string firstName,
            string lastName,
            DateTime dateOfBirth,
            string seat)
        {
            Id = passengerId;
            FirstName = firstName;
            LastName = lastName;
            DateOfBirth = dateOfBirth;
            Seat = seat;
        }

        public Passenger() { }

        public static Passenger Add(
            Guid passengerId,
            string firstName,
            string lastName,
            DateTime dateOfBirth,
            string seat
        ) => new(passengerId, firstName, lastName, dateOfBirth, seat);
    }
}
