using Core.Marten.Commands;
using MassTransit;

namespace Orders.Payments;

public record MakePayment(Guid OrderId, double Amount);
public record FinishedPayment(Guid OrderId, bool Result);
public class PaymentService : ICommandHandler<MakePayment>
{
    public Task Consume(ConsumeContext<MakePayment> context) =>
        context.Publish(
            new FinishedPayment(context.Message.OrderId, Random.Shared.NextDouble() > 0.2)
        );
}