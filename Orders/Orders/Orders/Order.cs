using Core.Marten.Aggregate;
using static Orders.Orders.OrderEvent;

namespace Orders.Orders;

public class Order : Aggregate<OrderEvent>
{
    public DateTime OrderStartDate { get; set; } = DateTime.Now;
    public decimal Amount { get; set; } = decimal.Zero;
    public Guid Reservation { get; set; }
    public OrderStatus Status { get; set; } = OrderStatus.Started;

    private Order(Guid orderId, DateTime orderStartDate, decimal amount, Guid reservation) =>
        Enqueue(
            OrderStarted.Create(
                orderId,
                orderStartDate,
                amount,
                reservation
            )
        );

    public Order() { }

    public static Order Start(
        Guid orderId,
        DateTime orderStartDate,
        decimal amount,
        Guid reservation
    ) => new(orderId, orderStartDate, amount, reservation);

    public void Confirm() =>
        Enqueue(
            OrderConfirmed.Create(Id)
        );
    public void ConfirmPayment() =>
        Enqueue(
            OrderPaymentConfirmed.Create(Id)
        );
    public void ConfirmTickets(Guid[] ticketsId) =>
        Enqueue(
            OrderTicketsConfirmed.Create(Id, ticketsId)
        );
    public void Cancel(OrderStatus status) =>
        Enqueue(
            OrderCanceled.Create(Id, status)
        );


    public override void Apply(OrderEvent @event)
    {
        switch (@event)
        {
            case OrderStarted orderStarted:
                Id = orderStarted.OrderId;
                OrderStartDate = orderStarted.OrderStartDate;
                Amount = orderStarted.Amount;
                Reservation = orderStarted.Reservation;
                Status = OrderStatus.Started;
                break;
            case OrderConfirmed:
                Status = OrderStatus.OrderConfirmed;
                break;
            case OrderPaymentConfirmed:
                Status = OrderStatus.PaymentConfirmed;
                break;
            case OrderTicketsConfirmed:
                Status = OrderStatus.TicketsCreated;
                break;
            case OrderCanceled orderCanceled:
                Status = orderCanceled.Status;
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(@event));
        }
    }
}