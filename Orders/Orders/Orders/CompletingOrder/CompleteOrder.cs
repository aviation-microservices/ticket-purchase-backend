using Core.Marten.Commands;
using Core.Marten.Repository;
using MassTransit;

namespace Orders.Orders.CompletingOrder;

public record CompleteOrder(Guid OrderId)
{
    public static CompleteOrder Create(Guid orderId) => new(orderId);
}

public class CompleteOrderHandler(IRepository<Order> orderRepository)
    : ICommandHandler<CompleteOrder>
{
    public Task Consume(ConsumeContext<CompleteOrder> context) =>
        orderRepository.GetAndUpdate(
            context.Message.OrderId,
            order => order.Complete()
        );
}