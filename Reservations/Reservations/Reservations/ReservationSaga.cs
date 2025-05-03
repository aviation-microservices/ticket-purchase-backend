using Marten.Internal.Sessions;
using MassTransit;
using Microsoft.FSharp.Control;

namespace Reservations.Reservations;

public class ReservationSagaSate :
    SagaStateMachineInstance
{
    public Guid CorrelationId { get; set; }
    public int CurrentState { get; set; }

    public int Passengers { get; set; } = 0;
}

public class ReservationSaga :
    MassTransitStateMachine<ReservationSagaSate>
{
    public State Start { get; private set; }
    public State InProgress { get; private set; }
    public State DuringOrder { get; private set; }
    public State Ended { get; private set; }
    public State Canceled { get; private set; }

    public Event<ReservationEvent.ReservationMade> ReservationMade { get; private set; }
    public Event<ReservationEvent.PassengerAdded> PassengerAdded { get; private set; }
    public Event<ReservationEvent.PassengerRemoved> PassengerRemoved { get; private set; }
    public Event<ReservationEvent.ReservationFinalized> ReservationFinalized { get; private set; }
    public Event<object> OrderConfirmed { get; private set; } // TODO
    public Event<object> CanceledOrder { get; private set; } // TODO


    public ReservationSaga()
    {
        InstanceState(
            x => x.CurrentState,
            Start,
            InProgress,
            DuringOrder,
            Ended,
            Canceled
        );
        Event(() => ReservationMade, x => x.CorrelateById(context => context.Message.ReservationId));
        Event(() => PassengerAdded, x => x.CorrelateById(context => context.Message.ReservationId));
        Event(() => PassengerRemoved, x => x.CorrelateById(context => context.Message.ReservationId));
        Event(() => ReservationFinalized, x => x.CorrelateById(context => context.Message.ReservationId));


        DuringAny(
            When(PassengerAdded)
                .Publish(context => new object()) // TODO
                .Then(context => context.Saga.Passengers += 1),
            When(PassengerRemoved)
                .If(
                    context => context.Saga.Passengers > 0,
                    eventActivity => eventActivity
                        .Publish(context => new object()) // TODO
                        .Then(context => context.Saga.Passengers -= 1)));

        Initially(
            When(ReservationMade)
                .TransitionTo(Start),
            When(PassengerRemoved)
                .TransitionTo(Start),
            When(PassengerAdded)
                .TransitionTo(InProgress),
            Ignore(ReservationFinalized));

        During(Start,
            When(PassengerAdded)
                .TransitionTo(InProgress),
            Ignore(ReservationMade),
            Ignore(PassengerRemoved),
            Ignore(ReservationFinalized));

        During(InProgress,
            When(PassengerRemoved)
                .If(
                    context => context.Saga.Passengers == 0,
                    eventActivity => eventActivity.TransitionTo(Start)),
            When(ReservationFinalized)
                .If(
                    context => context.Saga.Passengers > 0,
                    eventActivity => eventActivity.TransitionTo(DuringOrder)),
            Ignore(ReservationMade));

        During(DuringOrder,
            Ignore(ReservationMade),
            Ignore(PassengerAdded),
            Ignore(PassengerRemoved),
            Ignore(ReservationFinalized));

        WhenEnter(DuringOrder, eventActivity => eventActivity.Publish(context => new object())); // TODO

        WhenEnter(Ended, eventActivity => eventActivity.Finalize());

        WhenEnter(Canceled, eventActivity => eventActivity
            .Then(context =>
            {
                for (int i = 0; i < context.Saga.Passengers; i++)
                    context.Publish(new object()); // TODO
            })
            .Finalize());
    }
}