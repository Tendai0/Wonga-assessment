using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Wonga.Users.Application.Users.Commands.CreateUser;
using Wonga.Users.Application.Users.Queries.GetUserById;
using Wonga.Users.Infrastructure.Persistence;
using Xunit;

namespace Wonga.Users.UnitTests.Users;

public class GetUserByIdQueryHandlerTests
{
    private readonly UsersDbContext _context;
    private readonly GetUserByIdQueryHandler _handler;
    private readonly CreateUserCommandHandler _createHandler;

    public GetUserByIdQueryHandlerTests()
    {
        var options = new DbContextOptionsBuilder<UsersDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new UsersDbContext(options);
        _handler = new GetUserByIdQueryHandler(_context);
        _createHandler = new CreateUserCommandHandler(_context);
    }

    [Fact]
    public async Task Handle_ExistingUser_ShouldReturnUserDetails()
    {
        // Arrange
        var userId = Guid.NewGuid();
        await _createHandler.Handle(
            new CreateUserCommand(userId, "Alice", "Wonder", "alice@example.com"),
            CancellationToken.None);

        // Act
        var result = await _handler.Handle(new GetUserByIdQuery(userId), CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Id.Should().Be(userId);
        result.FirstName.Should().Be("Alice");
        result.LastName.Should().Be("Wonder");
        result.Email.Should().Be("alice@example.com");
    }

    [Fact]
    public async Task Handle_NonExistentUser_ShouldThrowKeyNotFoundException()
    {
        // Arrange
        var query = new GetUserByIdQuery(Guid.NewGuid());

        // Act & Assert
        var act = async () => await _handler.Handle(query, CancellationToken.None);
        await act.Should().ThrowAsync<KeyNotFoundException>();
    }

    [Fact]
    public async Task CreateUser_ShouldPersistProfileCorrectly()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var command = new CreateUserCommand(userId, "Bob", "Builder", "bob@example.com");

        // Act
        var result = await _createHandler.Handle(command, CancellationToken.None);

        // Assert
        result.UserId.Should().Be(userId);
        var profile = await _context.UserProfiles.FindAsync(userId);
        profile.Should().NotBeNull();
        profile!.Email.Should().Be("bob@example.com");
    }
}
