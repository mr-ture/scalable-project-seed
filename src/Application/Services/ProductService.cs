using FluentValidation;
using ScalableProjectSeed.Application.DTOs.Common;
using ScalableProjectSeed.Application.DTOs.Products;
using ScalableProjectSeed.Application.Interfaces;
using ScalableProjectSeed.Core.Entities;
using ScalableProjectSeed.Core.Interfaces;

namespace ScalableProjectSeed.Application.Services;

/// <summary>
/// Product service implementation following SRP
/// </summary>
public class ProductService : IProductService
{
    private readonly IProductRepository _productRepository;
    private readonly IUserRepository _userRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IValidator<CreateProductDto> _createValidator;

    public ProductService(
        IProductRepository productRepository,
        IUserRepository userRepository,
        IUnitOfWork unitOfWork,
        IValidator<CreateProductDto> createValidator)
    {
        _productRepository = productRepository;
        _userRepository = userRepository;
        _unitOfWork = unitOfWork;
        _createValidator = createValidator;
    }

    public async Task<Result<ProductDto>> CreateProductAsync(CreateProductDto dto, CancellationToken cancellationToken = default)
    {
        try
        {
            // Validate
            var validationResult = await _createValidator.ValidateAsync(dto, cancellationToken);
            if (!validationResult.IsValid)
            {
                return Result<ProductDto>.Failure(validationResult.Errors.Select(e => e.ErrorMessage).ToList());
            }

            // Check if user exists
            var userExists = await _userRepository.ExistsAsync(dto.UserId, cancellationToken);
            if (!userExists)
            {
                return Result<ProductDto>.Failure("User not found");
            }

            // Create product
            var product = new Product
            {
                Name = dto.Name,
                Description = dto.Description,
                Price = dto.Price,
                Stock = dto.Stock,
                UserId = dto.UserId
            };

            await _productRepository.AddAsync(product, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return Result<ProductDto>.Success(MapToDto(product), "Product created successfully");
        }
        catch (Exception ex)
        {
            return Result<ProductDto>.Failure($"Error creating product: {ex.Message}");
        }
    }

    public async Task<Result<ProductDto>> GetProductByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        try
        {
            var product = await _productRepository.GetByIdAsync(id, cancellationToken);
            if (product == null)
            {
                return Result<ProductDto>.Failure("Product not found");
            }

            return Result<ProductDto>.Success(MapToDto(product));
        }
        catch (Exception ex)
        {
            return Result<ProductDto>.Failure($"Error retrieving product: {ex.Message}");
        }
    }

    public async Task<Result<IEnumerable<ProductDto>>> GetAllProductsAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            var products = await _productRepository.GetAllAsync(cancellationToken);
            var productDtos = products.Select(MapToDto);
            return Result<IEnumerable<ProductDto>>.Success(productDtos);
        }
        catch (Exception ex)
        {
            return Result<IEnumerable<ProductDto>>.Failure($"Error retrieving products: {ex.Message}");
        }
    }

    public async Task<Result<ProductDto>> UpdateProductAsync(UpdateProductDto dto, CancellationToken cancellationToken = default)
    {
        try
        {
            var product = await _productRepository.GetByIdAsync(dto.Id, cancellationToken);
            if (product == null)
            {
                return Result<ProductDto>.Failure("Product not found");
            }

            product.Name = dto.Name;
            product.Description = dto.Description;
            product.Price = dto.Price;
            product.Stock = dto.Stock;

            await _productRepository.UpdateAsync(product, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return Result<ProductDto>.Success(MapToDto(product), "Product updated successfully");
        }
        catch (Exception ex)
        {
            return Result<ProductDto>.Failure($"Error updating product: {ex.Message}");
        }
    }

    public async Task<Result<bool>> DeleteProductAsync(Guid id, CancellationToken cancellationToken = default)
    {
        try
        {
            var product = await _productRepository.GetByIdAsync(id, cancellationToken);
            if (product == null)
            {
                return Result<bool>.Failure("Product not found");
            }

            await _productRepository.DeleteAsync(id, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return Result<bool>.Success(true, "Product deleted successfully");
        }
        catch (Exception ex)
        {
            return Result<bool>.Failure($"Error deleting product: {ex.Message}");
        }
    }

    public async Task<Result<IEnumerable<ProductDto>>> GetProductsByUserIdAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        try
        {
            var products = await _productRepository.GetByUserIdAsync(userId, cancellationToken);
            var productDtos = products.Select(MapToDto);
            return Result<IEnumerable<ProductDto>>.Success(productDtos);
        }
        catch (Exception ex)
        {
            return Result<IEnumerable<ProductDto>>.Failure($"Error retrieving products: {ex.Message}");
        }
    }

    // Helper method
    private static ProductDto MapToDto(Product product)
    {
        return new ProductDto
        {
            Id = product.Id,
            Name = product.Name,
            Description = product.Description,
            Price = product.Price,
            Stock = product.Stock,
            UserId = product.UserId,
            CreatedAt = product.CreatedAt,
            UpdatedAt = product.UpdatedAt
        };
    }
}
