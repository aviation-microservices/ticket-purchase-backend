using Core.Marten.Repository;
using Marten.Events.Projections;
using Marten;
using MassTransit;
using Microsoft.Extensions.DependencyInjection;
using Flights.Flights.AddingFlight;
using Flights.Flights.RemovingFlight;

namespace Flights.Flights;

public static class Config
{
    internal static IServiceCollection AddFlight(this IServiceCollection services) =>
        services.AddRepository<Flight>();

    public static void AddCommandHandlers(IBusRegistrationConfigurator services)
    {
        services.AddConsumer<HandleAddFlight>();
        services.AddConsumer<HandleRemoveFlight>();
    }

    internal static void ConfigureFlight(this StoreOptions options)
    {
        options.Projections.Snapshot<Flight>(SnapshotLifecycle.Inline);
    }
}