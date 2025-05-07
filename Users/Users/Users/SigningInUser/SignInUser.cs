using Core.Marten.Commands;
using Core.Marten.Rabbit;
using Core.Marten.Repository;
using Marten;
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

public record SignInUserResponse(Guid UserId) : IRabbitEvent;

public class HandleSignInUser(IRepository<User> userRepository, IQuerySession querySession)
    : ICommandHandler<SignInUser>
{
    public async Task Consume(ConsumeContext<SignInUser> context)
    {
        var oldVersion = userRepository.Find(context.Message.UserId, default).Result?.Version;

        var version = await userRepository.GetAndUpdate(
            context.Message.UserId,
            user => user.SignIn(
                context.Message.UserId,
                context.Message.Email,
                context.Message.Password
            )
        );
        if (oldVersion != null && oldVersion != version)
        {
            await context.RespondAsync(new SignInUserResponse(context.Message.UserId));
        }
    }
}