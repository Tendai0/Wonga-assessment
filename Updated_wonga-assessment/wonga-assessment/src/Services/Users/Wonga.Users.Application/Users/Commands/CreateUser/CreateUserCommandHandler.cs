using MediatR;
using Wonga.Users.Application.Common.Interfaces;
using Wonga.Users.Domain.Entities;

namespace Wonga.Users.Application.Users.Commands.CreateUser;

public sealed class CreateUserCommandHandler : IRequestHandler<CreateUserCommand, CreateUserResult>
{
    private readonly IUsersDbContext _context;

    public CreateUserCommandHandler(IUsersDbContext context) => _context = context;

    public async Task<CreateUserResult> Handle(CreateUserCommand request, CancellationToken cancellationToken)
    {
        var profile = UserProfile.Create(request.Id, request.FirstName, request.LastName, request.Email);
        _context.UserProfiles.Add(profile);
        await _context.SaveChangesAsync(cancellationToken);
        return new CreateUserResult(profile.Id);
    }
}
