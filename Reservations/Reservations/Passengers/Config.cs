using Marten.Events.Projections;
using Marten;
using Microsoft.Extensions.DependencyInjection;
using Core.Marten.Repository;
using MassTransit;
using Reservations.Passengers.AddingPassenger;
using Reservations.Passengers.RemovingPassenger;

namespace Reservations.Passengers
{
    public static class Config
    {
        internal static IServiceCollection AddPassenger(this IServiceCollection services) =>
            services.AddRepository<Passenger>();

        public static void AddCommandHandlers(IBusRegistrationConfigurator services)
        {
            services.AddConsumer<HandleAddPassenger>();
            services.AddConsumer<HandleRemovePassenger>();
        }

        internal static void ConfigurePassenger(this StoreOptions options)
        {
            options.Projections.Snapshot<Passenger>(SnapshotLifecycle.Inline);
        }
    }
}
