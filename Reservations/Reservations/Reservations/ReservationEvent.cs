using JasperFx.Core.Reflection;

namespace Reservations.Reservations
{
    public abstract record ReservationEvent
    {
        public record ReservationMade(
            Guid ReservationId,
            DateTime ReservationDate
            // flight
            // passengers
        ) : ReservationEvent
        {
            public static ReservationMade Create(
                Guid reservationId,
                DateTime reservationDate
                // flight
                // passengers
                ) =>
                new(
                    reservationId,
                    reservationDate
                    // flight
                    // passengers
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
