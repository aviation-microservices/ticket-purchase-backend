using Core.Marten.Commands;
using Core.Marten.Repository;
using MassTransit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Reservations.Reservations.PayingForReservation
{
    public record PayForReservation(Guid ReservationId)
    {
        public static PayForReservation Create(Guid ReservationId) => new(ReservationId);
    }

    public class HandlePayForReservation(IRepository<Reservation> reservationRepository) : ICommandHandler<PayForReservation>
    {
        public Task Consume(ConsumeContext<PayForReservation> context) =>
            reservationRepository.GetAndUpdate(
                context.Message.ReservationId,
                reservation => reservation.Pay(context.Message.ReservationId)
            );
    }
}
