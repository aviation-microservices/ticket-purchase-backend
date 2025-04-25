using Core.OldProject.Aggregate;

namespace Core.OldProject.Repository;



public interface IRepository<T,in TStreamId>
    where T : class,IAggregateId<TStreamId>, new()
    where TStreamId : notnull
{
    T? Find(TStreamId id);
    void Add(T aggregate);
    void GetAndUpdate(TStreamId id, Action<T> handle);
    void GetAndDelete(TStreamId id, Action<T> handle);
}

public interface IRepository<T>: IRepository<T,Guid> where T : class, IAggregate, new();