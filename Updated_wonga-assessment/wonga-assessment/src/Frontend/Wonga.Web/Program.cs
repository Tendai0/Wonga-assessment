using Blazored.LocalStorage;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Wonga.Web;
using Wonga.Web.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

// API Gateway base URL (served via nginx proxy in production, direct in dev)
var gatewayBaseUrl = builder.Configuration["ApiSettings:GatewayBaseUrl"]
    ?? "http://localhost:8081";   // fallback updated to new host port

builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(gatewayBaseUrl) });

// Auth & State
builder.Services.AddBlazoredLocalStorage();
builder.Services.AddAuthorizationCore();
builder.Services.AddScoped<AuthenticationStateProvider, JwtAuthStateProvider>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IUserService, UserService>();

await builder.Build().RunAsync();
