using Core.Marten.Commands;
using Core.Marten.Repository;
using MassTransit;
using Orders.Orders.CancelingOrder;

namespace Orders.Orders.CompleteOrder;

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