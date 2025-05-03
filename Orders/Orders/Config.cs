using Core.Marten.Rabbit;
using Marten;
using Marten.Events.Daemon.Resiliency;
using Microsoft.Extensions.DependencyInjection;
using Orders.Orders;
using Orders.Orders.ActualOrderShortInfo;

namespace Orders;

public static class Config
{
    public static IServiceCollection AddOrderModule(this IServiceCollection services) =>
        services
            .AddMarten(opt => opt.ConfigureOrder())
            .AddSubscriptionWithServices<RabbitSubscription<Order, ActualOrderShortInfo>>(
                ServiceLifetime.Singleton,
                o => o.FilterIncomingEventsOnStreamType(typeof(Order))
            )
            .AddSubscriptionWithServices<RabbitSubscription>(
                ServiceLifetime.Singleton,
                o => o.FilterIncomingEventsOnStreamType(typeof(Order))
            )
            .AddAsyncDaemon(DaemonMode.HotCold)
            .UseLightweightSessions()
            .UseNpgsqlDataSource()
            .InitializeWith()
            .Services
            .AddOrder();
}