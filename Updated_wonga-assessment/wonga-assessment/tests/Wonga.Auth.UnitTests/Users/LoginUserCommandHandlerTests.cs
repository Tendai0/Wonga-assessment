using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Moq;
using Wonga.Auth.Application.Common.Interfaces;
using Wonga.Auth.Application.Users.Commands.LoginUser;
using Wonga.Auth.Domain.Entities;
using Wonga.Auth.Infrastructure.Persistence;
using Xunit;

namespace Wonga.Auth.UnitTests.Users;

public class LoginUserCommandHandlerTests
{
    private readonly AuthDbContext _context;
    private readonly Mock<IPasswordHasher> _passwordHasherMock;
    private readonly Mock<IJwtTokenGenerator> _jwtTokenGeneratorMock;
    private readonly LoginUserCommandHandler _handler;

    public LoginUserCommandHandlerTests()
    {
        var options = new DbContextOptionsBuilder<AuthDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new AuthDbContext(options);
        _passwordHasherMock = new Mock<IPasswordHasher>();
        _jwtTokenGeneratorMock = new Mock<IJwtTokenGenerator>();

        _jwtTokenGeneratorMock
            .Setup(x => x.GenerateToken(It.IsAny<Guid>(), It.IsAny<string>()))
            .Returns("mock.jwt.token");

        _handler = new LoginUserCommandHandler(
            _context,
            _passwordHasherMock.Object,
            _jwtTokenGeneratorMock.Object);
    }

    [Fact]
    public async Task Handle_ValidCredentials_ShouldReturnToken()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var user = AuthUser.Create(userId, "test@example.com", "hashed_password");
        _context.AuthUsers.Add(user);
        await _context.SaveChangesAsync();

        _passwordHasherMock
            .Setup(x => x.Verify("Password1", "hashed_password"))
            .Returns(true);

        var command = new LoginUserCommand("test@example.com", "Password1");

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Token.Should().Be("mock.jwt.token");
        result.ExpiresAt.Should().BeAfter(DateTime.UtcNow);
    }

    [Fact]
    public async Task Handle_WrongPassword_ShouldThrowUnauthorizedException()
    {
        // Arrange
        var user = AuthUser.Create(Guid.NewGuid(), "user@example.com", "correct_hash");
        _context.AuthUsers.Add(user);
        await _context.SaveChangesAsync();

        _passwordHasherMock
            .Setup(x => x.Verify(It.IsAny<string>(), It.IsAny<string>()))
            .Returns(false);

        var command = new LoginUserCommand("user@example.com", "WrongPassword");

        // Act & Assert
        var act = async () => await _handler.Handle(command, CancellationToken.None);
        await act.Should().ThrowAsync<UnauthorizedAccessException>()
            .WithMessage("*Invalid email or password*");
    }

    [Fact]
    public async Task Handle_NonExistentUser_ShouldThrowUnauthorizedException()
    {
        // Arrange
        var command = new LoginUserCommand("nobody@example.com", "Password1");

        _passwordHasherMock
            .Setup(x => x.Verify(It.IsAny<string>(), It.IsAny<string>()))
            .Returns(false);

        // Act & Assert
        var act = async () => await _handler.Handle(command, CancellationToken.None);
        await act.Should().ThrowAsync<UnauthorizedAccessException>();
    }
}
