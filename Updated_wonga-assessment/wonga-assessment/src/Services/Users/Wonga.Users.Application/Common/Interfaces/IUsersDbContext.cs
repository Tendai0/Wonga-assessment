using Microsoft.EntityFrameworkCore;
using Wonga.Users.Domain.Entities;

namespace Wonga.Users.Application.Common.Interfaces;

public interface IUsersDbContext
{
    DbSet<UserProfile> UserProfiles { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
