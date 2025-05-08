using Core.Marten.Commands;
using Core.Marten.Repository;
using MassTransit;

// ReSharper disable once CheckNamespace
namespace Orders.Orders.StartingOrder;

public record StartOrder(
    Guid OrderId,
    Guid UserId,
    Guid FlightId,
    DateTime OrderStartDate,
    double Amount,
    Guid Reservation,
    List<string> PassengersInfo
    )
{
    public static StartOrder Create(
        Guid orderId,
        Guid userId,
        Guid flightId,
        DateTime orderStartDate,
        double amount,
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