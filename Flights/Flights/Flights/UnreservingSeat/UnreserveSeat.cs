using Core.Marten.Commands;
using Core.Marten.Repository;
using Flights.Flights.RemovingFlight;
using MassTransit;

namespace Flights.Flights.UnreservingSeat;

public record UnreserveSeat(Guid FlightId)
{
    public static UnreserveSeat Create(Guid FlightId) => new(FlightId);
}

public class HandleUnreserveSeat(IRepository<Flight> FlightRepository)
    : ICommandHandler<UnreserveSeat>
{
    public Task Consume(ConsumeContext<UnreserveSeat> context)
    {
        Console.WriteLine("Unreserve Seat " + context.Message.FlightId);
        return FlightRepository.GetAndUpdate(
            context.Message.FlightId,
            Flight => Flight.UnreserveSeat(context.Message.FlightId)
        );
    }
}