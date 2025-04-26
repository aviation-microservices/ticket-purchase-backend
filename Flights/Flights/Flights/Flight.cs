using Core.Marten.Aggregate;
using Marten.Schema;
using OpenTelemetry.Trace;
using Flights.Flights;
using Flights.Flights.AddingFlight;
using static Flights.Flights.FlightEvent;

namespace Flights.Flights;

public class Flight
    : Aggregate<FlightEvent>
{
    public DateTime DepartureDate { get; set; } = new DateTime();
    public DateTime ArrivalDate { get; set; } = new DateTime();
    public string DepartureAirport { get; set; } = "";
    public string ArrivalAirport { get; set; } = "";
    public decimal AdultPrice { get; set; } = 0;
    public decimal ChildPrice { get; set; } = 0;
    public int AvailableSeats { get; set; } = 0;
    public Guid Airplane { get; set; }

    private Flight(Guid flightId,
        DateTime departureDate,
        DateTime arrivalDate,
        string departureAirport,
        string arrivalAirport,
        decimal adultPrice,
        decimal childPrice,
        int availableSeats,
        Guid airplane) =>
        Enqueue(
            FlightAdded.Create(
                flightId,
                departureDate,
                arrivalDate,
                departureAirport,
                arrivalAirport,
                adultPrice,
                childPrice,
                availableSeats,
                airplane
            )
        );

    public Flight() { }

    public static Flight Add(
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
        airplane);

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
                AdultPrice = flightAdded.AdultPrice;
                ChildPrice = flightAdded.ChildPrice;
                AvailableSeats = flightAdded.AvailableSeats;
                Airplane = flightAdded.Airplane;
                break;
            case FlightRemoved:
                IsDeleted = true;
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(@event));
        }
    }
}