using Core.Marten.Commands;
using Marten;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Reservations.Api.Requests;
using Reservations.Reservations;

namespace Reservations.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReservationController(ICommandBus commandBus, IQuerySession querySession) : ControllerBase
    {
        [HttpGet("{id}")]
        public async Task<IActionResult> GetReservation(Guid id)
        {
            return Ok(await querySession.LoadAsync<Reservation>(id));
        }

        [HttpGet]
        public async Task<IActionResult> GetReservations()
        {
            return Ok(await querySession.Query<Reservation>().ToListAsync());
        }

        [HttpPost("Make")]
        public async Task<IActionResult> MakeReservation(MakeReservationRequest request)
        {
            await commandBus.Publish(
                Reservations.MakingReservation.MakeReservation.Create(
                    Guid.NewGuid(),
                    request.ReservationDate
                )
            );
            return Ok();
        }

        [HttpPost("{id}/Pay")]
        public async Task<IActionResult> PayForReservation(Guid id)
        {
            try
            {
                var reservation = await querySession.LoadAsync<Reservation>(id);

                if (reservation == null)
                {
                    return NotFound($"Reservation with ID {id} not found");
                }

                var command = Reservations.PayingForReservation.PayForReservation.Create(reservation.Id);
                await commandBus.Publish(command);

                return Ok();
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
    }
}
