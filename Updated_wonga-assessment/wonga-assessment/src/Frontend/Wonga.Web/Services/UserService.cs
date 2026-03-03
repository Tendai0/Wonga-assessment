using System.Net.Http.Headers;
using System.Net.Http.Json;
using Blazored.LocalStorage;
using Wonga.Web.Models;

namespace Wonga.Web.Services;

public interface IUserService
{
    Task<UserDetailsDto?> GetCurrentUserAsync();
}

public class UserService : IUserService
{
    private readonly HttpClient _httpClient;
    private readonly ILocalStorageService _localStorage;

    public UserService(HttpClient httpClient, ILocalStorageService localStorage)
    {
        _httpClient = httpClient;
        _localStorage = localStorage;
    }

    public async Task<UserDetailsDto?> GetCurrentUserAsync()
    {
        var token = await _localStorage.GetItemAsync<string>("auth_token");
        if (string.IsNullOrWhiteSpace(token))
            return null;

        // Parse user ID from JWT payload client-side
        var claims = JwtAuthStateProvider.ParseClaimsFromJwt(token);
        if (claims is null) return null;

        var userId = claims.FirstOrDefault(c => c.Type == "sub")?.Value;
        if (string.IsNullOrWhiteSpace(userId))
            return null;

        _httpClient.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", token);

        var response = await _httpClient.GetAsync($"api/users/{userId}");

        if (!response.IsSuccessStatusCode)
            return null;

        return await response.Content.ReadFromJsonAsync<UserDetailsDto>();
    }
}
