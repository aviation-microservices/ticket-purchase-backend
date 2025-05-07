using System.Collections.Generic;
using System.Xml.Linq;

namespace Flights.Api.Requests;

public record AddFlightRequest(
    DateTime DepartureDate,
    DateTime ArrivalDate,
    string DepartureAirport,
    string ArrivalAirport,
    double AdultPrice,
    double ChildPrice,
    int Passengers,
    Guid Airplane
    );

public record RemoveFlightRequest(
    Guid FlightId
);