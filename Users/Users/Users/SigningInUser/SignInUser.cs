using Core.Marten.Commands;
using Core.Marten.Repository;
using MassTransit;

namespace Users.Users.SigningInUser;

public record SignInUser(
    Guid UserId,
    string Email,
    string Password
)
{
    public static SignInUser Create(
        Guid userId,
        string email,
        string password) =>
        new(
            userId,
            email,
            password
        );
}
public class HandleSignInUser(IRepository<User> userRepository)
    : ICommandHandler<SignInUser>
{
    public Task Consume(ConsumeContext<SignInUser> context) =>
        userRepository.GetAndUpdate(
            context.Message.UserId,
            user => user.SignIn(
                context.Message.UserId,
                context.Message.Email,
                context.Message.Password
            )
        );
}