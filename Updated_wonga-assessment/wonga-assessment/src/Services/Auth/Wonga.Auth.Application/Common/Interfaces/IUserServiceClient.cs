namespace Wonga.Auth.Application.Common.Interfaces;

public interface IUserServiceClient
{
    Task CreateUserProfileAsync(Guid id, string firstName, string lastName, string email, CancellationToken ct = default);
}
