using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Moq;
using Wonga.Auth.Application.Common.Interfaces;
using Wonga.Auth.Application.Users.Commands.RegisterUser;
using Wonga.Auth.Infrastructure.Persistence;
using Xunit;

namespace Wonga.Auth.UnitTests.Users;

public class RegisterUserCommandHandlerTests
{
    private readonly AuthDbContext _context;
    private readonly Mock<IPasswordHasher> _passwordHasherMock;
    private readonly Mock<IUserServiceClient> _userServiceClientMock;
    private readonly RegisterUserCommandHandler _handler;

    public RegisterUserCommandHandlerTests()
    {
        var options = new DbContextOptionsBuilder<AuthDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new AuthDbContext(options);
        _passwordHasherMock = new Mock<IPasswordHasher>();
        _userServiceClientMock = new Mock<IUserServiceClient>();

        _passwordHasherMock
            .Setup(x => x.Hash(It.IsAny<string>()))
            .Returns("hashed_password_123");

        _userServiceClientMock
            .Setup(x => x.CreateUserProfileAsync(
                It.IsAny<Guid>(),
                It.IsAny<string>(),
                It.IsAny<string>(),
                It.IsAny<string>(),
                It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        _handler = new RegisterUserCommandHandler(
            _context,
            _passwordHasherMock.Object,
            _userServiceClientMock.Object);
    }

    [Fact]
    public async Task Handle_ValidCommand_ShouldCreateUser()
    {
        // Arrange
        var command = new RegisterUserCommand(
            "John", "Doe", "john@example.com", "Password1");

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Email.Should().Be("john@example.com");
        result.UserId.Should().NotBeEmpty();
    }

    [Fact]
    public async Task Handle_ValidCommand_ShouldPersistUserToDatabase()
    {
        // Arrange
        var command = new RegisterUserCommand(
            "Jane", "Smith", "jane@example.com", "Password1");

        // Act
        await _handler.Handle(command, CancellationToken.None);

        // Assert
        var savedUser = await _context.AuthUsers.FirstOrDefaultAsync(u => u.Email == "jane@example.com");
        savedUser.Should().NotBeNull();
        savedUser!.Email.Should().Be("jane@example.com");
    }

    [Fact]
    public async Task Handle_ValidCommand_ShouldHashPassword()
    {
        // Arrange
        var command = new RegisterUserCommand(
            "John", "Doe", "john2@example.com", "Password1");

        // Act
        await _handler.Handle(command, CancellationToken.None);

        // Assert
        _passwordHasherMock.Verify(x => x.Hash("Password1"), Times.Once);
    }

    [Fact]
    public async Task Handle_ValidCommand_ShouldNotifyUserService()
    {
        // Arrange
        var command = new RegisterUserCommand(
            "John", "Doe", "john3@example.com", "Password1");

        // Act
        await _handler.Handle(command, CancellationToken.None);

        // Assert
        _userServiceClientMock.Verify(
            x => x.CreateUserProfileAsync(
                It.IsAny<Guid>(), "John", "Doe", "john3@example.com",
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task Handle_DuplicateEmail_ShouldThrowInvalidOperationException()
    {
        // Arrange
        var command = new RegisterUserCommand(
            "John", "Doe", "duplicate@example.com", "Password1");

        await _handler.Handle(command, CancellationToken.None);

        // Act & Assert
        var act = async () => await _handler.Handle(command, CancellationToken.None);
        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("*duplicate@example.com*");
    }
}
