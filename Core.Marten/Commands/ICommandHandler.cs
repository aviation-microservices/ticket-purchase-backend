
using MassTransit;

namespace Core.Marten.Commands;

public interface ICommandHandler<in TCommand> : IConsumer<TCommand> where TCommand : class;