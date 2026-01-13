namespace ScalableProjectSeed.Application.DTOs.Users;

/// <summary>
/// DTO for updating a user
/// </summary>
public class UpdateUserDto
{
    public Guid Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public bool IsActive { get; set; }
}
