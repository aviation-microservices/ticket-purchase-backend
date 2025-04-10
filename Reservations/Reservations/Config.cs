using Marten;
using Marten.Events;
using MassTransit;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Reservations.Reservations;

namespace Reservations
{
    public static class Config
    {
        public static IServiceCollection AddReservationModule(this IServiceCollection services) =>
        services
            .AddMarten(opt => opt.ConfigureReservation())
            .UseLightweightSessions()
            .UseNpgsqlDataSource()
            .InitializeWith()
            .Services
            .AddReservation();
    }
}
