using JasperFx.Core.Reflection;

namespace Users.Users;

public abstract record UserEvent
{
    public record UserRegistered(
        Guid UserId,
        string FirstName,
        string LastName,
        string Email,
        DateTime DateOfBirth,
        string Password
    ) : UserEvent
    {
        public static UserRegistered Create(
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

    public record UserSignedIn(
        Guid UserId,
        bool LoggedIn
    ) : UserEvent
    {
        public static UserSignedIn Create(
            Guid userId,
            bool loggedIn) =>
            new(
                userId,
                loggedIn
            );
    }

    public record UserSignedOut(
           Guid UserId
    ) : UserEvent
    {
        public static UserSignedOut Create(Guid userId) =>
            new(userId);
    }

    public record UserRemoved(
        Guid UserId
    ) : UserEvent
    {
        public static UserRemoved Create(Guid userId) =>
            new(userId);
    }
}