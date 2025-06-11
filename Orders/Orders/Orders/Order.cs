using Core.Marten.Aggregate;
using static Orders.Orders.OrderEvent;

namespace Orders.Orders;

public class Order : Aggregate<OrderEvent>
{
    public DateTime OrderStartDate { get; set; } = DateTime.Now;
    public Guid UserId { get; set; } = Guid.Empty;
    public Guid FlightId { get; set; } = Guid.Empty;
    public double Amount { get; set; }
    public Guid Reservation { get; set; }
    public OrderStatus Status { get; set; } = OrderStatus.Started;
    public string[] PassengersInfo { get; set; }
    public Guid[] TicketsId { get; set; }

    private Order(Guid orderId, Guid userId, Guid flightId, DateTime orderStartDate, double amount,
        Guid reservation, string[] passengersInfo) =>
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
        double amount,
        Guid reservation,
        string[] passengersInfo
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
    public void Cancel(OrderStatus status)
    {
        if(status != OrderStatus.Started) return;
        Enqueue(
            OrderCanceled.Create(Id, status)
        );
    }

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
                Status = Status == OrderStatus.TicketsCreated ? OrderStatus.ConfirmedAll : OrderStatus.PaymentConfirmed;
                break;
            case OrderTicketsConfirmed orderTicketsConfirmed:
                Status = Status == OrderStatus.PaymentConfirmed ? OrderStatus.ConfirmedAll : OrderStatus.TicketsCreated;
                TicketsId = orderTicketsConfirmed.TicketsId;
                break;
            case OrderCanceled orderCanceled:
                Status = orderCanceled.Status;
                break;
            case OrderCompleted:
                Status = OrderStatus.Completed;
                break;
        }
    }
}