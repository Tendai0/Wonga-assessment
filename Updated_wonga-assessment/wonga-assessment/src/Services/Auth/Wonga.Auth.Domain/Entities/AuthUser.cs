using Wonga.Auth.Domain.Common;

namespace Wonga.Auth.Domain.Entities;

public class AuthUser : BaseEntity
{
    public string Email { get; private set; } = string.Empty;
    public string PasswordHash { get; private set; } = string.Empty;

    private AuthUser() { }

    public static AuthUser Create(Guid id, string email, string passwordHash)
    {
        if (string.IsNullOrWhiteSpace(email))
            throw new ArgumentException("Email cannot be empty.", nameof(email));
        if (string.IsNullOrWhiteSpace(passwordHash))
            throw new ArgumentException("Password hash cannot be empty.", nameof(passwordHash));

        return new AuthUser
        {
            Id = id,
            Email = email.ToLowerInvariant(),
            PasswordHash = passwordHash
        };
    }

    public void UpdatePasswordHash(string newHash)
    {
        PasswordHash = newHash;
        SetUpdated();
    }
}
