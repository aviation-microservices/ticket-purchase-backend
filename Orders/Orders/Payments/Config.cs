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

namespace Orders.Payments;

public static class Config
{
    public static void AddCommandHandlersPayments(IBusRegistrationConfigurator services)
    {
        services.AddConsumer<PaymentService>();
    }
}