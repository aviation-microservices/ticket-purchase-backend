using JasperFx.Core.Reflection;

namespace Reservations.Reservations
{
    public abstract record ReservationEvent
    {
        public record ReservationMade(
            Guid reservationId,
            DateTime reservationDate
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
    }
}
