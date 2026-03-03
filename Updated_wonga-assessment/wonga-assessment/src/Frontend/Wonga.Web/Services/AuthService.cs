using System.Net.Http.Json;
using Blazored.LocalStorage;
using Microsoft.AspNetCore.Components.Authorization;
using Wonga.Web.Models;

namespace Wonga.Web.Services;

public interface IAuthService
{
    Task<(bool success, string? error)> RegisterAsync(RegisterRequest request);
    Task<(bool success, string? error)> LoginAsync(LoginRequest request);
    Task LogoutAsync();
}

public class AuthService : IAuthService
{
    private readonly HttpClient _httpClient;
    private readonly ILocalStorageService _localStorage;
    private readonly AuthenticationStateProvider _authStateProvider;

    public AuthService(
        HttpClient httpClient,
        ILocalStorageService localStorage,
        AuthenticationStateProvider authStateProvider)
    {
        _httpClient = httpClient;
        _localStorage = localStorage;
        _authStateProvider = authStateProvider;
    }

    public async Task<(bool success, string? error)> RegisterAsync(RegisterRequest request)
    {
        try
        {
            var response = await _httpClient.PostAsJsonAsync("api/auth/register", new
            {
                request.FirstName,
                request.LastName,
                request.Email,
                request.Password
            });

            if (response.IsSuccessStatusCode)
                return (true, null);

            var errorBody = await response.Content.ReadFromJsonAsync<ErrorResponse>();
            return (false, errorBody?.Error ?? "Registration failed. Please try again.");
        }
        catch (Exception ex)
        {
            return (false, $"An error occurred: {ex.Message}");
        }
    }

    public async Task<(bool success, string? error)> LoginAsync(LoginRequest request)
    {
        try
        {
            var response = await _httpClient.PostAsJsonAsync("api/auth/login", new
            {
                request.Email,
                request.Password
            });

            if (!response.IsSuccessStatusCode)
            {
                var errorBody = await response.Content.ReadFromJsonAsync<ErrorResponse>();
                return (false, errorBody?.Error ?? "Invalid email or password.");
            }

            var loginResponse = await response.Content.ReadFromJsonAsync<LoginResponse>();
            if (loginResponse?.Token is null)
                return (false, "Login failed: no token received.");

            await _localStorage.SetItemAsync("auth_token", loginResponse.Token);
            ((JwtAuthStateProvider)_authStateProvider).NotifyAuthStateChanged();

            return (true, null);
        }
        catch (Exception ex)
        {
            return (false, $"An error occurred: {ex.Message}");
        }
    }

    public async Task LogoutAsync()
    {
        await _localStorage.RemoveItemAsync("auth_token");
        ((JwtAuthStateProvider)_authStateProvider).NotifyAuthStateChanged();
    }
}

internal class ErrorResponse
{
    public string? Error { get; set; }
}
