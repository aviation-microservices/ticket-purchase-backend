using Marten.Subscriptions;

namespace Core.Marten.Rabbit;

public interface IEventHandlerSubscription : IEventHandlerSubscription<EventArgs>;
public interface IEventHandlerSubscription<TEvent>: ISubscription
{
    public event EventHandler<TEvent>? EventIncoming;
}