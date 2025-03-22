using Core.Marten.Commands;
using Core.Marten.Repository;
using MassTransit;

namespace Users.Users.SigningOutUser;

public record SignOutUser(Guid UserId)
{
    public static SignOutUser Create(Guid userId) => new(userId);
}

public class HandleSignOutUser(IRepository<User> userRepository)
    : ICommandHandler<SignOutUser>
{
    public Task Consume(ConsumeContext<SignOutUser> context) =>
        userRepository.GetAndUpdate(
            context.Message.UserId,
            user => user.SignOut(context.Message.UserId)
        );
}