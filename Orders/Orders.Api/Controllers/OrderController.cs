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

    [HttpDelete("{id}/Cancel")]
    public async Task<IActionResult> CancelOrder(Guid id)
    {
        await commandBus.Publish();
        return Ok();
    }

    [HttpGet("{id}/ConfirmOrder")]
    public async Task<IActionResult> ConfirmOrder(Guid id)
    {
        await commandBus.Publish();
        return Ok();
    }

    [HttpGet("{id}/ConfirmPayment")]
    public async Task<IActionResult> ConfirmPaymentOrder(Guid id)
    {
        await commandBus.Publish();
        return Ok();
    }
}
