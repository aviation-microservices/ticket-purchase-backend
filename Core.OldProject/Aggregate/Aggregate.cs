namespace Core.OldProject.Aggregate;

public abstract class Aggregate : IAggregate
{
    public Guid Id { get; protected set; } = default!;
    public long Version { get; set; }
    public bool IsDeleted { get; set; } = false;

    [NonSerialized] protected readonly Queue<object> UncommittedEvents = new();
    public abstract void Apply(object @event);

    public object[] DequeueUncommittedEvents()
    {
        object[] dequeuedEvents = UncommittedEvents.Cast<object>().ToArray();
        UncommittedEvents.Clear();
        return dequeuedEvents;
    }

    protected void Enqueue(object @event)
    {
        if (IsDeleted) return;
        UncommittedEvents.Enqueue(@event);
        Apply(@event);
    }
}

public abstract class Aggregate<TEvent> : Aggregate, IAggregate<TEvent> where TEvent : class
{
    public override void Apply(object @event)
    {
        if (@event is TEvent productEvent) Apply(productEvent);
    }

    public abstract void Apply(TEvent @event);

    public new TEvent[] DequeueUncommittedEvents()
    {
        TEvent[] dequeuedEvents = UncommittedEvents.Cast<TEvent>().ToArray();
        UncommittedEvents.Clear();
        return dequeuedEvents;
    }
}

public abstract class Aggregate<TEvent, TEventId> : Aggregate<TEvent>, IAggregateId<TEventId>
    where TEvent : class
    where TEventId : notnull
{
    public new TEventId Id { get; } = default!;
}