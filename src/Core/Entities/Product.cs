namespace ScalableProjectSeed.Core.Entities;

/// <summary>
/// Product domain entity - example entity
/// </summary>
public class Product : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int Stock { get; set; }
    public Guid UserId { get; set; }
    
    // Navigation properties
    public User? User { get; set; }
}
