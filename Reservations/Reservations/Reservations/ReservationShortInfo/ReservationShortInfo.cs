using Core.Marten.Rabbit;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Reservations.Reservations.ReservationShortInfo;

public record ReservationShortInfo(Guid ReservationId, Guid UserId, DateTime Date,int PassengersCount) : IRabbitEvent;

public class ReservationShortInfoTransformer : ITransformIntoRabbitEvent<Reservation, ReservationShortInfo>
{
    public ReservationShortInfo Transform(Reservation projection) =>
        new (
            ReservationId: projection.Id,
            UserId: projection.UserId,
            Date: projection.ReservationDate,
            PassengersCount: projection.PassengerIds.Count
        );

}