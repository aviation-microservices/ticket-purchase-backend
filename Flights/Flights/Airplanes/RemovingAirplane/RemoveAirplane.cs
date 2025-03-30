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
    public async Task Consume(ConsumeContext<RemoveAirplane> context)
    {
        Console.WriteLine("Removing airplane " + context.Message.AirplaneId);

        var airplane = await airplaneRepository.Get(context.Message.AirplaneId);
        if (airplane is null)
        {
            Console.WriteLine($"Airplane with ID {context.Message.AirplaneId} not found.");
            return;
        }

        await airplaneRepository.Delete(context.Message.AirplaneId, airplane);
    }
}
