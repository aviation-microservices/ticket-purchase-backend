using Core.Marten.Commands;
using MassTransit;
using Microsoft.AspNetCore.Mvc;
using Reservations2.Api.Requests;

namespace Reservations2.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PassengerController(ICommandBus commandBus) : ControllerBase
    {

        [HttpPost("Add")]
        public async Task<IActionResult> AddPassenger1(AddPassengerRequest request)
        {
            Guid id = Guid.NewGuid();
            await commandBus.Publish(
                Reservations.Reservations.AddingPassenger.AddPassenger.Create(
                    id,
                    request.ReservationId,
                    request.FirstName,
                    request.LastName,
                    request.DateOfBirth,
                    request.Seat
                )
            );
            Console.WriteLine($"Adding passenger: {id}");
            return Ok(id);
        }
        
        [HttpDelete("{reservationId},{id}")]
        public async Task<IActionResult> RemovePassenger1(Guid id, Guid reservationId)
        {
            await commandBus.Send(
                Reservations.Reservations.RemovingPassenger.RemovePassenger.Create(id,reservationId)
            );
            Console.WriteLine($"Removing passenger: {id}");
            return Ok(id);
        }
    }
}
