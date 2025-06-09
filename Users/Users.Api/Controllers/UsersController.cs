using Core.Marten.Commands;
using Marten;
using Marten.Events;
using MassTransit;
using Microsoft.AspNetCore.Mvc;
using Users.Api.Requests;
using Users.Users;
using Users.Users.GettingShortUserInfo;
using Users.Users.RemovingUser;
using Users.Users.SigningInUser;

namespace Users.Api.Controllers;
    
[ApiController]
[Route("api/[controller]")]
public class UsersController(ICommandBus commandBus, IQuerySession querySession) : ControllerBase
{

    [HttpGet("{id}")]
    public async Task<IActionResult> GetUser(Guid id)
    {
        return Ok(await querySession.LoadAsync<User>(id));
    }

    [HttpGet("{id}/ShortUserInfo")]
    public async Task<IActionResult> GetShortUserInfo(Guid id)
    {
        return Ok(await querySession.LoadAsync<ShortUserInfo>(id));
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> RemoveUser(Guid id)
    {
        await commandBus.Publish(
            Users.RemovingUser.RemoveUser.Create(id)
        );
        return Ok();
    }
    
    [HttpGet("{id}/Logout")]
    public async Task<IActionResult> SignOutUser(Guid id)
    {
        await commandBus.Publish(
            Users.SigningOutUser.SignOutUser.Create(id)
        );
        return Ok();
    }


    [HttpPost("Register")]
    public async Task<IActionResult> RegisterUser(RegisterUserRequest request)
    {
        var id = Guid.NewGuid();
        await commandBus.Publish(
            Users.RegisteringUser.RegisterUser.Create(
                id,
                request.FirstName,
                request.LastName,
                request.Email,
                request.DateOfBirth,
                request.Password
            )
        );
        return Ok(id);
    }
    
    [HttpPost("SignIn")]
    public async Task<IActionResult> SignInUser(SignInUserRequest request)
    {
        try
        {
            var response = await commandBus.Request<SignInUser, SignInUserResponse>(
                Users.SigningInUser.SignInUser.Create(
                    querySession.Query<User>().First(u => u.Email == request.Email).Id,
                    request.Email,
                    request.Password
                )
            );
            return Ok(response.Message);

        }
        catch
        {
            return Unauthorized();
        }
    }
}
