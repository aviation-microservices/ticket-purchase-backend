using Marten.Events.Projections;
using Marten;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Reservations.Passengers
{
    public static class Config
    {
        internal static IServiceCollection AddPassenger(this IServiceCollection services) =>
            services.AddRepository<Passenger>();

        internal static void ConfigurePassenger(this StoreOptions options)
        {
            options.Projections.Snapshot<Passenger>(SnapshotLifecycle.Inline);
        }
    }
}
