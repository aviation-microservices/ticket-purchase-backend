using System.Linq;
using System.Xml.Linq;
using Core.Marten.Aggregate;
using Marten.Schema;
using OpenTelemetry.Trace;
using Reservations.Reservations.MakingReservation;
using Reservations.Reservations.Passengers;
using static Reservations.Reservations.ReservationEvent;

namespace Reservations.Reservations
{
    public class Reservation : Aggregate<ReservationEvent>
    {
        public DateTime ReservationDate { get; set; } = DateTime.Now;
        public bool IsConfirmed { get; set; } = false;
        public bool IsCanceled { get; set; } = false;
        public Guid UserId { get; set; } = Guid.Empty;
        public Guid FlightId { get; set; } = Guid.Empty;
        public List<Passenger> Passengers { get; set; } = new();

        private Reservation(
            Guid reservationId,
            DateTime reservationDate,
            Guid userId, 
            Guid flightId)
        {
            Enqueue(
                ReservationMade.Create(
                    reservationId,
                    reservationDate,
                    userId,
                    flightId
                )
            );
        }

        public Reservation() { }

        public static Reservation Make(
            Guid reservationId,
            DateTime reservationDate,
            Guid userId,
            Guid flightId
            ) => new(reservationId, reservationDate, userId, flightId);

        public void AddPassenger(
            Guid passengerId,
            Guid reservationId,
            string firstName,
            string lastName,
            DateTime dateOfBirth,
            string seat)
        {
            
            Enqueue(
                PassengerAdded.Create(
                    passengerId,
                    reservationId,
                    firstName,
                    lastName,
                    dateOfBirth,
                    seat
                )
            );
        }

        public void RemovePassenger(Guid passengerId, Guid reservationId) =>
            Enqueue(
                PassengerRemoved.Create(passengerId, reservationId)
            );

        public void Finalize(Guid reservationId) =>
        Enqueue(
            ReservationFinalized.Create(reservationId, true)
        );

        public void Cancel(Guid reservationId) =>
            Enqueue(
                ReservationCanceled.Create(reservationId)
            );

        public override void Apply(ReservationEvent @event)
        {
            switch (@event)
            {
                case ReservationMade reservationMade:
                    Id = reservationMade.ReservationId;
                    ReservationDate = reservationMade.ReservationDate;
                    FlightId = reservationMade.FlightId;
                    UserId = reservationMade.UserId;
                    break;
                case PassengerAdded passengerAdded:
                    Passengers.Add(
                        Passenger.Add(
                            passengerAdded.PassengerId,
                            passengerAdded.FirstName,
                            passengerAdded.LastName,
                            passengerAdded.DateOfBirth,
                            passengerAdded.Seat
                        )
                    );
                    break;
                case PassengerRemoved passengerRemoved:
                    Passengers.Remove(
                        Passengers.First(x => x.Id == passengerRemoved.PassengerId)
                        );
                    break;
                case ReservationFinalized:
                    IsConfirmed = true;
                    break;
                case ReservationCanceled:
                    IsCanceled = true;
                    break;
            }
        }
    }
}
