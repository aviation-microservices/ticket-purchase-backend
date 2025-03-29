using Core.Marten.Aggregate;
using Marten.Schema;
using OpenTelemetry.Trace;
using Users.Users.RegisteringUser;
using static Users.Users.UserEvent;

namespace Users.Users;

public class User
    : Aggregate<UserEvent>
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;

    [UniqueIndex(IndexType = UniqueIndexType.Computed)]
    public string Email { get; set; } = string.Empty;
    public DateTime DateOfBirth { get; set; } = DateTime.Now;
    public string Password { get; set; } = string.Empty;
    public bool SignInUser { get; set; } = false;

    private User(Guid userId, string firstName, string lastName, string email, DateTime dateOfBirth, string password) =>
        Enqueue(
            UserRegistered.Create(
                userId,
                firstName,
                lastName,
                email,
                dateOfBirth,
                password
            )
        );

    public User(){}

    public static User Register(
        Guid userId,
        string firstName,
        string lastName,
        string email,
        DateTime dateOfBirth,
        string password
    ) => new(userId, firstName, lastName, email, dateOfBirth, password);

    public void SignIn(Guid userId, string email, string password) =>
        Enqueue(
            UserSignedIn.Create(
                userId,
                email == Email && password == Password
            )
        );

    public void SignOut(Guid userId) =>
        Enqueue(
            UserSignedOut.Create(userId)
        );

    public void Remove(Guid userId) =>
        Enqueue(
            UserRemoved.Create(userId)
        );

    public override void Apply(UserEvent @event)
    {
        switch (@event)
        {
            case UserRegistered userRegistered:
                Id = userRegistered.UserId;
                FirstName = userRegistered.FirstName;
                LastName = userRegistered.LastName;
                Email = userRegistered.Email;
                Password = userRegistered.Password;
                DateOfBirth = userRegistered.DateOfBirth;
                break;
            case UserSignedIn userSignedIn:
                SignInUser = userSignedIn.LoggedIn;
                break;
            case UserSignedOut:
                SignInUser = false;
                break;
            case UserRemoved:
                IsDeleted = true;
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(@event));
        }
    }
}   