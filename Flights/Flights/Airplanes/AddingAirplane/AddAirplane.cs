using Core.Marten.Commands;
using Core.Marten.Repository;
using JasperFx.CodeGeneration.Frames;
using MassTransit;

namespace Flights.Airplanes.AddingAirplane;

public record AddAirplane(
    Guid AirplaneId,
    int NumberOfSeats
)
{
    public static AddAirplane Create(
        Guid airplaneId,
        int numberOfSeats) =>
        new(
            airplaneId,
            numberOfSeats
        );
}

public class HandleAddAirplane(IRepository<Airplane> airplaneRepository)
    : ICommandHandler<AddAirplane>
{
    public Task Consume(ConsumeContext<AddAirplane> context)
    {
        Console.WriteLine("Adding airplane " + context.Message.AirplaneId);
        return airplaneRepository.Add(
        context.Message.AirplaneId,
        Airplane.Add(
                context.Message.AirplaneId,
                context.Message.NumberOfSeats
            )
        );
    }
}