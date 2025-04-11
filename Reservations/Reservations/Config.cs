using Marten;
using Microsoft.Extensions.DependencyInjection;
using Reservations.Passengers;
using Reservations.Reservations;

namespace Reservations
{
    public static class Config
    {
        public static IServiceCollection AddReservationModule(this IServiceCollection services) =>
        services
            .AddMarten(opt => {
                opt.ConfigurePassenger();
                opt.ConfigureReservation();
            })
            .UseLightweightSessions()
            .UseNpgsqlDataSource()
            .InitializeWith()
            .Services
            .AddPassenger()
            .AddReservation();
    }


}
