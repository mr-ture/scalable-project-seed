using ScalableProjectSeed.Core.Entities;

namespace ScalableProjectSeed.Core.Interfaces;

/// <summary>
/// Product-specific repository interface for custom queries
/// </summary>
public interface IProductRepository : IRepository<Product>
{
    Task<IEnumerable<Product>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<IEnumerable<Product>> GetInStockProductsAsync(CancellationToken cancellationToken = default);
}
