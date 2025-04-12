using Core.Marten.Commands;
using Core.Marten.Repository;
using MassTransit;

namespace Orders.Orders.CancelingOrder;

public record CancelOrder(Guid OrderId, OrderStatus Status)
{
    public static CancelOrder Create(
        Guid orderId,
        OrderStatus status
        ) =>
        new(orderId, status);
}


public class CancelOrderHandler(IRepository<Order> orderRepository)
    : ICommandHandler<CancelOrder>
{
    public Task Consume(ConsumeContext<CancelOrder> context) =>
        orderRepository.GetAndUpdate(
            context.Message.OrderId,
            order => order.Cancel(context.Message.Status)
        );
}    
}