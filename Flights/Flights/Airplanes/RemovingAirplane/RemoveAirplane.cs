using Core.Marten.Commands;
using Core.Marten.Repository;
using MassTransit;

namespace Flights.Airplanes.RemovingAirplane;

public record RemoveAirplane(Guid AirplaneId)
{
    public static RemoveAirplane Create(Guid airplaneId) => new(airplaneId);
}

public class HandleRemoveAirplane(IRepository<Airplane> airplaneRepository)
    : ICommandHandler<RemoveAirplane>
{
    public Task Consume(ConsumeContext<RemoveAirplane> context)
    {
        Console.WriteLine("Removing airplane " + context.Message.AirplaneId);
        return airplaneRepository.GetAndUpdate(
            context.Message.AirplaneId,
            airplane => airplane.Remove(context.Message.AirplaneId)
        );
    }
}
