using Core.Marten.Aggregate;
using Core.Marten.Events;
using Marten.Events.Daemon.Internals;
using Marten.Events.Daemon;
using Marten.Subscriptions;
using Marten;
using Marten.Exceptions;
using Marten.Patching;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using MassTransit;

namespace Core.Marten.Rabbit;

public class RabbitSubscription<TProjection, TEvent> : SubscriptionBase 
    where TProjection : IProjection, new()
    where TEvent : class, IRabbitEvent
{
    private IEventBus EventBus { get; set; }
    private ITransformIntoRabbitEvent<TProjection, TEvent> Transformer { get; set; }

    public RabbitSubscription(IEventBus eventBus, ITransformIntoRabbitEvent<TProjection, TEvent> transformer)
    {
        EventBus = eventBus;
        Transformer = transformer;
        SubscriptionName = typeof(TEvent).Name;
        Options.SubscribeFromPresent();
    }

    public override async Task<IChangeListener> ProcessEventsAsync(
        EventRange page,
        ISubscriptionController controller,
        IDocumentOperations operations,
        CancellationToken cancellationToken)
    {

        foreach (var @event in page.Events)
        {
            await EventBus.Publish(
                Transformer.Transform(
                    await operations.LoadAsync<TProjection>(@event.StreamId, cancellationToken) ??
                    throw new NonExistentStreamException(@event.StreamId)
                ),
                cancellationToken
            );
        }

        return NullChangeListener.Instance;
    }
}

public class RabbitSubscription : SubscriptionBase
{       
    private IEventBus EventBus { get; set; }

    public RabbitSubscription(IEventBus eventBus)
    {
        EventBus = eventBus;
        SubscriptionName = "RabbitSubscription";
        Options.SubscribeFromPresent();
    }

    public override async Task<IChangeListener> ProcessEventsAsync(
        EventRange page,
        ISubscriptionController controller,
        IDocumentOperations operations,
        CancellationToken cancellationToken)
    {
        foreach (var @event in page.Events)
        {
            await EventBus.Publish(@event.Data, cancellationToken);
        }


        return NullChangeListener.Instance; 
    }
}