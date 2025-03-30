using Core.Marten.Aggregate;
using Marten.Schema;
using OpenTelemetry.Trace;
using Flights.Airplanes;
using Flights.Airplanes.AddingAirplane;
using static Flights.Airplanes.AirplaneEvent;

namespace Flights.Airplanes;

public class Airplane
    : Aggregate<AirplaneEvent>
{
    public int NumberOfSeats { get; set; } = 0;

    private Airplane(Guid airplaneId, int numberOfSeats) =>
        Enqueue(
            AirplaneAdded.Create(
                airplaneId,
                numberOfSeats
            )
        );

    public Airplane() { }

    public static Airplane Add(
        Guid airplaneId,
        int numberOfSeats
    ) => new(airplaneId, numberOfSeats);

    public override void Apply(AirplaneEvent @event)
    {
        switch (@event)
        {
            case AirplaneAdded airplaneAdded:
                Id = airplaneAdded.AirplaneId;
                NumberOfSeats = airplaneAdded.NumberOfSeats;
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(@event));
        }
    }
}