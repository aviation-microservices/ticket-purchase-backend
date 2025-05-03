using Core.Marten.Rabbit;
using Marten;
using Marten.Events;
using Marten.Events.Daemon.Resiliency;
using MassTransit;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Tickets.Tickets;
using Tickets.Tickets.CreatedTicket;

namespace Tickets;

public static class Config
{
    public static IServiceCollection AddUserModule(this IServiceCollection services) =>
        services
            .AddMarten(opt => opt.ConfigureTicket())
            .AddSubscriptionWithServices<RabbitSubscription<Ticket, CreatedTicket>>(
                ServiceLifetime.Singleton,
                o => o.FilterIncomingEventsOnStreamType(typeof(Ticket))
            )
            .AddAsyncDaemon(DaemonMode.HotCold)
            .UseLightweightSessions()
            .UseNpgsqlDataSource()
            .InitializeWith()
            .Services
            .AddTicket();
}