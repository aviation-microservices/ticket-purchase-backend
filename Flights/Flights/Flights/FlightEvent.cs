using JasperFx.Core.Reflection;

namespace Flights.Flights;

public abstract record FlightEvent
{
    public record FlightAdded(
        Guid FlightId,
        DateTime DepartureDate,
        DateTime ArrivalDate,
        string DepartureAirport,
        string ArrivalAirport,
        decimal AdultPrice,
        decimal ChildPrice,
        Guid Airplane
    ) : FlightEvent
    {
        public static FlightAdded Create(
            Guid flightId,
            DateTime departureDate,
            DateTime arrivalDate,
            string departureAirport,
            string arrivalAirport,
            decimal adultPrice,
            decimal childPrice,
            Guid airplane) =>
            new(
                flightId,
                departureDate,
                arrivalDate,
                departureAirport,
                arrivalAirport,
                adultPrice,
                childPrice,
                airplane
            );
    }

    public record FlightRemoved(
        Guid FlightId
    ) : FlightEvent
    {
        public static FlightRemoved Create(Guid flightId) =>
            new(flightId);
    }
}