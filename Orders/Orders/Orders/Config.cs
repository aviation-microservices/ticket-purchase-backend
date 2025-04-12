using Core.Marten.Repository;
using Marten.Events.Projections;
using Marten;
using MassTransit;
using Microsoft.Extensions.DependencyInjection;
using Orders.Orders.CancelingOrder;
using Orders.Orders.ConfirmingOrder;
using Orders.Orders.ConfirmingPayment;
using Orders.Orders.StartingOrder;

namespace Orders.Orders;

public static class Config
{
    internal static IServiceCollection AddOrder(this IServiceCollection services) =>
        services.AddRepository<Order>();

    public static void AddCommandHandlers(IBusRegistrationConfigurator services)
    {
        services.AddConsumer<StartOrderHandler>();
        services.AddConsumer<ConfirmOrderHandler>();
        services.AddConsumer<ConfirmPaymentHandler>();
        services.AddConsumer<ConfirmOrderHandler>();
        services.AddConsumer<CancelOrderHandler>();
    }

    internal static void ConfigureOrder(this StoreOptions options)
    {
        options.Projections.Snapshot<Order>(SnapshotLifecycle.Inline);
    }
}