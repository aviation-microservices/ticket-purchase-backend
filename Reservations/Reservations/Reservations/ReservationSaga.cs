using Flights.Flights.CalculateFlight;
using Flights.Flights.ReservingSeat;
using Flights.Flights.UnreservingSeat;
using JasperFx.Core;
using Marten;
using Marten.Internal.Sessions;
using MassTransit;
using Microsoft.CodeAnalysis;
using Microsoft.FSharp.Control;
using Orders.Orders;
using Weasel.Postgresql.Tables;

namespace Reservations.Reservations;

public class ReservationSagaSate :
    SagaStateMachineInstance
{
    public Guid CorrelationId { get; set; }
    public int CurrentState { get; set; }

    public int Passengers { get; set; }
    public Guid FlightId { get; set; }
    public double Amount { get; set; }
    public IQuerySession QuerySession { get; set; }
}

public class ReservationSaga :
    MassTransitStateMachine<ReservationSagaSate>
{
    public State Start { get; private set; }
    public State InProgress { get; private set; }
    public State DuringOrder { get; private set; }
    public Request<ReservationSagaSate,CalculateFlight,CalculateFlightAnswer> GetAmount { get; private set; }
    public State Ended { get; private set; }
    public State Canceled { get; private set; }

    public Event<ReservationEvent.ReservationMade> ReservationMade { get; private set; }
    public Event<ReservationEvent.PassengerAdded> PassengerAdded { get; private set; }
    public Event<ReservationEvent.PassengerRemoved> PassengerRemoved { get; private set; }
    public Event<ReservationEvent.ReservationFinalized> ReservationFinalized { get; private set; }
    public Event<ConfirmedOrder> OrderConfirmed { get; private set; }
    public Event<CanceledOrder> CanceledOrder { get; private set; }


    public ReservationSaga()
    {
        Event(() => ReservationMade, x => x.CorrelateById(context => context.Message.ReservationId));
        Event(() => PassengerAdded, x => x.CorrelateById(context => context.Message.ReservationId));
        Event(() => PassengerRemoved, x => x.CorrelateById(context => context.Message.ReservationId));
        Event(() => ReservationFinalized, x => x.CorrelateById(context => context.Message.ReservationId));
        Event(() => OrderConfirmed, x => x.CorrelateById(context => context.Message.ReservationId));
        Event(() => CanceledOrder, x => x.CorrelateById(context => context.Message.ReservationId));
        Request(() => GetAmount);

        InstanceState(
            x => x.CurrentState,
            Start,
            InProgress,
            DuringOrder,
            GetAmount.Pending,
            Ended,
            Canceled
        );

        WhenEnterAny(eventActivities => eventActivities.Then(context =>
            context.Saga.QuerySession = context.GetServiceOrCreateInstance<IQuerySession>()));

        DuringAny(
            When(PassengerAdded)
                .Publish(context => new ReserveSeat(context.Saga.FlightId))
                .Then(context => context.Saga.Passengers += 1),
            When(PassengerRemoved)
                .If(
                    context => context.Saga.Passengers > 0,
                    eventActivity => eventActivity
                        .Publish(context => new UnreserveSeat(context.Saga.FlightId))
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
            When(GetAmount.Completed)
                .Then(context => context.Saga.Amount = context.Message.Amount)
                .PublishAsync(async context =>
                {
                    var reservation = await context.Saga.QuerySession
                        .LoadAsync<Reservation>(((BehaviorContext<ReservationSagaSate>)context).Saga.CorrelationId);
                    return StartOrder.Create(reservation!.Id, reservation.UserId, DateTime.Now, context.Saga.Amount,
                        reservation.Id, reservation.Passengers.Select(x => $"{x.FirstName},{x.LastName}").ToList());
                }),
            When(OrderConfirmed)
                .TransitionTo(Final),
            When(CanceledOrder)
                .TransitionTo(Canceled),
            When(GetAmount.Faulted)
                .TransitionTo(Canceled),    
            When(GetAmount.TimeoutExpired)
                .TransitionTo(Canceled),
            Ignore(ReservationMade),
            Ignore(PassengerAdded),
            Ignore(PassengerRemoved),
            Ignore(ReservationFinalized));

        WhenEnter(DuringOrder, eventActivity => eventActivity
            .Request(GetAmount,async context =>
            {
                var reservation = await context.Saga.QuerySession.LoadAsync<Reservation>(context.Saga.CorrelationId);
                var adultCount = reservation!.Passengers.Count(x => DateTime.Now >= x.DateOfBirth.AddYears(18));
                var childCount = reservation.Passengers.Count(x => DateTime.Now < x.DateOfBirth.AddYears(18));
                return await context.Init<CalculateFlight>(new CalculateFlight(context.Saga.FlightId, adultCount, childCount));
            }));

        WhenEnter(Ended, eventActivity => eventActivity.Finalize());

        WhenEnter(Canceled, eventActivity => eventActivity
            .Then(context =>
            {
                for (int i = 0; i < context.Saga.Passengers; i++)
                    context.Publish(new UnreserveSeat(context.Saga.FlightId));
            })
            .Finalize());
    }
}