using Core.Marten.Rabbit;

namespace Tickets.Tickets.CreatedTicket;

public record CreatedTicket(Guid OrderId, Guid TicketId) : IRabbitEvent;
public class CreatedTicketTransformer() : ITransformIntoRabbitEvent<Ticket, CreatedTicket>
{
    public CreatedTicket Transform(Ticket projection)
    {
        return new CreatedTicket(projection.OrderId,projection.Id);
    }
}