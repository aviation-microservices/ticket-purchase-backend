using JasperFx.Core.Reflection;

namespace Reservations.Reservations
{
    public abstract record ReservationEvent
    {
        public record ReservationMade(
            Guid ReservationId,
            DateTime ReservationDate,
            // flight
            List<Guid> passengerIds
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

        public record ReservationPaid(
            Guid ReservationId,
            bool IsPaid
            ) : ReservationEvent
        {
            public static ReservationPaid Create(
                Guid reservationId,
                bool isPaid
                ) =>
                new(
                    reservationId,
                    isPaid
                );
        }
    }
}
