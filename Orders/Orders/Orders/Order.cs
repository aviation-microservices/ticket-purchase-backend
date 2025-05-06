using Core.Marten.Aggregate;
using static Orders.Orders.OrderEvent;

namespace Orders.Orders;

public class Order : Aggregate<OrderEvent>
{
    public DateTime OrderStartDate { get; set; } = DateTime.Now;
    public Guid UserId { get; set; } = Guid.Empty;
    public Guid FlightId { get; set; } = Guid.Empty;
    public decimal Amount { get; set; } = decimal.Zero;
    public Guid Reservation { get; set; }
    public OrderStatus Status { get; set; } = OrderStatus.Started;
    public List<string> PassengersInfo { get; set; }
    public Guid[] TicketsId { get; set; }

    private Order(Guid orderId, Guid userId, Guid flightId, DateTime orderStartDate, decimal amount,
        Guid reservation, List<string> passengersInfo) =>
        Enqueue(
            OrderStarted.Create(
                orderId,
                userId,
                flightId,
                orderStartDate,
                amount,
                reservation,
                passengersInfo
            )
        );

    public Order() { }

    public static Order Start(
        Guid orderId,
        Guid userId,
        Guid flightId,
        DateTime orderStartDate,
        decimal amount,
        Guid reservation,
        List<string> passengersInfo
    ) => new(orderId, userId, flightId, orderStartDate, amount, reservation, passengersInfo);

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

    public void Complete() =>
        Enqueue(
            OrderCompleted.Create(Id)
        );


    public override void Apply(OrderEvent @event)
    {
        switch (@event)
        {
            case OrderStarted orderStarted:
                Id = orderStarted.OrderId;
                UserId = orderStarted.UserId;
                OrderStartDate = orderStarted.OrderStartDate;
                Amount = orderStarted.Amount;
                Reservation = orderStarted.Reservation;
                Status = OrderStatus.Started;
                FlightId = orderStarted.FlightId;
                PassengersInfo = orderStarted.PassengersInfo;
                break;
            case OrderConfirmed:
                Status = OrderStatus.OrderConfirmed;
                break;
            case OrderPaymentConfirmed:
                Status = OrderStatus.PaymentConfirmed;
                break;
            case OrderTicketsConfirmed orderTicketsConfirmed:
                Status = OrderStatus.TicketsCreated;
                TicketsId = orderTicketsConfirmed.TicketsId;
                break;
            case OrderCanceled orderCanceled:
                Status = orderCanceled.Status;
                break;
        }
    }
}