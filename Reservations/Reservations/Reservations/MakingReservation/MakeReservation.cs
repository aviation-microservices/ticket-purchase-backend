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
        Guid UserId,
        Guid FlightId
        )
    {
        public static MakeReservation Create(
            Guid reservationId,
            DateTime reservationDate,
            Guid userId,
            Guid flightId
            ) =>
            new(
                reservationId,
                reservationDate,
                userId,
                flightId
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
                context.Message.UserId,
                context.Message.FlightId
            )
        );

    }
}
