using Core.Marten.Commands;
using Core.Marten.Repository;
using Flights.Flights.RemovingFlight;
using Flights.Flights.UnreservingSeat;
using MassTransit;

namespace Flights.Flights.ReservingSeat;

public record ReserveSeat(Guid FlightId)
{
    public static ReserveSeat Create(Guid FlightId) => new(FlightId);
}

public class HandleReserveSeat(IRepository<Flight> FlightRepository)
    : ICommandHandler<ReserveSeat>
{
    public Task Consume(ConsumeContext<ReserveSeat> context)
    {
        Console.WriteLine("Reserve Seat " + context.Message.FlightId);
        return FlightRepository.GetAndUpdate(
            context.Message.FlightId,
            Flight => Flight.ReserveSeat(context.Message.FlightId)
        );
    }
}