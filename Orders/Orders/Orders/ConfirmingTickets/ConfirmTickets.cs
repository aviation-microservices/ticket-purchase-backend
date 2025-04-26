using Core.Marten.Commands;
using Core.Marten.Repository;
using MassTransit;
using Orders.Orders.StartingOrder;

namespace Orders.Orders.ConfirmingTickets;

public record ConfirmTickets(
    Guid OrderId,
    Guid[] TicketsId
)
{
    public static ConfirmTickets Create(
        Guid orderId,
        Guid[] ticketsId) =>
        new(
            orderId,
            ticketsId
        );
}


public class ConfirmTicketsHandler(IRepository<Order> orderRepository)
    : ICommandHandler<ConfirmTickets>
{
    public Task Consume(ConsumeContext<ConfirmTickets> context) =>
        orderRepository.GetAndUpdate(
            context.Message.OrderId,
            order => order.ConfirmTickets(context.Message.TicketsId)
        );
}