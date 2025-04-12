using Core.Marten.Commands;
using Core.Marten.Repository;
using MassTransit;
using Reservations.Reservations;
using Reservations.Reservations.MakingReservation;

namespace Reservations.Reservations.MakingReservation
{
    public record MakeReservation(
        Guid ReservationId,
        DateTime ReservationDate,
        // flight
        List<Guid> PassengerIds
        )
    {
        public static MakeReservation Create(
            Guid ReservationId,
            DateTime ReservationDate,
            // flight
            List<Guid> PassengerIds
            ) =>
            new(
                ReservationId,
                ReservationDate,
                PassengerIds
            );
    }
}

public class HandleMakeReservation(IRepository<Reservation> reservationRepository) : ICommandHandler<MakeReservation>
{
    public Task Consume(ConsumeContext<MakeReservation> context)
    {
        return reservationRepository.Add(
            context.Message.ReservationId,
            Reservation.Make(
                context.Message.ReservationId,
                context.Message.ReservationDate,
                // context.Message.Flight,
                context.Message.PassengerIds
            )
        );

    }
}
