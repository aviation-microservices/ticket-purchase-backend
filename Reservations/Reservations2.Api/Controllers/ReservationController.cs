using Core.Marten.Commands;
using Marten;
using Microsoft.AspNetCore.Mvc;
using Reservations.Reservations;
using Reservations2.Api.Requests;

namespace Reservations2.Api.Controllers
{
    [ApiController] 
    [Route("api/[controller]")]
    public class ReservationController(ICommandBus commandBus, IQuerySession querySession) : ControllerBase
    {
        [HttpGet("{id}")]
        public async Task<IActionResult> GetReservation(Guid id)
        {
            var result = await querySession.LoadAsync<Reservation>(id);
            return Ok(result);
        }

        [HttpGet]
        public async Task<IActionResult> GetReservations()
        {
            var result = await querySession.Query<Reservation>().ToListAsync();
            return Ok(result);
        }
            
        [HttpPost("Make")]
        public async Task<IActionResult> MakeReservation(MakeReservationRequest request)
            {
            Guid id = Guid.NewGuid();
            await commandBus.Publish(
                Reservations.Reservations.MakingReservation.MakeReservation.Create(
                    id,
                    request.ReservationDate,
                    request.UserId,
                    request.FlightId
                )
            );
            return Ok(id);
        }


         
        [HttpPost("{id}/Finalize")]
        public async Task<IActionResult> FinalizeReservation(Guid id)
        {
            try
            {
                var reservation = await querySession.LoadAsync<Reservation>(id);

                if (reservation == null)
                {
                    return NotFound(id);
                }

                await commandBus.Publish(
                    Reservations.Reservations.FinalizingReservation.FinalizeReservation.Create(
                        reservation.Id
                    )
                );


                Console.WriteLine($"Finalizing reservation: {reservation.Id}");
                return Ok(new { reservationId = reservation.Id, orderId = reservation.Id  });
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> CancelingReservations(Guid id)
        {
            await commandBus.Publish(
                Reservations.Reservations.CancelingReservation.CancelingReservation.Create(id)
                );
            return Ok();
        }
    }
}
