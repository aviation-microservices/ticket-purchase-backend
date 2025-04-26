using Core.Marten.Aggregate;
using static Reservations.Passengers.PassengerEvent;

namespace Reservations.Passengers
{
    public class Passenger : Aggregate<PassengerEvent>
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public DateTime DateOfBirth { get; set; } = DateTime.Now;
        public string Seat { get; set; } = string.Empty;

        private Passenger(Guid passengerId, string firstName, string lastName, DateTime dateOfBirth, string seat) =>
            Enqueue(
                PassengerAdded.Create(
                    passengerId,
                    firstName,
                    lastName,
                    dateOfBirth,
                    seat
                )
            );

        public Passenger() { }

        public static Passenger Add(
            Guid passengerId,
            string firstName,
            string lastName,
            DateTime dateOfBirth,
            string seat
        ) => new(passengerId, firstName, lastName, dateOfBirth, seat);

        public void Remove(Guid passengerId) =>
        Enqueue(
            PassengerRemoved.Create(passengerId)
        );

        public override void Apply(PassengerEvent @event)
        {
            switch (@event)
            {
                case PassengerAdded passengerAdded:
                    Id = passengerAdded.PassengerId;
                    FirstName = passengerAdded.FirstName;
                    LastName = passengerAdded.LastName;
                    DateOfBirth = passengerAdded.DateOfBirth;
                    Seat = passengerAdded.Seat;
                    break;
                case PassengerRemoved:
                    IsDeleted = true;
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(@event));
            }
        }
    }
}
