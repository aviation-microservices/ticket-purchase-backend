using System.Collections.Generic;
using System.Xml.Linq;

namespace Flights.Api.Requests;

public record AddFlightRequest(
    DateTime DepartureDate,
    DateTime ArrivalDate,
    string DepartureAirport,
    string ArrivalAirport,
    decimal AdultPrice,
    decimal ChildPrice,
    int AvailableSeats,
    Guid Airplane
    );

public record RemoveFlightRequest(
    Guid FlightId
);