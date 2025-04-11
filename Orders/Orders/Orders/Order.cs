using Core.Marten.Aggregate;

namespace Orders.Orders;

public class Order : Aggregate<OrderEvent>
{
    public override void Apply(OrderEvent @event)
    {
        throw new NotImplementedException();
    }
}