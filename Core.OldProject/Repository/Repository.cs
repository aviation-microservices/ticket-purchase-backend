using Core.OldProject.Aggregate;
using Core.OldProject.EventStore;

namespace Core.OldProject.Repository;

public class Repository<T>(IEventStore eventStore) : Repository<T, Guid>(eventStore), IRepository<T>
    where T : class, IAggregate, new();

public class Repository<T, TStreamId>(IEventStore<TStreamId> eventStore) : IRepository<T, TStreamId>
    where T : class, IAggregateId<TStreamId>, new()
    where TStreamId : notnull
{
    public void Add(T aggregate)
    {
        var temp = Find(aggregate.Id);
        eventStore.store(aggregate);
    }
    public T? Find(TStreamId id)
    {
       var result =  eventStore.aggregateStream<T>(id);
       return result?.IsDeleted ?? true ? null : result;
    }


    public void GetAndDelete(TStreamId id, Action<T> handle)
    {
        var aggregate = Find(id);
        if(aggregate is null) return;

        handle(aggregate);
        eventStore.store(aggregate);
    }

    public void GetAndUpdate(TStreamId id, Action<T> handle)
    {
        var aggregate = Find(id);
        if (aggregate == null) return;

        handle(aggregate);
        eventStore.store(aggregate);
    }
}

public static class RepositoryScope
{
    public static IServiceCollection AddRepository<T>(
        this IServiceCollection service)
        where T : class, IAggregate, new() =>
        service
            .AddScoped<IRepository<T>, Repository<T>>();

    public static IServiceCollection AddRepository<T, TStreamId>(
        this IServiceCollection service)
        where TStreamId : notnull
        where T : class, IAggregateId<TStreamId>, new() =>
        service
            .AddScoped<IRepository<T, TStreamId>, Repository<T, TStreamId>>();

    public static IServiceCollection AddCustomRepository<TService, TImplementation>(
        this IServiceCollection service) 
        where TService : class
        where TImplementation: class, TService =>
        service
            .AddScoped<TService, TImplementation>();
}
