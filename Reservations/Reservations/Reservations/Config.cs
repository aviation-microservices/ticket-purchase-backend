using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Core.Marten.Repository;
using Marten.Events.Projections;
using Marten;
using MassTransit;
using Microsoft.Extensions.DependencyInjection;

namespace Reservations.Reservations
{
    public static class Config
    {
        internal static IServiceCollection AddReservation(this IServiceCollection services) =>
        services.AddRepository<Reservation>();

        internal static void ConfigureReservation(this StoreOptions options)
        {
            options.Projections.Snapshot<Reservation>(SnapshotLifecycle.Inline);
        }
    }
}
