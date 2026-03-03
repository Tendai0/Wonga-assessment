using MediatR;

namespace Wonga.Users.Application.Users.Commands.CreateUser;

public sealed record CreateUserCommand(
    Guid Id,
    string FirstName,
    string LastName,
    string Email) : IRequest<CreateUserResult>;

public sealed record CreateUserResult(Guid UserId);
