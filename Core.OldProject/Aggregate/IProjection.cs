namespace Core.OldProject.Aggregate;

public interface IProjection
{
    void Apply(object @event);
}
public interface IProjection<in TEvent> : IProjection where TEvent : class
{
    void Apply(TEvent @event);

    void IProjection.Apply(object @event)
    {
        if (@event is TEvent typedEvent)
            Apply(typedEvent);
    }
}