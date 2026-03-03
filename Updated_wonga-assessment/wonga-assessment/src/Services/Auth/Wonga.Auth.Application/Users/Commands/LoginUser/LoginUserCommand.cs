using MediatR;

namespace Wonga.Auth.Application.Users.Commands.LoginUser;

public sealed record LoginUserCommand(
    string Email,
    string Password) : IRequest<LoginUserResult>;

public sealed record LoginUserResult(string Token, DateTime ExpiresAt);
