using Core.Marten.Commands;
using Core.Marten.Repository;
using MassTransit;
using Orders.Orders.ConfirmingTickets;

namespace Orders.Orders.ConfirmingPayment;

public record ConfirmPayment(Guid OrderId)
{
    public static ConfirmPayment Create(Guid orderId) => new(orderId);
}

public class ConfirmPaymentHandler(IRepository<Order> orderRepository)
    : ICommandHandler<ConfirmPayment>
{
    public Task Consume(ConsumeContext<ConfirmPayment> context) =>
        orderRepository.GetAndUpdate(
            context.Message.OrderId,
            order => order.ConfirmPayment()
        );
}