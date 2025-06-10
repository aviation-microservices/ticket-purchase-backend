using Core.Marten.Commands;
using Core.Marten.Repository;
using MassTransit;
using Microsoft.Extensions.Logging;

namespace Users.Users.RegisteringUser;

public record RegisterUser(
    Guid UserId,
    string FirstName,
    string LastName,
    string Email,
    DateTime DateOfBirth,
    string Password
)
{
    public static RegisterUser Create(
        Guid userId,
        string firstName,
        string lastName,
        string email,
        DateTime dateOfBirth,
        string password) =>
        new(
            userId,
            firstName,
            lastName,
            email,
            dateOfBirth,
            password
        );
}

public class HandleRegisterUser(IRepository<User> userRepository, ILogger<HandleRegisterUser> logger) 
    : ICommandHandler<RegisterUser>
{
    public Task Consume(ConsumeContext<RegisterUser> context)
    {
        try
        {
            return userRepository.Add(
                context.Message.UserId,
                User.Register(
                    context.Message.UserId,
                    context.Message.FirstName,
                    context.Message.LastName,
                    context.Message.Email,
                    context.Message.DateOfBirth,
                    context.Message.Password
                )
            );
        }
        catch (Exception ex)
        {
            logger.Log(LogLevel.Information, ex.Message);
            return Task.CompletedTask;
        }
    }
}