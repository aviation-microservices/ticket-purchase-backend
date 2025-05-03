using Core.Marten.Rabbit;
using Marten;
using Marten.Events.Daemon.Resiliency;
using Microsoft.Extensions.DependencyInjection;
using Reservations.Reservations;
using Reservations.Reservations.Passengers;
using Reservations.Reservations.ReservationShortInfo;

namespace Reservations
{
    public static class Config
    {
        public static IServiceCollection AddReservationsModule(this IServiceCollection services) =>
        services
            .AddMarten(opt => {
                opt.ConfigureReservation();
            })
            .AddSubscriptionWithServices<RabbitSubscription<Reservation, ReservationShortInfo>>(
                ServiceLifetime.Singleton,
                o => o.FilterIncomingEventsOnStreamType(typeof(Reservation))
            )
            .AddSubscriptionWithServices<RabbitSubscription>(
                ServiceLifetime.Singleton,
                o => o.FilterIncomingEventsOnStreamType(typeof(Reservation))
            )
            .AddAsyncDaemon(DaemonMode.HotCold)
            .UseLightweightSessions()
            .UseNpgsqlDataSource()
            .InitializeWith()
            .Services
            .AddReservation();
    }
}
