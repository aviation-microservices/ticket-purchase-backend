using Core.Marten.Commands;
using Core.Marten.Repository;
using MassTransit;

namespace Orders.Orders.StartingOrder;

public record StartOrder(
    Guid OrderId,
    Guid UserId,
    Guid FlightId,
    DateTime OrderStartDate,
    decimal Amount,
    Guid Reservation,
    List<string> PassengersInfo
    )
{
    public static StartOrder Create(
        Guid orderId,
        Guid userId,
        Guid flightId,
        DateTime orderStartDate,
        decimal amount,
        Guid reservation,
        List<string> passengersInfo) =>
        new(
            orderId,
            userId,
            flightId,
            orderStartDate,
            amount,
            reservation,
            passengersInfo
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
                context.Message.FlightId,
                context.Message.OrderStartDate,
                context.Message.Amount,
                context.Message.Reservation,
                context.Message.PassengersInfo
            )
        );
    }
}