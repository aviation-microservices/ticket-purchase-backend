using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Core.Marten.Commands;
using Marten;
using Reservations.Passengers.AddingPassenger;
using Reservations.Api.Requests;
using MassTransit;

namespace Reservations.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PassengerController(ICommandBus commandBus, IQuerySession querySession) : ControllerBase
    {

        [HttpPost("Add")]
        public async Task<IActionResult> AddPassenger(AddPassengerRequest request)
        {
            Guid id = Guid.NewGuid();
            await commandBus.Publish(
                Passengers.AddingPassenger.AddPassenger.Create(
                    id,
                    request.FirstName,
                    request.LastName,
                    request.DateOfBirth,
                    request.Seat
                )
            );
            Console.WriteLine($"Adding passenger: {id}");
            return Ok($"Adding passenger: {id}");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> RemovePassenger(Guid id)
        {
            await commandBus.Send(
                Passengers.RemovingPassenger.RemovePassenger.Create(id)
            );
            Console.WriteLine($"Removing passenger: {id}");
            return Ok($"Removing passenger: {id}");
        }
    }
}
