using Core.Marten.Aggregate;

namespace Core.Marten.Repository;

public static class RepositoryExtensions
{
    public static async Task<T> Get<T>(
        this IRepository<T> repository,
        Guid id,
        CancellationToken cancellationToken = default
    ) where T : class, IAggregate, new() =>
        await repository.Find(id, cancellationToken) ?? throw new KeyNotFoundException(id.ToString());

    public static async Task<long> GetAndUpdate<T>(
        this IRepository<T> repository,
        Guid id,
        Action<T> action,
        long? expectedVersion = null,
        CancellationToken ct = default
    ) where T : class, IAggregate, new()
    {
        var entity = await repository.Get(id, ct);

        action(entity);

        return await repository.Update(id, entity, expectedVersion, ct);
    }
}