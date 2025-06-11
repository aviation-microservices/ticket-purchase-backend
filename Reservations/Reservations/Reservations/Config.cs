using System;
using Core.Marten.Repository;
using Marten.Events.Projections;
using Marten;
using MassTransit;
using Microsoft.Extensions.DependencyInjection;
using Reservations.Reservations.FinalizingReservation;
using Core.Marten.Rabbit;
using Reservations.Reservations.AddingPassenger;
using Reservations.Reservations.RemovingPassenger;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Reservations.Reservations.MakingReservation;
using Reservations.Reservations.CancelingReservation;

namespace Reservations.Reservations
{
    public static class Config
    {
        internal static IServiceCollection AddReservation(this IServiceCollection services) =>
        services
            .AddRepository<Reservation>()
            .AddTransient<ITransformIntoRabbitEvent<Reservation, ReservationShortInfo.ReservationShortInfo>, ReservationShortInfo.ReservationShortInfoTransformer>();


        public static void AddCommandHandlers(IBusRegistrationConfigurator services)
        {
            services.AddConsumer<HandleMakeReservation>();
            services.AddConsumer<HandlePayForReservation>();
            services.AddConsumer<HandleAddPassenger>();
            services.AddConsumer<HandleRemovePassenger>();
            services.AddConsumer<HandleCancelReservation>();
        }

        public static void AddSaga(IBusRegistrationConfigurator services) =>
            services
                .AddSagaStateMachine<ReservationSaga, ReservationSagaSate>()
                .InMemoryRepository();

        internal static void ConfigureReservation(this StoreOptions options)
        {
            options.Projections.Snapshot<Reservation>(SnapshotLifecycle.Inline);
        }
    }
}
