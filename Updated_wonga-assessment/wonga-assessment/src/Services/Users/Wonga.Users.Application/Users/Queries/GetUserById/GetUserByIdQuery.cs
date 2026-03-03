using MediatR;

namespace Wonga.Users.Application.Users.Queries.GetUserById;

public sealed record GetUserByIdQuery(Guid UserId) : IRequest<UserDetailsDto>;

public sealed record UserDetailsDto(
    Guid Id,
    string FirstName,
    string LastName,
    string Email,
    DateTime CreatedAt);
