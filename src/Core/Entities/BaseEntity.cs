namespace ScalableProjectSeed.Core.Entities;

/// <summary>
/// Base entity class following DRY principle with common properties
/// </summary>
public abstract class BaseEntity
{
    public Guid Id { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public bool IsDeleted { get; set; }
}
