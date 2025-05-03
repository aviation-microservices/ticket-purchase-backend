using MassTransit;
using Orders.Orders;
using Reservations.Reservations;
using static Orders.Orders.OrderEvent;
using static Reservations.Reservations.ReservationEvent;

namespace Orders.Orders;

public class OrderSagaSate :
    SagaStateMachineInstance
{
    public Guid CorrelationId { get; set; }
    public int CurrentState { get; set; }
    public int ConfirmedEventStatus { get; set; }

}
public class OrderSaga :
    MassTransitStateMachine<OrderSagaSate>
{
    public State Start { get; private set; }
    public State UserConfirmed { get; private set; }
    public State Confirmed { get; private set; }
    public State Completed { get; private set; }
    public State Canceled { get; private set; }

    public Event<ReservationFinalized> ReservationFinalized { get; private set; }
    public Event<OrderConfirmed> OrderConfirmed { get; private set; }
    public Event<OrderCanceled> OrderCanceled { get; private set; }
    public Event<OrderPaymentConfirmed> OrderPaymentConfirmed { get; private set; }
    public Event<OrderTicketsConfirmed> OrderTicketsConfirmed { get; private set; }
    public Event<OrderCompleted> OrderCompleted { get; private set; }
    public Event ConfirmedAll { get; private set; }

    public OrderSaga()
    {
        InstanceState(
            x => x.CurrentState,
            Start,
            UserConfirmed,
            Confirmed,
            Completed,
            Canceled
        );

        Event(() => ReservationFinalized, x => x.CorrelateById(context => context.Message.ReservationId));
        Event(() => OrderConfirmed, x => x.CorrelateById(context => context.Message.OrderId));
        Event(() => OrderCanceled, x => x.CorrelateById(context => context.Message.OrderId));
        Event(() => OrderPaymentConfirmed, x => x.CorrelateById(context => context.Message.OrderId));
        Event(() => OrderTicketsConfirmed, x => x.CorrelateById(context => context.Message.OrderId));
        Event(() => OrderCompleted, x => x.CorrelateById(context => context.Message.OrderId));

        Initially(
            When(ReservationFinalized)
                .TransitionTo(Start),
            When(OrderCanceled)
                .TransitionTo(Canceled),
            Ignore(OrderConfirmed),
            Ignore(OrderPaymentConfirmed),
            Ignore(OrderTicketsConfirmed),
            Ignore(ConfirmedAll),
            Ignore(OrderCompleted));

        During(Start,
            When(OrderConfirmed)
                .TransitionTo(UserConfirmed)
                .Publish(context => new object()) // TODO
                .Publish(context => new object()), // TODO
            When(OrderCompleted)
                .TransitionTo(Completed),
            When(OrderCanceled)
                .TransitionTo(Canceled),
            Ignore(OrderPaymentConfirmed),
            Ignore(OrderTicketsConfirmed),
            Ignore(ReservationFinalized),
            Ignore(ConfirmedAll));

        During(UserConfirmed,
            When(ConfirmedAll)
                .TransitionTo(Confirmed),
            When(OrderCanceled)
                .TransitionTo(Canceled),
            Ignore(ReservationFinalized),
            Ignore(OrderConfirmed),
            Ignore(OrderCompleted));

        During(Confirmed,
            When(OrderCompleted)
                .TransitionTo(Completed),
            Ignore(OrderCanceled),
            Ignore(ReservationFinalized),
            Ignore(OrderConfirmed),
            Ignore(OrderPaymentConfirmed),
            Ignore(OrderTicketsConfirmed),
            Ignore(ConfirmedAll));
        
        WhenEnter(Confirmed, eventActivity => eventActivity
            .Publish(context => new object())); // TODO
        WhenEnter(Completed, eventActivity => eventActivity
            .Finalize());
        WhenEnter(Canceled, eventActivity => eventActivity
            .Publish(context => new object()) // TODO
            .Finalize());

        CompositeEvent(() => ConfirmedAll, x => x.ConfirmedEventStatus, OrderPaymentConfirmed, OrderTicketsConfirmed);
    }
}