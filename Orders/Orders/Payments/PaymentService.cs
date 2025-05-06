using Core.Marten.Commands;
using MassTransit;

namespace Orders.Payments;

public record MakePayment(Guid OrderId, decimal Amount);
public record FinishedPayment(Guid OrderId, bool Result);
public class PaymentService : ICommandHandler<MakePayment>
{
    public Task Consume(ConsumeContext<MakePayment> context) =>
        context.Publish(
            new FinishedPayment(context.Message.OrderId, Random.Shared.Next() % 2 == 0)
        );
}