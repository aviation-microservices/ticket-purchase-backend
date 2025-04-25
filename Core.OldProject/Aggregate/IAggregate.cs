namespace Core.OldProject.Aggregate;
public interface IAggregate<TEvent,out TEventId> : IProjection<TEvent>
    where TEvent : class
    where TEventId : notnull
{
    TEventId Id { get; }
    long Version { get; set; }
    bool IsDeleted { get; set; }

    TEvent[] DequeueUncommittedEvents();
}

public interface IAggregateId<out TEventId> : IAggregate<object, TEventId>
    where TEventId : notnull;

public interface IAggregate<TEvent> : IAggregate<TEvent, Guid>
    where TEvent : class;



public interface IAggregate : IAggregate<object>, IAggregateId<Guid>;
