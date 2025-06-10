using Core.Marten.Aggregate;
using Marten.Schema;
using OpenTelemetry.Trace;
using Flights.Flights;
using Flights.Flights.AddingFlight;
using Marten.Events;
using static Flights.Flights.FlightEvent;

namespace Flights.Flights;

public class Flight
    : Aggregate<FlightEvent>
{
    public DateTime DepartureDate { get; set; } = default;
    public DateTime ArrivalDate { get; set; } = default;
    public string DepartureAirport { get; set; } = "";
    public string ArrivalAirport { get; set; } = "";
    public double AdultPrice { get; set; } = 0;
    public double ChildPrice { get; set; } = 0;
    public int Passengers { get; set; } = 0;
    public Guid Airplane { get; set; }

    private Flight(Guid flightId,
        DateTime departureDate,
        DateTime arrivalDate,
        string departureAirport,
        string arrivalAirport,
        double adultPrice,
        double childPrice,
        int passengers,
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
                passengers,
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
        airplane);

    public void Edit(
        DateTime departureDate,
        DateTime arrivalDate,
        string departureAirport,
        string arrivalAirport,
        double adultPrice,
        double childPrice,
        int passengers,
        Guid airplane
    ) => Enqueue(
        FlightEdited.Create(
            Id,
            departureDate,
            arrivalDate,
            departureAirport,
            arrivalAirport,
            adultPrice,
            childPrice,
            passengers,
            airplane)
    );

    public void Remove(Guid flightId) =>
        Enqueue(
            FlightRemoved.Create(flightId)
        );

    public void ReserveSeat(Guid flightId) =>
        Enqueue(
            ReservedSeat.Create(flightId)
        );

    public void UnreserveSeat(Guid flightId) =>
        Enqueue(
            UnreservedSeat.Create(flightId)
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
                Passengers = flightAdded.Passengers;
                Airplane = flightAdded.Airplane;
                break;
            case FlightEdited flightEdited:
                DepartureDate = flightEdited.DepartureDate;
                ArrivalDate = flightEdited.ArrivalDate;
                DepartureAirport = flightEdited.DepartureAirport;
                ArrivalAirport = flightEdited.ArrivalAirport;
                AdultPrice = flightEdited.AdultPrice;
                ChildPrice = flightEdited.ChildPrice;
                Passengers = flightEdited.Passengers;
                Airplane = flightEdited.Airplane;
                break;
            case FlightRemoved:
                IsDeleted = true;
                break;
            case ReservedSeat:
                Passengers++;
                break;
            case UnreservedSeat:
                Passengers--;
                break;
        }
    }
}