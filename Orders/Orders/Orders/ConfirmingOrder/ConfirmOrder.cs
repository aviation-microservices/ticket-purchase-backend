using Core.Marten.Commands;
using Core.Marten.Repository;
using MassTransit;

namespace Orders.Orders.ConfirmingOrder;

public record ConfirmOrder(Guid OrderId)
{
    public static ConfirmOrder Create(Guid orderId) =>
        new(orderId);
}


public class ConfirmOrderHandler(IRepository<Order> orderRepository)
    : ICommandHandler<ConfirmOrder>
{
    public Task Consume(ConsumeContext<ConfirmOrder> context) =>
        orderRepository.GetAndUpdate(
            context.Message.OrderId,
            order => order.Confirm()
        );
}