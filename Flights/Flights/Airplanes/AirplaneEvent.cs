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

    public record AirplaneRemoved(
        Guid AirplaneId
    ) : AirplaneEvent
    {
        public static AirplaneRemoved Create(Guid airplaneId) =>
            new(airplaneId);
    }
}