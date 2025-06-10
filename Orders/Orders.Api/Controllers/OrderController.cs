using Core.Marten.Commands;
using Marten;
using Marten.Internal.Sessions;
using MassTransit;
using Microsoft.AspNetCore.Mvc;
using Orders.Orders;

namespace Orders.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrderController(ICommandBus commandBus, IQuerySession querySession) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetOrders()
    {
        return Ok(await querySession.Query<Order>().ToListAsync());
    }

    [HttpGet("{reservationId}")]
    public async Task<IActionResult> GetOrdersByReservation([FromQuery] Guid reservationId)
    {
        return Ok(await querySession.Query<Order>().FirstAsync(x => x.Reservation == reservationId));
    }

    [HttpGet("{id}/Cancel")]
    public async Task<IActionResult> CancelOrder(Guid id)
    {
        await commandBus.Publish(
            Orders.CancelingOrder.CancelOrder.Create(
                Guid.NewGuid(),
                OrderStatus.OrderCancelByUser
            )
        );
        return Ok();
    }

    [HttpGet("{id}/ConfirmOrder")]
    public async Task<IActionResult> ConfirmOrder(Guid id)
    {
        await commandBus.Publish(
            Orders.ConfirmingOrder.ConfirmOrder.Create(
                id
            )
        );
        return Ok();
    }

    [HttpGet("{id}/CompleteOrder")]
    public async Task<IActionResult> CompleteOrder(Guid id)
    {
        await commandBus.Publish(
            Orders.CompletingOrder.CompleteOrder.Create(
                id
            )
        );
        return Ok();
    }
}
