using MassTransit;

namespace Core.Marten.Events;

public interface IEventHandler<in TEvent> : IConsumer<TEvent> where TEvent : class;