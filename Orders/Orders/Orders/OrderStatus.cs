namespace Orders.Orders;

public enum OrderStatus
{
    Started,
    ConfirmedOrder, 
    ConfirmedPayment,
    TicketCreated,
    OrderCancelByUser,
    OrderCancelByPayment,
    OrderCancelByOther,
}