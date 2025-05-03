using Core.Marten.Commands;
using Core.Marten.Repository;
using MassTransit;
using Reservations.Reservations.Passengers;

namespace Reservations.Reservations.AddingPassenger
{
    public record AddPassenger(
        Guid PassengerId,
        Guid ReservationId,
        string FirstName,
        string LastName,
        DateTime DateOfBirth,
        string Seat
    )
    {
        public static AddPassenger Create(
            Guid passengerId,
            Guid reservationId,
            string firstName,
            string lastName,
            DateTime dateOfBirth,
            string seat) =>
            new(
                passengerId,
                reservationId,
                firstName,
                lastName,
                dateOfBirth,
                seat
            );
    }

    public class HandleAddPassenger(IRepository<Reservation> reservationRepository)
        : ICommandHandler<AddPassenger>
    {
        public Task Consume(ConsumeContext<AddPassenger> context)
        {
            return reservationRepository.GetAndUpdate(
                context.Message.ReservationId,
                reservation => reservation.AddPassenger(
                    context.Message.PassengerId,
                    context.Message.ReservationId,
                    context.Message.FirstName,
                    context.Message.LastName,
                    context.Message.DateOfBirth,
                    context.Message.Seat
                )
            );
        }
    }
}
