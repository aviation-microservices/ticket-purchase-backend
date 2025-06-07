using JasperFx.Core;
using Marten.Events.Aggregation;

namespace Flights.Flights.FlightStatistics;

public record FlightStatistics(Guid Id, double Popularity, int TotalPurchasedSinceUpdate, DateTime LastUpdate)
{
    public double Popularity { get; private set; } = Popularity;
    private int TotalPurchasedSinceUpdate { get; set; } = TotalPurchasedSinceUpdate;
    private DateTime LastUpdate { get; set; } = LastUpdate;

    public void Update(int purchased)
    {
        TotalPurchasedSinceUpdate += purchased;
        if (LastUpdate.AddSeconds(30) <= DateTime.Now)
        {
            var newPopularity = 0.99 * Popularity + 
                                0.2 * Math.Pow(100, 1 - Popularity / (Math.Abs(TotalPurchasedSinceUpdate) + 1));
            Popularity = Math.Min(Math.Max(newPopularity, 0), 100);
            TotalPurchasedSinceUpdate = 0;
            LastUpdate = DateTime.Now;
        }
    }
}

public class FlightStatisticsProjection:
    SingleStreamProjection<FlightStatistics>
{
    public FlightStatisticsProjection()
    {
        
        DeleteEvent<FlightEvent.FlightRemoved>();
    }

    public FlightStatistics Create(FlightEvent.FlightAdded added) =>
        new (added.FlightId, 0, 0, DateTime.Now);

    public void Apply(FlightEvent.ReservedSeat e, FlightStatistics shortFlightStatistics) =>
        shortFlightStatistics.Update(1);
    public void Apply(FlightEvent.UnreservedSeat e, FlightStatistics shortFlightStatistics) =>
        shortFlightStatistics.Update(-1);
}