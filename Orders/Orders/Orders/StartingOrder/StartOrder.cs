using Core.Marten.Commands;
using Core.Marten.Repository;
using MassTransit;

namespace Orders.Orders.StartingOrder;

public record StartOrder(
    Guid OrderId,
    DateTime OrderStartDate,
    decimal Amount,
    Guid Reservation
) : OrderEvent
{
    public static StartOrder Create(
        Guid orderId,
        DateTime orderStartDate,
        decimal amount,
        Guid reservation) =>
        new(
            orderId,
            orderStartDate,
            amount,
            reservation
        );
}

public class StartOrderHandler(IRepository<Order> orderRepository)
    : ICommandHandler<StartOrder>
{
    public Task Consume(ConsumeContext<StartOrder> context)
    {
        return orderRepository.Add(
            context.Message.OrderId,
            Order.Start(
                context.Message.OrderId,
                context.Message.OrderStartDate,
                context.Message.Amount,
                context.Message.Reservation
            )
        );
    }
}