using Microsoft.Extensions.Logging;

namespace Core.Marten.Aggregate;
public interface IAggregate<TEvent> : IProjection<TEvent>
    where TEvent : class
{
    Guid Id { get; }
    long Version { get; set; }
    bool IsDeleted { get; set; }

    TEvent[] DequeueUncommittedEvents();
}

public interface IAggregate : IAggregate<object>;
