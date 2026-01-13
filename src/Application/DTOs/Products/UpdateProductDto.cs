namespace ScalableProjectSeed.Application.DTOs.Products;

/// <summary>
/// DTO for updating a product
/// </summary>
public class UpdateProductDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int Stock { get; set; }
}
