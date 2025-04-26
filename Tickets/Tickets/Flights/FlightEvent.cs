namespace Tickets.Flights;

public abstract record FlightEvent
{
    public record FlightAdded(
        Guid FlightId,
        DateTime DepartureDate,
        DateTime ArrivalDate,
        string DepartureAirport,
        string ArrivalAirport
    ) : FlightEvent
    {
        public static FlightAdded Create(
            Guid FlightId,
            DateTime DepartureDate,
            DateTime ArrivalDate,
            string DepartureAirport,
            string ArrivalAirport) =>
            new(
                FlightId,
                DepartureDate,
                ArrivalDate,
                DepartureAirport,
                ArrivalAirport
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