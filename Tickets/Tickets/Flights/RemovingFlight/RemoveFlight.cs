using Core.Marten.Commands;
using Core.Marten.Repository;
using MassTransit;
using Tickets.Flights;

namespace Tickets.Flights.RemovingFlight;

public record RemoveFlight(Guid FlightId)
{
    public static RemoveFlight Create(Guid FlightId) => new(FlightId);
}

public class HandleRemoveFlight(IRepository<Flight> FlightRepository)
    : ICommandHandler<RemoveFlight>
{
    public Task Consume(ConsumeContext<RemoveFlight> context)
    {
        Console.WriteLine("Removing Flight " + context.Message.FlightId);
        return FlightRepository.GetAndUpdate(
            context.Message.FlightId,
            Flight => Flight.Remove(context.Message.FlightId)
        );
    }
}