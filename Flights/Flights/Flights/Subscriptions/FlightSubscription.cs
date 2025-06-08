using Core.Marten.Rabbit;
using Marten;
using Marten.Events.Daemon;
using Marten.Events.Daemon.Internals;
using Marten.Subscriptions;

namespace Flights.Flights.Subscriptions;

public class FlightSubscription : IEventHandlerSubscription<Marten.Events.IEvent>
{
    public event EventHandler<Marten.Events.IEvent>? EventIncoming;

    public ValueTask DisposeAsync() => new();

    public Task<IChangeListener> ProcessEventsAsync(
        EventRange page,
        ISubscriptionController controller,
        IDocumentOperations operations,
        CancellationToken cancellationToken)
    {
        page.Events.ForEach(e => EventIncoming?.Invoke(this, e));
        return Task.FromResult(NullChangeListener.Instance);
    }
}