using Core.Marten.Events;
using Marten;
using Marten.Events.Aggregation;
using Marten.Events.Projections;
using MassTransit;
using MassTransit.Contracts;
using NetTopologySuite.Triangulate.Tri;
using Orders.Orders.ActualOrderShortInfo;
using Reservations.Reservations.ReservationShortInfo;
using Users.Users.RegisteringUser;
using Users.Users.RemovingUser;

namespace Users.Users.GettingShortUserInfo;

public record ShortUserInfo(Guid Id, string Email, IList<ActualOrderShortInfo> Orders, IList<ReservationShortInfo> Reservations);

public class ShortUserInfoProjection :
    SingleStreamProjection<ShortUserInfo>
{
    public ShortUserInfoProjection()
    {
        DeleteEvent<UserEvent.UserRemoved>();
    }

    public ShortUserInfo Create(UserEvent.UserRegistered started)
    {
        return new ShortUserInfo(started.UserId, started.Email, new List<ActualOrderShortInfo>(), new List<ReservationShortInfo>());
    }
    public void Apply(ActualOrderShortInfo e, ShortUserInfo shortUserInfo) => shortUserInfo.Orders.Add(e);
    public void Apply(ReservationShortInfo e, ShortUserInfo shortUserInfo) => shortUserInfo.Reservations.Add(e);
}

public class ShortUserInfoHandler(IDocumentSession documentSession):
    IEventHandler<ActualOrderShortInfo>,
    IEventHandler<ReservationShortInfo>
{
    public Task Consume(ConsumeContext<ActualOrderShortInfo> context)
    {
        documentSession.Events.Append(context.Message.UserId, context.Message);
        return documentSession.SaveChangesAsync();
    }

    public Task Consume(ConsumeContext<ReservationShortInfo> context)
    {
        documentSession.Events.Append(context.Message.UserId, context.Message);
        return documentSession.SaveChangesAsync();
    }
}