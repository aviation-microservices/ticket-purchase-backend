using Core.Marten.Rabbit;
using Marten;
using Marten.Events;
using MassTransit;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Flights.Airplanes;
using Flights.Flights;
using Marten.Events.Daemon.Resiliency;

namespace Flights;

public static class Config
{
    public static void AddCommandHandlers(IBusRegistrationConfigurator cfg)
    {
        Airplanes.Config.AddCommandHandlers(cfg);
        Flights.Config.AddCommandHandlers(cfg);
        Flights.Config.AddQueryHandlers(cfg);
    }

    public static IServiceCollection AddAirplaneModule(this IServiceCollection services) =>
        services
            .AddMarten(opt => opt.ConfigureAirplane())
            .AddAsyncDaemon(DaemonMode.HotCold)
            .UseLightweightSessions()
            .UseNpgsqlDataSource()
            .InitializeWith()
            .Services
            .AddAirplane();

    public static IServiceCollection AddFlightModule(this IServiceCollection services) =>
        services
            .AddMarten(opt => opt.ConfigureFlight())
            .AddAsyncDaemon(DaemonMode.HotCold)
            .UseLightweightSessions()
            .UseNpgsqlDataSource()
            .InitializeWith()
            .Services
            .AddFlight();
}