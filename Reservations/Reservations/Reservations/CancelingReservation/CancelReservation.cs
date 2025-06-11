using Core.Marten.Commands;
using Core.Marten.Repository;
using MassTransit;
using Reservations.Reservations.FinalizingReservation;

namespace Reservations.Reservations.CancelingReservation;

public record CancelReservation(Guid ReservationId)
{
    public static CancelReservation Create(Guid reservationId) => new(reservationId);
}


public class HandleCancelReservation(IRepository<Reservation> reservationRepository) : ICommandHandler<CancelReservation>
{
    public async Task Consume(ConsumeContext<CancelReservation> context)
    {
        await reservationRepository.GetAndUpdate(
            context.Message.ReservationId,
            reservation => reservation.Cancel(context.Message.ReservationId)
        );
    }
}