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
        double AdultPrice,
        double ChildPrice,
        int Passengers,
        Guid Airplane
    ) : FlightEvent
    {
        public static FlightAdded Create(
            Guid flightId,
            DateTime departureDate,
            DateTime arrivalDate,
            string departureAirport,
            string arrivalAirport,
            double adultPrice,
            double childPrice,
            int passengers,
            Guid airplane) =>
            new(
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

    public record FlightEdited(
        Guid FlightId,
        DateTime DepartureDate,
        DateTime ArrivalDate,
        string DepartureAirport,
        string ArrivalAirport,
        double AdultPrice,
        double ChildPrice,
        int Passengers,
        Guid Airplane
    ) : FlightEvent
    {
        public static FlightEdited Create(
            Guid flightId,
            DateTime departureDate,
            DateTime arrivalDate,
            string departureAirport,
            string arrivalAirport,
            double adultPrice,
            double childPrice,
            int passengers,
            Guid airplane) =>
            new(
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

    public record FlightRemoved(
        Guid FlightId
    ) : FlightEvent
    {
        public static FlightRemoved Create(Guid flightId) =>
            new(flightId);
    }

    public record ReservedSeat(
        Guid FlightId
    ) : FlightEvent
    {
        public static ReservedSeat Create(Guid flightId) =>
            new(flightId);
    }

    public record UnreservedSeat(
        Guid FlightId
    ) : FlightEvent
    {
        public static UnreservedSeat Create(Guid flightId) =>
            new(flightId);
    }
}