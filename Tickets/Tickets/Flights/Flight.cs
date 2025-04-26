using Core.Marten.Aggregate;
using Marten.Schema;
using OpenTelemetry.Trace;
using Tickets.Flights;
using Tickets.Flights.AddingFlight;
using static Tickets.Flights.FlightEvent;
using Tickets.Tickets;

namespace Tickets.Flights;

public class Flight
    : Aggregate<FlightEvent>
{
    public DateTime DepartureDate { get; set; } = new DateTime();
    public DateTime ArrivalDate { get; set; } = new DateTime();
    public string DepartureAirport { get; set; } = "";
    public string ArrivalAirport { get; set; } = "";

    private Flight(Guid flightId,
        DateTime departureDate,
        DateTime arrivalDate,
        string departureAirport,
        string arrivalAirport) =>
        Enqueue(
            FlightAdded.Create(
                flightId,
                departureDate,
                arrivalDate,
                departureAirport,
                arrivalAirport
            )
        );

    public Flight() { }

    public static Flight Add(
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
        arrivalAirport);

    public void Remove(Guid userId) =>
        Enqueue(
            FlightRemoved.Create(userId)
        );

    public override void Apply(FlightEvent @event)
    {
        switch (@event)
        {
            case FlightAdded flightAdded:
                Id = flightAdded.FlightId;
                DepartureDate = flightAdded.DepartureDate;
                ArrivalDate = flightAdded.ArrivalDate;
                DepartureAirport = flightAdded.DepartureAirport;
                ArrivalAirport = flightAdded.ArrivalAirport;
                break;
            case FlightRemoved:
                IsDeleted = true;
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(@event));
        }
    }
}