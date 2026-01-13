using ScalableProjectSeed.Core.Entities;

namespace ScalableProjectSeed.Core.Interfaces;

/// <summary>
/// User-specific repository interface for custom queries
/// Follows ISP by extending base repository with specific needs
/// </summary>
public interface IUserRepository : IRepository<User>
{
    Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default);
    Task<IEnumerable<User>> GetActiveUsersAsync(CancellationToken cancellationToken = default);
}
