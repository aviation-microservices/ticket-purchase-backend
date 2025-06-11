using Flights.Flights.UnreservingSeat;
using Marten;
using MassTransit;
using Orders.Orders;
using Orders.Orders.CompletingOrder;
using Orders.Orders.ConfirmingOrder;
using Orders.Payments;
using Reservations.Reservations;
using Tickets.Tickets.CancellingTicket;
using Tickets.Tickets.CreatedTicket;
using Tickets.Tickets.CreatingTicket;
using static Orders.Orders.OrderEvent;
using static Reservations.Reservations.ReservationEvent;

namespace Orders.Orders;

public record ConfirmedOrder(Guid OrderId, Guid ReservationId);
public record CanceledOrder(Guid OrderId, Guid ReservationId);

public class OrderSagaSate :
    SagaStateMachineInstance
{
    public Guid CorrelationId { get; set; }
    public Guid ReservationId { get; set; }
    public int CurrentState { get; set; }
    public int ConfirmedEventStatus { get; set; }
    public HashSet<Guid> Tickets { get; set; } = [];
    public bool Canceled { get; set; } = false;
}
public class OrderSaga :
    MassTransitStateMachine<OrderSagaSate>
{
    public State Start { get; private set; }
    public State UserConfirmed { get; private set; }
    public State Confirmed { get; private set; }
    public State Completed { get; private set; }
    public State Canceled { get; private set; }

    public Event<OrderStarted> OrderStarted { get; private set; }
    public Event<OrderConfirmed> OrderConfirmed { get; private set; }
    public Event<OrderCanceled> OrderCanceled { get; private set; }
    public Event<OrderPaymentConfirmed> OrderPaymentConfirmed { get; private set; }
    public Event<OrderTicketsConfirmed> OrderTicketsConfirmed { get; private set; }
    public Event<OrderCompleted> OrderCompleted { get; private set; }
    public Event<CreatedTicket> CreatedTicket { get; private set; }
    public Event<FinishedPayment> FinishedPayment { get; private set; }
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

        Event(() => OrderStarted, x => x.CorrelateById(context => context.Message.OrderId));
        Event(() => OrderConfirmed, x => x.CorrelateById(context => context.Message.OrderId));
        Event(() => OrderCanceled, x => x.CorrelateById(context => context.Message.OrderId));
        Event(() => OrderPaymentConfirmed, x => x.CorrelateById(context => context.Message.OrderId));
        Event(() => OrderTicketsConfirmed, x => x.CorrelateById(context => context.Message.OrderId));
        Event(() => OrderCompleted, x => x.CorrelateById(context => context.Message.OrderId));
        Event(() => CreatedTicket, x => x.CorrelateById(context => context.Message.OrderId));
        Event(() => FinishedPayment, x => x.CorrelateById(context => context.Message.OrderId));

        Initially(
            When(OrderStarted)
                .Then(context => 
                    context.Saga.ReservationId = context.Message.Reservation
                    )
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
                .ThenAsync(async context =>
                {
                    var order = await context.GetServiceOrCreateInstance<IQuerySession>()
                        .LoadAsync<Order>(context.Saga.CorrelationId);
                    if (order!.PassengersInfo.Length > 0)
                    {
                        foreach (var passenger in order!.PassengersInfo)
                        {

                            Console.WriteLine("CreateTicket");
                            await context.Publish(CreateTicket.Create(
                                Guid.NewGuid(),
                                passenger.Split(',')[0],
                                passenger.Split(',')[1],
                                Random.Shared.Next() % 60,
                                order.FlightId,
                                order.Id,
                                order.UserId
                            ));
                        }
                    }
                    else
                    {
                        await context.Publish(
                            ConfirmingTickets.ConfirmTickets.Create(
                                context.Saga.CorrelationId,
                                context.Saga.Tickets.ToArray()
                            )
                        );
                    }
                })
                .PublishAsync(async context =>
                {
                    var order = await context.GetServiceOrCreateInstance<IQuerySession>()
                        .LoadAsync<Order>(context.Saga.CorrelationId);
                    return new MakePayment(context.Saga.CorrelationId, order!.Amount);
                }),
            When(OrderCompleted)
                .TransitionTo(Completed),
            When(OrderCanceled)
                .TransitionTo(Canceled),
            Ignore(OrderPaymentConfirmed),
            Ignore(OrderTicketsConfirmed),
            Ignore(OrderStarted),
            Ignore(ConfirmedAll));

        During(UserConfirmed,
            When(CreatedTicket)
                .Then(context => context.Saga.Tickets.Add(context.Message.TicketId))
                .IfAsync(async context =>
                    {
                        var order = await context.GetServiceOrCreateInstance<IQuerySession>()
                            .LoadAsync<Order>(context.Saga.CorrelationId);
                        return context.Saga.Tickets.Count == order!.PassengersInfo.Length;
                    },
                    eventActivities => eventActivities.Publish(context =>
                        ConfirmingTickets.ConfirmTickets.Create(
                            context.Saga.CorrelationId,
                            context.Saga.Tickets.ToArray()
                        )
                    )
                ),
            When(FinishedPayment)
                .IfElse(
                    context => context.Message.Result,
                    eventActivities => eventActivities
                        .Publish(context => ConfirmingPayment.ConfirmPayment.Create(context.Message.OrderId)),
                    eventActivities => eventActivities
                        .Publish(context => CancelingOrder.CancelOrder.Create(
                            context.Message.OrderId,
                            OrderStatus.OrderCancelByPayment
                        ))),
            When(ConfirmedAll)
                .TransitionTo(Confirmed),
            When(OrderCanceled)
                .TransitionTo(Canceled),
            Ignore(OrderStarted),
            Ignore(OrderConfirmed),
            Ignore(OrderCompleted));

        During(Confirmed,
            When(OrderCompleted)
                .TransitionTo(Completed),
            Ignore(OrderCanceled),
            Ignore(OrderStarted),
            Ignore(OrderConfirmed),
            Ignore(OrderPaymentConfirmed),
            Ignore(OrderTicketsConfirmed),
            Ignore(ConfirmedAll));
        
        WhenEnter(Confirmed, eventActivity => eventActivity
            .Publish(context => new ConfirmedOrder(context.Saga.CorrelationId, context.Saga.ReservationId)));
        WhenEnter(Completed, eventActivity => eventActivity
            .Publish(context => CompleteOrder.Create(context.Saga.CorrelationId))
            .Finalize());
        WhenEnter(Canceled, eventActivity => eventActivity
            .Then(context =>
            {
                foreach (var sagaTicket in context.Saga.Tickets)
                {
                    context.Publish(new CancelTicket(sagaTicket));
                }
            })
            .Publish(context => new CanceledOrder(context.Saga.CorrelationId,context.Saga.ReservationId))
            .Finalize());

        CompositeEvent(() => ConfirmedAll, x => x.ConfirmedEventStatus, OrderPaymentConfirmed, OrderTicketsConfirmed);
    }
}