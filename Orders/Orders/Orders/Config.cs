using Core.Marten.Repository;
using Marten.Events.Projections;
using Marten;
using MassTransit;
using Microsoft.Extensions.DependencyInjection;

namespace Orders.Orders;

public static class Config
{
    internal static IServiceCollection AddOrder(this IServiceCollection services) =>
        services.AddRepository<Order>();

    public static void AddCommandHandlers(IBusRegistrationConfigurator services)
    {
    }

    internal static void ConfigureOrder(this StoreOptions options)
    {
        options.Projections.Snapshot<Order>(SnapshotLifecycle.Inline);
    }
}