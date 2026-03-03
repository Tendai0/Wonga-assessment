using System.Net.Http.Json;
using Wonga.Auth.Application.Common.Interfaces;

namespace Wonga.Auth.Infrastructure.Services;

public class UserServiceClient : IUserServiceClient
{
    private readonly HttpClient _httpClient;

    public UserServiceClient(HttpClient httpClient) => _httpClient = httpClient;

    public async Task CreateUserProfileAsync(
        Guid id, string firstName, string lastName, string email,
        CancellationToken ct = default)
    {
        var payload = new { id, firstName, lastName, email };
        var response = await _httpClient.PostAsJsonAsync("/api/users", payload, ct);
        response.EnsureSuccessStatusCode();
    }
}
