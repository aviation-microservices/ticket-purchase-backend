using System.Collections.Generic;
using System.Xml.Linq;

namespace Flights.Api.Requests;

public record AddAirplaneRequest(
    int NumberOfSeats
    );

public record RemoveAirplaneRequest(
    Guid AirplaneId
);