using Microsoft.EntityFrameworkCore;
using Wonga.Auth.Domain.Entities;

namespace Wonga.Auth.Application.Common.Interfaces;

public interface IAuthDbContext
{
    DbSet<AuthUser> AuthUsers { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
