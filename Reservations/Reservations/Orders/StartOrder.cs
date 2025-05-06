using Core.Marten.Commands;
using Core.Marten.Repository;
using MassTransit;

// ReSharper disable once CheckNamespace
namespace Orders.Orders;

public record StartOrder(
    Guid OrderId,
    Guid UserId,
    DateTime OrderStartDate,
    decimal Amount,
    Guid Reservation,
    List<string> PassengersInfo
    )
{
    public static StartOrder Create(
        Guid orderId,
        Guid userId,
        DateTime orderStartDate,
        decimal amount,
        Guid reservation,
        List<string> passengersInfo) =>
        new(
            orderId,
            userId,
            orderStartDate,
            amount,
            reservation,
            passengersInfo
        );
}