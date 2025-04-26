using Core.Marten.Commands;
using Core.Marten.Repository;
using MassTransit;

namespace Reservations.Passengers.AddingPassenger
{
    public record AddPassenger(
        Guid PassengerId,
        string FirstName,
        string LastName,
        DateTime DateOfBirth,
        string Seat
    )
    {
        public static AddPassenger Create(
            Guid passengerId,
            string firstName,
            string lastName,
            DateTime dateOfBirth,
            string seat) =>
            new(
                passengerId,
                firstName, 
                lastName, 
                dateOfBirth,
                seat
            );
    }

    public class HandleAddPassenger(IRepository<Passenger> passengerRepository)
        : ICommandHandler<AddPassenger>
    {
        public Task Consume(ConsumeContext<AddPassenger> context)
        {
            return passengerRepository.Add(
                context.Message.PassengerId,
                Passenger.Add(
                    context.Message.PassengerId,
                    context.Message.FirstName,
                    context.Message.LastName,
                    context.Message.DateOfBirth,
                    context.Message.Seat
                )
            );
        }
    }
}
