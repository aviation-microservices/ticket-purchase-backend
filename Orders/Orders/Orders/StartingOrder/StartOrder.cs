using Core.Marten.Commands;
using Core.Marten.Repository;
using MassTransit;

namespace Orders.Orders.StartingOrder;

public record StartOrder(
    Guid OrderId,
    Guid UserId,
    DateTime OrderStartDate,
    decimal Amount,
    Guid Reservation
    )
{
    public static StartOrder Create(
        Guid orderId,
        Guid userId,
        DateTime orderStartDate,
        decimal amount,
        Guid reservation) =>
        new(
            orderId,
            userId,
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
                context.Message.UserId,
                context.Message.OrderStartDate,
                context.Message.Amount,
                context.Message.Reservation
            )
        );
    }
}