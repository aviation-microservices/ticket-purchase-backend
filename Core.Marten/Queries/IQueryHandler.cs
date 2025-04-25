using MassTransit;

namespace Core.Marten.Queries;

public interface IQueryHandler<in TQuery> : IConsumer<TQuery> where TQuery : class;