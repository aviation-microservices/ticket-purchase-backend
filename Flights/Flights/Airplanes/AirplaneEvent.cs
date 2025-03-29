using JasperFx.Core.Reflection;

namespace Flights.Airplanes;

public abstract record AirplaneEvent
{
    public record AirplaneAdded(
        Guid AirplaneId,
        int NumberOfSeats
    ) : AirplaneEvent
    {
        public static AirplaneAdded Create(
            Guid airplaneId,
            int numberOfSeats) =>
            new(
                airplaneId,
                numberOfSeats
            );
    }
}