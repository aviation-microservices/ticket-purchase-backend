using Marten;
using Marten.Events;
using MassTransit;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Flights.Airplanes;
using Flights.Flights;

namespace Flights;

public static class Config
{
    public static void AddCommandHandlers(IBusRegistrationConfigurator cfg)
    {
        Airplanes.Config.AddCommandHandlers(cfg);
        Flights.Config.AddCommandHandlers(cfg);
    }

    public static IServiceCollection AddAirplaneModule(this IServiceCollection services) =>
        services
            .AddMarten(opt => opt.ConfigureAirplane())
            .UseLightweightSessions()
            .UseNpgsqlDataSource()
            .InitializeWith()
            .Services
            .AddAirplane();

    public static IServiceCollection AddFlightModule(this IServiceCollection services) =>
        services
            .AddMarten(opt => opt.ConfigureFlight())
            .UseLightweightSessions()
            .UseNpgsqlDataSource()
            .InitializeWith()
            .Services
            .AddFlight();
}