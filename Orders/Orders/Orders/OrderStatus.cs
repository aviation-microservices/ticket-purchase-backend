namespace Orders.Orders;

public enum OrderStatus
{
    Started,
    OrderConfirmed,
    PaymentConfirmed,
    TicketsCreated,
    ConfirmedAll,
    Completed,
    OrderCancelByUser,
    OrderCancelByPayment,
    OrderCancelByOther,
}