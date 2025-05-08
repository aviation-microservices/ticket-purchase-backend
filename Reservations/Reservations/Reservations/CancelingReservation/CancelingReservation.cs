using Core.Marten.Commands;
using Core.Marten.Repository;
using MassTransit;
using Reservations.Reservations.FinalizingReservation;

namespace Reservations.Reservations.CancelingReservation;

public record CancelingReservation(Guid ReservationId)
{
    public static CancelingReservation Create(Guid reservationId) => new(reservationId);
}


public class CancelingReservationHandler(IRepository<Reservation> reservationRepository) : ICommandHandler<CancelingReservation>
{
    public async Task Consume(ConsumeContext<CancelingReservation> context)
    {
        await reservationRepository.GetAndUpdate(
            context.Message.ReservationId,
            reservation => reservation.Cancel(context.Message.ReservationId)
        );
    }
}