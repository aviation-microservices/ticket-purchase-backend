using Core.Marten.Commands;
using Core.Marten.Repository;
using JasperFx.CodeGeneration.Frames;
using MassTransit;

namespace Flights.Flights.AddingFlight;

public record AddFlight(
    Guid FlightId,
    DateTime DepartureDate,
    DateTime ArrivalDate,
    string DepartureAirport,
    string ArrivalAirport,
    decimal AdultPrice,
    decimal ChildPrice,
    int AvailableSeats,
    Guid Airplane
)
{
    public static AddFlight Create(
        Guid flightId,
        DateTime departureDate,
        DateTime arrivalDate,
        string departureAirport,
        string arrivalAirport,
        decimal adultPrice,
        decimal childPrice,
        int availableSeats,
        Guid airplane
        ) => new(
            flightId,
            departureDate,
            arrivalDate,
            departureAirport,
            arrivalAirport,
            adultPrice,
            childPrice,
            availableSeats,
            airplane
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
                context.Message.ArrivalAirport,
                context.Message.AdultPrice,
                context.Message.ChildPrice,
                context.Message.AvailableSeats,
                context.Message.Airplane
            )
        );
    }
}