namespace Flights.Api.Requests;

public record EditFlightRequest(
    DateTime DepartureDate,
    DateTime ArrivalDate,
    string DepartureAirport,
    string ArrivalAirport,
    double AdultPrice,
    double ChildPrice,
    int Passengers,
    Guid Airplane
);