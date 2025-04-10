using Core.Marten.Aggregate;
using Marten.Schema;
using OpenTelemetry.Trace;
using Reservations.Reservations.MakingReservation;
using static Reservations.Reservations.ReservationEvent;

namespace Reservations.Reservations
{
    public class Reservation : Aggregate<ReservationEvent>
    {
        public DateTime ReservationDate { get; set; } = DateTime.Now;
        public bool IsPaid { get; set; } = false;
        // flight
        // passengers

        private Reservation(Guid reservationId, DateTime reservationDate /* flight, passengers */)
        {
            Enqueue(
                ReservationMade.Create(
                    reservationId,
                    reservationDate
                // flight
                // passengers
                )
            );
        }

        public Reservation() { }

        public static Reservation Make(
            Guid reservationId,
            DateTime reservationDate
            /* flight, passengers */
            ) => new(reservationId, reservationDate /* flight, passengers */);

        public void Pay(Guid reservationId) =>
        Enqueue(
            ReservationPaid.Create(reservationId, true)
        );

        public override void Apply(ReservationEvent @event)
        {
            switch (@event)
            {
                case ReservationMade reservationMade:
                    Id = reservationMade.ReservationId;
                    ReservationDate = reservationMade.ReservationDate;
                    /* flight, passengers */
                    break;
                case ReservationPaid reservationPaid:
                    IsPaid = true;
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(@event));
            }
        }
    }
}
