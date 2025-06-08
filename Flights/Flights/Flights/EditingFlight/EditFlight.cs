using Core.Marten.Repository;
using Marten;
using MassTransit;

namespace Flights.Flights.EditingFlight;

public record EditFlight(
    Guid FlightId,
    DateTime DepartureDate,
    DateTime ArrivalDate,
    string DepartureAirport,
    string ArrivalAirport,
    double AdultPrice,
    double ChildPrice,
    int Passengers,
    Guid Airplane
)
{
    public static EditFlight Create(
        Guid flightId,
        DateTime departureDate,
        DateTime arrivalDate,
        string departureAirport,
        string arrivalAirport,
        double adultPrice,
        double childPrice,
        int passengers,
        Guid airplane
    ) => new(
        flightId,
        departureDate,
        arrivalDate,
        departureAirport,
        arrivalAirport,
        adultPrice,
        childPrice,
        passengers,
        airplane
    );
}

public class HandlerEditFlight(IRepository<Flight> flightRepository) : IConsumer<EditFlight>
{
    public async Task Consume(ConsumeContext<EditFlight> context)
    {
        await flightRepository.GetAndUpdate(
            context.Message.FlightId,
            e => e.Edit(
                context.Message.DepartureDate,
                context.Message.ArrivalDate,
                context.Message.DepartureAirport,
                context.Message.ArrivalAirport,
                context.Message.AdultPrice,
                context.Message.ChildPrice,
                context.Message.Passengers,
                context.Message.Airplane
            )
        );
    }
}