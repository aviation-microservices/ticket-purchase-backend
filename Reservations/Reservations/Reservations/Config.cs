using System;
using Core.Marten.Repository;
using Marten.Events.Projections;
using Marten;
using MassTransit;
using Microsoft.Extensions.DependencyInjection;
using Reservations.Reservations.FinalizingReservation;

namespace Reservations.Reservations
{
    public static class Config
    {
        internal static IServiceCollection AddReservation(this IServiceCollection services) =>
        services.AddRepository<Reservation>();

        public static void AddCommandHandlers(IBusRegistrationConfigurator services)
        {
            services.AddConsumer<HandleMakeReservation>();
            services.AddConsumer<HandlePayForReservation>();
        }

        internal static void ConfigureReservation(this StoreOptions options)
        {
            options.Projections.Snapshot<Reservation>(SnapshotLifecycle.Inline);
        }
    }
}
