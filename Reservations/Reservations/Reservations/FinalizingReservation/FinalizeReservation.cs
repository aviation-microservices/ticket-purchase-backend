using Core.Marten.Commands;
using Core.Marten.Repository;
using MassTransit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Reservations.Reservations.FinalizingReservation
{
    public record FinalizeReservation(Guid ReservationId)
    {
        public static FinalizeReservation Create(Guid ReservationId) => new(ReservationId);
    }

    public class HandlePayForReservation(IRepository<Reservation> reservationRepository) : ICommandHandler<FinalizeReservation>
    {
        public async Task Consume(ConsumeContext<FinalizeReservation> context)
        {
            await reservationRepository.GetAndUpdate(
                context.Message.ReservationId,
                reservation => reservation.Finalize(context.Message.ReservationId)
            );
        }
    }
}
