using Marten;
using Marten.Events;
using MassTransit;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Flights.Airplanes;

namespace Flights;

public static class Config
{
    public static IServiceCollection AddAirplaneModule(this IServiceCollection services) =>
        services
            .AddMarten(opt => opt.ConfigureAirplane())
            .UseLightweightSessions()
            .UseNpgsqlDataSource()
            .InitializeWith()
            .Services
            .AddAirplane();
}