using Core.Marten.Rabbit;

namespace Tickets.Tickets.CreatedTicket;

public record CreatedTicket() : IRabbitEvent;
public class CreatedTicketTransformer() : ITransformIntoRabbitEvent<Ticket, CreatedTicket>
{
    public CreatedTicket Transform(Ticket projection)
    {
        return new CreatedTicket();
    }
}