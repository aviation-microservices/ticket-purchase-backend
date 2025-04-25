using Core.Marten.Aggregate;
using Marten;
using Marten.Events;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Weasel.Core;

namespace Core.Marten.Repository;

public class Repository<T>(IDocumentSession documentSession) : IRepository<T>
    where T : class, IAggregate, new()
{
    public Task<T?> Find(Guid id, CancellationToken cancellationToken) =>
        documentSession.Events.AggregateStreamAsync<T>(id,token: cancellationToken);

    public async Task<long> Add(Guid id, T aggregate, CancellationToken cancellationToken = default)
    {
        var events = aggregate.DequeueUncommittedEvents();

        documentSession.Events.StartStream<T>(id,events);
        
        await documentSession.SaveChangesAsync(cancellationToken);

        return events.Length;
    }

    public async Task<long> Update(Guid id, T aggregate, long? expectedVersion = null, CancellationToken cancellationToken = default)
    {
        var events = aggregate.DequeueUncommittedEvents();

        var nextVersion = (expectedVersion ?? aggregate.Version) + events.Length;

        documentSession.Events.Append(id, nextVersion, events);

        await documentSession.SaveChangesAsync(cancellationToken);
        
        return nextVersion;
    }

    public Task<long> Delete(Guid id, T aggregate, long? expectedVersion = null, CancellationToken cancellationToken = default) =>
        Update(id, aggregate, expectedVersion, cancellationToken);
}

public static class RepositoryScope
{
    public static IServiceCollection AddRepository<T>(
        this IServiceCollection service)
        where T : class, IAggregate, new() =>
        service
            .AddScoped<IRepository<T>, Repository<T>>();
}
