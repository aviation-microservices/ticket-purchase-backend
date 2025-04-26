using Core.Marten.Commands;
using Core.Marten.Repository;
using JasperFx.CodeGeneration.Frames;
using MassTransit;
using Tickets.Flights;

namespace Tickets.Flights.AddingFlight;

public record AddFlight(
    Guid FlightId,
    DateTime DepartureDate,
    DateTime ArrivalDate,
    string DepartureAirport,
    string ArrivalAirport
)
{
    public static AddFlight Create(
        Guid flightId,
        DateTime departureDate,
        DateTime arrivalDate,
        string departureAirport,
        string arrivalAirport
        ) => new(
            flightId,
            departureDate,
            arrivalDate,
            departureAirport,
            arrivalAirport
        );
}

public class HandleAddFlight(IRepository<Flight> flightRepository)
    : ICommandHandler<AddFlight>
{
    public Task Consume(ConsumeContext<AddFlight> context)
    {
        Console.WriteLine("Adding flight " + context.Message.FlightId);
        return flightRepository.Add(
        context.Message.FlightId,
        Flight.Add(
                context.Message.FlightId,
                context.Message.DepartureDate,
                context.Message.ArrivalDate,
                context.Message.DepartureAirport,
                context.Message.ArrivalAirport
            )
        );
    }
}