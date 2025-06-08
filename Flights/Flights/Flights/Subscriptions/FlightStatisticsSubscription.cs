using Core.Marten.Rabbit;
using Marten;
using Marten.Events.Daemon;
using Marten.Events.Daemon.Internals;
using Marten.Subscriptions;
using static System.Net.Mime.MediaTypeNames;

namespace Flights.Flights.Subscriptions;

public class FlightStatisticsSubscription : IEventHandlerSubscription
{
    public event EventHandler<EventArgs>? EventIncoming;
    public ValueTask DisposeAsync() => new();

    public Task<IChangeListener> ProcessEventsAsync(
        EventRange page,
        ISubscriptionController controller,
        IDocumentOperations operations,
        CancellationToken cancellationToken)
    {
        EventIncoming?.Invoke(this, EventArgs.Empty);
        return Task.FromResult(NullChangeListener.Instance);
    }
}