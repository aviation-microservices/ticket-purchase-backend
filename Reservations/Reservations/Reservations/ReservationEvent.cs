using JasperFx.Core.Reflection;

namespace Reservations.Reservations
{
    public abstract record ReservationEvent
    {
        public record ReservationMade(
            Guid ReservationId,
            DateTime ReservationDate,
            // flight
            List<Guid> PassengerIds
        ) : ReservationEvent
        {
            public static ReservationMade Create(
                Guid reservationId,
                DateTime reservationDate,
                // flight
                List<Guid> passengerIds
                ) =>
                new(
                    reservationId,
                    reservationDate,
                    // flight
                    passengerIds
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
    }
}
