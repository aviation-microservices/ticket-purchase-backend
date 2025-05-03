using Core.Marten.Rabbit;
using Marten.Linq.Parsing.Operators;

namespace Orders.Orders.ActualOrderShortInfo;

public record ActualOrderShortInfo(Guid OrderId, Guid UserId, decimal Amount, OrderStatus OrderStatus): IRabbitEvent;

public class ActualOrderShortInfoTransformer : ITransformIntoRabbitEvent<Order, ActualOrderShortInfo>
{
    public ActualOrderShortInfo Transform(Order projection) =>
        new(
            OrderId: projection.Id,
            UserId: projection.UserId,
            Amount: projection.Amount,
            OrderStatus: projection.Status
        );
}