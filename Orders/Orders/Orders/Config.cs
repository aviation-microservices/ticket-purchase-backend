using Core.Marten.Repository;
using Marten.Events.Projections;
using Marten;
using MassTransit;
using Microsoft.Extensions.DependencyInjection;
using Orders.Orders.ActualOrderShortInfo;
using Orders.Orders.CancelingOrder;
using Orders.Orders.ConfirmingOrder;
using Orders.Orders.ConfirmingPayment;
using Orders.Orders.StartingOrder;
using Core.Marten.Rabbit;
using Orders.Orders.CompletingOrder;
using Orders.Orders.ConfirmingTickets;

namespace Orders.Orders;

public static class Config
{
    internal static IServiceCollection AddOrder(this IServiceCollection services) =>
        services
            .AddRepository<Order>()
            .AddSingleton(x => x.GetRequiredService<IQuerySession>())
            .AddTransient<ITransformIntoRabbitEvent<Order, ActualOrderShortInfo.ActualOrderShortInfo>, ActualOrderShortInfoTransformer>();

    public static void AddCommandHandlers(IBusRegistrationConfigurator services)
    {
        services.AddConsumer<StartOrderHandler>();
        services.AddConsumer<ConfirmOrderHandler>();
        services.AddConsumer<ConfirmPaymentHandler>();
        services.AddConsumer<ConfirmOrderHandler>();
        services.AddConsumer<ConfirmTicketsHandler>();
        services.AddConsumer<CancelOrderHandler>();
        services.AddConsumer<CompleteOrderHandler>();
    }

    public static void AddSaga(IBusRegistrationConfigurator services) =>
        services
            .AddSagaStateMachine<OrderSaga, OrderSagaSate>()
            .InMemoryRepository();

    internal static void ConfigureOrder(this StoreOptions options)
    {
        options.Projections.Snapshot<Order>(SnapshotLifecycle.Inline);
    }
}