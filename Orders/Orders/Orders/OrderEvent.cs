namespace Orders.Orders;

public abstract record OrderEvent
{
    public record OrderStarted(
        Guid OrderId,
        Guid UserId,
        Guid FlightId,
        DateTime OrderStartDate,
        decimal Amount,
        Guid Reservation,
        List<string> PassengersInfo) : OrderEvent
    {
        public static OrderStarted Create(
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