namespace Orders.Orders;

public enum OrderStatus
{
    Started,
    OrderConfirmed,
    PaymentConfirmed,
    TicketsCreated,
    OrderCancelByUser,
    OrderCancelByPayment,
    OrderCancelByOther,
}