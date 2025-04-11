namespace Orders.Orders;

public abstract record OrderEvent
{
    public record StartedOrder(
        Guid OrderId,
        DateTime OrderStartDate,
        double Amount,
        Guid Reservation
        ) : OrderEvent
    {
        public static StartedOrder Create(
            Guid orderId,
            DateTime orderStartDate,
            double amount,
            Guid reservation) =>
            new(
                orderId,
                orderStartDate,
                amount,
                reservation
            );
    }

    public record ConfirmedOrder(Guid OrderId) : OrderEvent
    {
        public static ConfirmedOrder Create(Guid orderId) => new(orderId);
    }

    public record ConfirmedPayment(Guid OrderId) : OrderEvent
    {
        public static ConfirmedPayment Create(Guid orderId) => new(orderId);
    }

    public record ConfirmedTickets(Guid OrderId, Guid[] TicketsId) : OrderEvent
    {
        public static ConfirmedTickets Create(Guid orderId, Guid[] ticketsId) => new(orderId, ticketsId);
    }

    public record CanceledOrder(Guid OrderId, OrderStatus Status) : OrderEvent
    {
        public static CanceledOrder Create(Guid orderId, OrderStatus status) => new(orderId, status);
    }
}