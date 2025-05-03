using Core.Marten.Commands;
using Core.Marten.Repository;
using MassTransit;
using Reservations.Reservations.Passengers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Reservations.Reservations.RemovingPassenger
{
    public record RemovePassenger(Guid PassengerId, Guid ReservationId)
    {
        public static RemovePassenger Create(Guid passengerId, Guid reservationId) => new(passengerId, reservationId);
    }

    public class HandleRemovePassenger(IRepository<Reservation> reservationRepository)
        : ICommandHandler<RemovePassenger>
    {
        public Task Consume(ConsumeContext<RemovePassenger> context) =>
            reservationRepository.GetAndUpdate(
                context.Message.ReservationId,
                reservation => reservation.RemovePassenger(
                    context.Message.PassengerId,
                    context.Message.ReservationId
                )
            );
    }
}
