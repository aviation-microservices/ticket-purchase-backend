using Core.Marten.Events;
using Marten;
using MassTransit;

namespace Flights.Flights.CalculateFlight;

public record CalculateFlight(Guid FlightId,int Adult, int Child);
public record CalculateFlightAnswer(decimal Amount);

public class CalculateFlightHandler(IQuerySession querySession): IConsumer<CalculateFlight>
{
    public async Task Consume(ConsumeContext<CalculateFlight> context)
    {
        var flight = await querySession.LoadAsync<Flight>(context.Message.FlightId);
        if (flight != null)
        {
            var amount = context.Message.Adult * flight.AdultPrice +
                         context.Message.Child * flight.ChildPrice;
            await context.RespondAsync(new CalculateFlightAnswer(amount));
        }
    }
}