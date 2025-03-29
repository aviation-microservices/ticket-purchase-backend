using Core.Marten.Repository;
using Marten.Events.Projections;
using Marten;
using MassTransit;
using Microsoft.Extensions.DependencyInjection;
using Flights.Airplanes.AddingAirplane;

namespace Flights.Airplanes;

public static class Config
{
    internal static IServiceCollection AddAirplane(this IServiceCollection services) =>
        services.AddRepository<Airplane>();

    public static void AddCommandHandlers(IBusRegistrationConfigurator services)
    {
        services.AddConsumer<HandleAddAirplane>();
    }

    internal static void ConfigureAirplane(this StoreOptions options)
    {
        options.Projections.Snapshot<Airplane>(SnapshotLifecycle.Inline);
    }
}   