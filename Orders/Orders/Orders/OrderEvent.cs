namespace Orders.Orders;

public abstract record OrderEvent
{
    public record OrderStarted(
        Guid OrderId,
        Guid UserId,
        DateTime OrderStartDate,
        decimal Amount,
        Guid Reservation
        ) : OrderEvent
    {
        public static OrderStarted Create(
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

    public record OrderConfirmed(Guid OrderId) : OrderEvent
    {
        public static OrderConfirmed Create(Guid orderId) => new(orderId);
    }

    public record OrderPaymentConfirmed(Guid OrderId) : OrderEvent
    {
        public static OrderPaymentConfirmed Create(Guid orderId) => new(orderId);
    }

    public record OrderTicketsConfirmed(Guid OrderId, Guid[] TicketsId) : OrderEvent
    {
        public static OrderTicketsConfirmed Create(Guid orderId, Guid[] ticketsId) => new(orderId, ticketsId);
    }

    public record OrderCanceled(Guid OrderId, OrderStatus Status) : OrderEvent
    {
        public static OrderCanceled Create(Guid orderId, OrderStatus status) => new(orderId, status);
    }

    public record OrderCompleted(Guid OrderId) : OrderEvent
    {
        public static OrderCompleted Create(Guid orderId) => new(orderId);
    }
}