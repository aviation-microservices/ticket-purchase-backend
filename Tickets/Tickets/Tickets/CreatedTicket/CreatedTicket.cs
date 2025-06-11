using Core.Marten.Rabbit;
using System;

namespace Tickets.Tickets.CreatedTicket;

public record CreatedTicket(Guid OrderId, Guid TicketId) : IRabbitEvent;
public class CreatedTicketTransformer() : ITransformIntoRabbitEvent<Ticket, CreatedTicket>
{
    public CreatedTicket Transform(Ticket projection)
    {
        Console.WriteLine("Created ticket");
        return new CreatedTicket(projection.OrderId,projection.Id);
    }
}