using Core.Marten.Commands;
using Core.Marten.Repository;
using MassTransit;

namespace Users.Users.RemovingUser;

public record RemoveUser(Guid UserId)
{
    public static RemoveUser Create(Guid userId) => new(userId);
}

public class HandleRemoveUser(IRepository<User> userRepository)
    : ICommandHandler<RemoveUser>
{
    public Task Consume(ConsumeContext<RemoveUser> context) =>
        userRepository.GetAndUpdate(
            context.Message.UserId,
            user => user.Remove(context.Message.UserId)
        );
}