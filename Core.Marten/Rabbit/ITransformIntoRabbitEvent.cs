using Core.Marten.Aggregate;

namespace Core.Marten.Rabbit;

public interface ITransformIntoRabbitEvent<in TProjection, out TEvent>
where TEvent: IRabbitEvent
where TProjection : IProjection
{
    TEvent Transform(TProjection projection);
}