using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Core.Marten.Commands;
using Marten;
using Reservations.Api.Requests;
using MassTransit;
using Reservations.Reservations;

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
                Reservations.AddingPassenger.AddPassenger.Create(
                    id,
                    request.ReservationId,
                    request.FirstName,
                    request.LastName,
                    request.DateOfBirth,
                    request.Seat
                )
            );
            Console.WriteLine($"Adding passenger: {id}");
            return Ok($"Adding passenger: {id}");
        }

        [HttpDelete("{reservationId:guid},{id:guid}")]
        public async Task<IActionResult> RemovePassenger(Guid id, Guid reservationId)
        {
            await commandBus.Send(
                Reservations.RemovingPassenger.RemovePassenger.Create(id,reservationId)
            );
            Console.WriteLine($"Removing passenger: {id}");
            return Ok($"Removing passenger: {id}");
        }
    }
}
