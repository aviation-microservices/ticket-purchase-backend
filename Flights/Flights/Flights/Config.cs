using Core.Marten.Repository;
using Marten.Events.Projections;
using Marten;
using MassTransit;
using Microsoft.Extensions.DependencyInjection;
using Flights.Flights.AddingFlight;
using Flights.Flights.RemovingFlight;
using Flights.Flights.ReservingSeat;
using Flights.Flights.UnreservingSeat;
using Flights.Flights.CalculateFlight;
using Marten.Events.Aggregation;
using Flights.Flights.FlightStatistics;
using Flights.Flights.Subscriptions;
using JasperFx.Core;
using Flights.Flights.EditingFlight;

namespace Flights.Flights;

public static class Config
{
    internal static IServiceCollection AddFlight(this IServiceCollection services) =>
        services
            .AddRepository<Flight>()
            .AddSingleton<FlightSubscription>()
            .AddSingleton<FlightStatisticsSubscription>();

    public static void AddCommandHandlers(IBusRegistrationConfigurator services)
    {
        services.AddConsumer<HandleAddFlight>();
        services.AddConsumer<HandleRemoveFlight>();
        services.AddConsumer<HandleReserveSeat>();
        services.AddConsumer<HandleUnreserveSeat>();
        services.AddConsumer<HandleUnreserveSeat>();
        services.AddConsumer<HandlerEditFlight>();
    }

    public static void AddQueryHandlers(IBusRegistrationConfigurator services)
    {
        services.AddConsumer<CalculateFlightHandler>();
    }

    internal static void ConfigureFlight(this StoreOptions options, IServiceProvider sp)
    {
        options.Projections.Snapshot<Flight>(SnapshotLifecycle.Inline);
        options.Projections.Add<FlightStatisticsProjection>(ProjectionLifecycle.Inline);
        options.Projections.Subscribe(sp.GetService<FlightSubscription>(),
            conf => conf.FilterIncomingEventsOnStreamType(typeof(Flight)));
        options.Projections.Subscribe(sp.GetService<FlightStatisticsSubscription>(),
            conf => conf.FilterIncomingEventsOnStreamType(typeof(FlightStatistics.FlightStatistics)));

    }
}