using MediatR;
using Microsoft.EntityFrameworkCore;
using Wonga.Users.Application.Common.Interfaces;

namespace Wonga.Users.Application.Users.Queries.GetUserById;

public sealed class GetUserByIdQueryHandler : IRequestHandler<GetUserByIdQuery, UserDetailsDto>
{
    private readonly IUsersDbContext _context;

    public GetUserByIdQueryHandler(IUsersDbContext context) => _context = context;

    public async Task<UserDetailsDto> Handle(GetUserByIdQuery request, CancellationToken cancellationToken)
    {
        var user = await _context.UserProfiles
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == request.UserId, cancellationToken);

        if (user is null)
            throw new KeyNotFoundException($"User with ID '{request.UserId}' was not found.");

        return new UserDetailsDto(user.Id, user.FirstName, user.LastName, user.Email, user.CreatedAt);
    }
}
