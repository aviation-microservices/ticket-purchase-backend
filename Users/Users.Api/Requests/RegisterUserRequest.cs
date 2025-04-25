using System.Collections.Generic;
using System.Xml.Linq;

namespace Users.Api.Requests;

public record RegisterUserRequest(
    string FirstName,
    string LastName,
    string Email,
    DateTime DateOfBirth,
    string Password
    );