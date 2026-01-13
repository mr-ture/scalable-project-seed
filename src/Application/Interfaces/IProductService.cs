using ScalableProjectSeed.Application.DTOs.Common;
using ScalableProjectSeed.Application.DTOs.Products;

namespace ScalableProjectSeed.Application.Interfaces;

/// <summary>
/// Product service interface following ISP
/// </summary>
public interface IProductService
{
    Task<Result<ProductDto>> CreateProductAsync(CreateProductDto dto, CancellationToken cancellationToken = default);
    Task<Result<ProductDto>> GetProductByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<IEnumerable<ProductDto>>> GetAllProductsAsync(CancellationToken cancellationToken = default);
    Task<Result<ProductDto>> UpdateProductAsync(UpdateProductDto dto, CancellationToken cancellationToken = default);
    Task<Result<bool>> DeleteProductAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<IEnumerable<ProductDto>>> GetProductsByUserIdAsync(Guid userId, CancellationToken cancellationToken = default);
}
