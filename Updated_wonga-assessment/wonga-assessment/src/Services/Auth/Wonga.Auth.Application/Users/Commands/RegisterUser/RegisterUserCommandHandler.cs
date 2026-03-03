using MediatR;
using Microsoft.EntityFrameworkCore;
using Wonga.Auth.Application.Common.Interfaces;
using Wonga.Auth.Domain.Entities;

namespace Wonga.Auth.Application.Users.Commands.RegisterUser;

public sealed class RegisterUserCommandHandler : IRequestHandler<RegisterUserCommand, RegisterUserResult>
{
    private readonly IAuthDbContext _context;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IUserServiceClient _userServiceClient;

    public RegisterUserCommandHandler(
        IAuthDbContext context,
        IPasswordHasher passwordHasher,
        IUserServiceClient userServiceClient)
    {
        _context = context;
        _passwordHasher = passwordHasher;
        _userServiceClient = userServiceClient;
    }

    public async Task<RegisterUserResult> Handle(RegisterUserCommand request, CancellationToken cancellationToken)
    {
        var existingUser = await _context.AuthUsers
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Email == request.Email.ToLowerInvariant(), cancellationToken);

        if (existingUser is not null)
            throw new InvalidOperationException($"A user with email '{request.Email}' already exists.");

        var userId = Guid.NewGuid();
        var passwordHash = _passwordHasher.Hash(request.Password);
        var authUser = AuthUser.Create(userId, request.Email, passwordHash);

        _context.AuthUsers.Add(authUser);
        await _context.SaveChangesAsync(cancellationToken);

        // Notify User Service to create profile (inter-service HTTP call)
        await _userServiceClient.CreateUserProfileAsync(
            userId,
            request.FirstName,
            request.LastName,
            request.Email,
            cancellationToken);

        return new RegisterUserResult(authUser.Id, authUser.Email);
    }
}
