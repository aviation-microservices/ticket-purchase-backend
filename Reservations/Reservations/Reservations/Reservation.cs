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
        public List<Guid> PassengerIds { get; set; } = new();

        private Reservation(Guid reservationId, DateTime reservationDate, /* flight */ List<Guid> passengerIds)
        {
            Enqueue(
                ReservationMade.Create(
                    reservationId,
                    reservationDate,
                    passengerIds
                // flight
                )
            );
        }

        public Reservation() { }

        public static Reservation Make(
            Guid reservationId,
            DateTime reservationDate,
            List<Guid> passengerIds
            /* flight */
            ) => new(reservationId, reservationDate /* flight */, passengerIds);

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
                    PassengerIds = reservationMade.passengerIds;
                    /* flight */
                    break;
                case ReservationPaid:
                    IsPaid = true;
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(@event));
            }
        }
    }
}
