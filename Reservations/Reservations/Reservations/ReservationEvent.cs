using JasperFx.Core.Reflection;

namespace Reservations.Reservations
{
    public abstract record ReservationEvent
    {
        public record ReservationMade(
            Guid ReservationId,
            DateTime ReservationDate,
            Guid UserId,
            Guid FlightId
        ) : ReservationEvent
        {
            public static ReservationMade Create(
                Guid reservationId,
                DateTime reservationDate,
                Guid userId,
                Guid flightId
                ) =>
                new(
                    reservationId,
                    reservationDate,
                    userId,
                    flightId
                );
        }

        public record ReservationFinalized(
            Guid ReservationId,
            bool IsConfirmed
            ) : ReservationEvent
        {
            public static ReservationFinalized Create(
                Guid reservationId,
                bool isConfirmed
                ) =>
                new(
                    reservationId,
                    isConfirmed
                );
        }

        public record PassengerAdded(
            Guid PassengerId,
            Guid ReservationId,
            string FirstName,
            string LastName,
            DateTime DateOfBirth,
            string Seat
        ) : ReservationEvent
        {
            public static PassengerAdded Create(
                Guid passengerId,
                Guid reservationId,
                string firstName,
                string lastName,
                DateTime dateOfBirth,
                string seat) =>
                new(
                    passengerId,
                    reservationId,
                    firstName,
                    lastName,
                    dateOfBirth,
                    seat
                );
        }

        public record PassengerRemoved(
            Guid PassengerId,
            Guid ReservationId
        ) : ReservationEvent
        {
            public static PassengerRemoved Create(Guid passengerId, Guid reservationId) =>
                new(passengerId, reservationId);
        }

        public record ReservationCanceled(
            Guid ReservationId
        ) : ReservationEvent
        {
            public static ReservationCanceled Create(Guid reservationId) =>
                new(reservationId);
        }
    }
}
