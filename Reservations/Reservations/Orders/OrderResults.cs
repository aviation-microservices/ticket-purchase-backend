// ReSharper disable once CheckNamespace
namespace Orders.Orders;

public record ConfirmedOrder(Guid OrderId, Guid ReservationId);
public record CanceledOrder(Guid OrderId, Guid ReservationId);