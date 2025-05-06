// ReSharper disable once CheckNamespace
namespace Flights.Flights.CalculateFlight;

public record CalculateFlight(Guid FlightId, int Adult, int Child);
public record CalculateFlightAnswer(decimal Amount);