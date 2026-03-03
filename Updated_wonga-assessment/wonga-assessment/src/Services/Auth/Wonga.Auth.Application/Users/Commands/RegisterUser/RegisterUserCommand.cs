using MediatR;

namespace Wonga.Auth.Application.Users.Commands.RegisterUser;

public sealed record RegisterUserCommand(
    string FirstName,
    string LastName,
    string Email,
    string Password) : IRequest<RegisterUserResult>;

public sealed record RegisterUserResult(Guid UserId, string Email);
