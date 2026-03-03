using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Wonga.Auth.Application.Common.Interfaces;
using Wonga.Auth.Infrastructure.Persistence;
using Xunit;

namespace Wonga.Auth.IntegrationTests.Controllers;

public class AuthControllerIntegrationTests : IClassFixture<AuthWebApplicationFactory>
{
    private readonly HttpClient _client;

    public AuthControllerIntegrationTests(AuthWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Register_ValidUser_Returns201()
    {
        // Arrange
        var request = new
        {
            FirstName = "Integration",
            LastName = "Test",
            Email = $"integration-{Guid.NewGuid()}@test.com",
            Password = "Password1"
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/auth/register", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);
    }

    [Fact]
    public async Task Register_DuplicateEmail_Returns409()
    {
        // Arrange
        var email = $"dup-{Guid.NewGuid()}@test.com";
        var request = new
        {
            FirstName = "Dup",
            LastName = "User",
            Email = email,
            Password = "Password1"
        };

        await _client.PostAsJsonAsync("/api/auth/register", request);

        // Act
        var response = await _client.PostAsJsonAsync("/api/auth/register", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Conflict);
    }

    [Fact]
    public async Task Register_InvalidEmail_Returns400()
    {
        // Arrange
        var request = new
        {
            FirstName = "Bad",
            LastName = "Email",
            Email = "not-an-email",
            Password = "Password1"
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/auth/register", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Login_ValidCredentials_ReturnsTokenWith200()
    {
        // Arrange
        var email = $"login-{Guid.NewGuid()}@test.com";
        var password = "Password1";

        await _client.PostAsJsonAsync("/api/auth/register", new
        {
            FirstName = "Login",
            LastName = "Test",
            Email = email,
            Password = password
        });

        // Act
        var loginResp = await _client.PostAsJsonAsync("/api/auth/login", new
        {
            Email = email,
            Password = password
        });

        // Assert
        loginResp.StatusCode.Should().Be(HttpStatusCode.OK);
        var body = await loginResp.Content.ReadFromJsonAsync<LoginResponseDto>();
        body!.Token.Should().NotBeNullOrWhiteSpace();
    }

    [Fact]
    public async Task Login_WrongPassword_Returns401()
    {
        // Arrange
        var email = $"wp-{Guid.NewGuid()}@test.com";
        await _client.PostAsJsonAsync("/api/auth/register", new
        {
            FirstName = "Test",
            LastName = "User",
            Email = email,
            Password = "Password1"
        });

        // Act
        var response = await _client.PostAsJsonAsync("/api/auth/login", new
        {
            Email = email,
            Password = "WrongPassword1"
        });

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }
}

public class AuthWebApplicationFactory : WebApplicationFactory<AuthProgram>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureServices(services =>
        {
            // Replace AuthDbContext with InMemory
            var descriptor = services.SingleOrDefault(
                d => d.ServiceType == typeof(DbContextOptions<AuthDbContext>));
            if (descriptor != null)
                services.Remove(descriptor);

            var dbName = "TestAuthDb_" + Guid.NewGuid();
            services.AddDbContext<AuthDbContext>(options =>
                options.UseInMemoryDatabase(dbName));

            services.AddScoped<IAuthDbContext>(p => p.GetRequiredService<AuthDbContext>());

            // Replace IUserServiceClient with a no-op mock
            var clientDescriptor = services.SingleOrDefault(
                d => d.ServiceType == typeof(IUserServiceClient));
            if (clientDescriptor != null)
                services.Remove(clientDescriptor);

            services.AddScoped<IUserServiceClient, NoOpUserServiceClient>();
        });
    }
}

public class NoOpUserServiceClient : IUserServiceClient
{
    public Task CreateUserProfileAsync(
        Guid id, string firstName, string lastName, string email,
        CancellationToken ct = default) => Task.CompletedTask;
}

public class LoginResponseDto
{
    public string Token { get; set; } = string.Empty;
    public DateTime ExpiresAt { get; set; }
}
