using Core.Marten.Commands;
using Core.Marten.Repository;
using MassTransit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Reservations.Passengers.RemovingPassenger
{
    public record RemovePassenger(Guid PassengerId)
    {
        public static RemovePassenger Create(Guid PassengerId) => new(PassengerId);
    }

    public class HandleRemovePassenger(IRepository<Passenger> passengerRepository)
        : ICommandHandler<RemovePassenger>
    {
        public Task Consume(ConsumeContext<RemovePassenger> context) =>
            passengerRepository.GetAndUpdate(
                context.Message.PassengerId,
                passenger => passenger.Remove(context.Message.PassengerId)
            );
    }
}
