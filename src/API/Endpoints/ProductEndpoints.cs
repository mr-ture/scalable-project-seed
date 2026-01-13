using ScalableProjectSeed.Application.DTOs.Products;
using ScalableProjectSeed.Application.Interfaces;

namespace ScalableProjectSeed.API.Endpoints;

/// <summary>
/// Product endpoints using Minimal API pattern
/// </summary>
public static class ProductEndpoints
{
    public static IEndpointRouteBuilder MapProductEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/products")
            .WithTags("Products")
            .WithOpenApi();

        group.MapGet("/", GetAllProducts)
            .WithName("GetAllProducts")
            .WithSummary("Get all products")
            .Produces<IEnumerable<ProductDto>>(200);

        group.MapGet("/{id:guid}", GetProductById)
            .WithName("GetProductById")
            .WithSummary("Get product by ID")
            .Produces<ProductDto>(200)
            .Produces(404);

        group.MapGet("/user/{userId:guid}", GetProductsByUserId)
            .WithName("GetProductsByUserId")
            .WithSummary("Get products by user ID")
            .Produces<IEnumerable<ProductDto>>(200);

        group.MapPost("/", CreateProduct)
            .WithName("CreateProduct")
            .WithSummary("Create a new product")
            .Produces<ProductDto>(201)
            .Produces(400);

        group.MapPut("/{id:guid}", UpdateProduct)
            .WithName("UpdateProduct")
            .WithSummary("Update an existing product")
            .Produces<ProductDto>(200)
            .Produces(404)
            .Produces(400);

        group.MapDelete("/{id:guid}", DeleteProduct)
            .WithName("DeleteProduct")
            .WithSummary("Delete a product")
            .Produces(204)
            .Produces(404);

        return app;
    }

    private static async Task<IResult> GetAllProducts(
        IProductService productService,
        CancellationToken cancellationToken)
    {
        var result = await productService.GetAllProductsAsync(cancellationToken);
        return result.IsSuccess 
            ? Results.Ok(result.Data) 
            : Results.BadRequest(result.Errors);
    }

    private static async Task<IResult> GetProductById(
        Guid id,
        IProductService productService,
        CancellationToken cancellationToken)
    {
        var result = await productService.GetProductByIdAsync(id, cancellationToken);
        return result.IsSuccess 
            ? Results.Ok(result.Data) 
            : Results.NotFound(result.Errors);
    }

    private static async Task<IResult> GetProductsByUserId(
        Guid userId,
        IProductService productService,
        CancellationToken cancellationToken)
    {
        var result = await productService.GetProductsByUserIdAsync(userId, cancellationToken);
        return result.IsSuccess 
            ? Results.Ok(result.Data) 
            : Results.BadRequest(result.Errors);
    }

    private static async Task<IResult> CreateProduct(
        CreateProductDto dto,
        IProductService productService,
        CancellationToken cancellationToken)
    {
        var result = await productService.CreateProductAsync(dto, cancellationToken);
        return result.IsSuccess 
            ? Results.Created($"/api/products/{result.Data!.Id}", result.Data) 
            : Results.BadRequest(result.Errors);
    }

    private static async Task<IResult> UpdateProduct(
        Guid id,
        UpdateProductDto dto,
        IProductService productService,
        CancellationToken cancellationToken)
    {
        dto.Id = id;
        var result = await productService.UpdateProductAsync(dto, cancellationToken);
        return result.IsSuccess 
            ? Results.Ok(result.Data) 
            : Results.BadRequest(result.Errors);
    }

    private static async Task<IResult> DeleteProduct(
        Guid id,
        IProductService productService,
        CancellationToken cancellationToken)
    {
        var result = await productService.DeleteProductAsync(id, cancellationToken);
        return result.IsSuccess 
            ? Results.NoContent() 
            : Results.NotFound(result.Errors);
    }
}
