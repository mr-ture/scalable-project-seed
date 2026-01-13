using FluentValidation;
using ScalableProjectSeed.Application.DTOs.Common;
using ScalableProjectSeed.Application.DTOs.Users;
using ScalableProjectSeed.Application.Interfaces;
using ScalableProjectSeed.Core.Entities;
using ScalableProjectSeed.Core.Exceptions;
using ScalableProjectSeed.Core.Interfaces;

namespace ScalableProjectSeed.Application.Services;

/// <summary>
/// User service implementation following SRP (Single Responsibility Principle)
/// </summary>
public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IValidator<CreateUserDto> _createValidator;

    public UserService(
        IUserRepository userRepository,
        IUnitOfWork unitOfWork,
        IValidator<CreateUserDto> createValidator)
    {
        _userRepository = userRepository;
        _unitOfWork = unitOfWork;
        _createValidator = createValidator;
    }

    public async Task<Result<UserDto>> CreateUserAsync(CreateUserDto dto, CancellationToken cancellationToken = default)
    {
        try
        {
            // Validate
            var validationResult = await _createValidator.ValidateAsync(dto, cancellationToken);
            if (!validationResult.IsValid)
            {
                return Result<UserDto>.Failure(validationResult.Errors.Select(e => e.ErrorMessage).ToList());
            }

            // Check if email exists
            var existingUser = await _userRepository.GetByEmailAsync(dto.Email, cancellationToken);
            if (existingUser != null)
            {
                return Result<UserDto>.Failure("Email already exists");
            }

            // Create user
            var user = new User
            {
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Email = dto.Email,
                PasswordHash = HashPassword(dto.Password), // In production, use proper hashing
                IsActive = true
            };

            await _userRepository.AddAsync(user, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return Result<UserDto>.Success(MapToDto(user), "User created successfully");
        }
        catch (Exception ex)
        {
            return Result<UserDto>.Failure($"Error creating user: {ex.Message}");
        }
    }

    public async Task<Result<UserDto>> GetUserByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        try
        {
            var user = await _userRepository.GetByIdAsync(id, cancellationToken);
            if (user == null)
            {
                return Result<UserDto>.Failure("User not found");
            }

            return Result<UserDto>.Success(MapToDto(user));
        }
        catch (Exception ex)
        {
            return Result<UserDto>.Failure($"Error retrieving user: {ex.Message}");
        }
    }

    public async Task<Result<IEnumerable<UserDto>>> GetAllUsersAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            var users = await _userRepository.GetAllAsync(cancellationToken);
            var userDtos = users.Select(MapToDto);
            return Result<IEnumerable<UserDto>>.Success(userDtos);
        }
        catch (Exception ex)
        {
            return Result<IEnumerable<UserDto>>.Failure($"Error retrieving users: {ex.Message}");
        }
    }

    public async Task<Result<UserDto>> UpdateUserAsync(UpdateUserDto dto, CancellationToken cancellationToken = default)
    {
        try
        {
            var user = await _userRepository.GetByIdAsync(dto.Id, cancellationToken);
            if (user == null)
            {
                return Result<UserDto>.Failure("User not found");
            }

            user.FirstName = dto.FirstName;
            user.LastName = dto.LastName;
            user.Email = dto.Email;
            user.IsActive = dto.IsActive;

            await _userRepository.UpdateAsync(user, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return Result<UserDto>.Success(MapToDto(user), "User updated successfully");
        }
        catch (Exception ex)
        {
            return Result<UserDto>.Failure($"Error updating user: {ex.Message}");
        }
    }

    public async Task<Result<bool>> DeleteUserAsync(Guid id, CancellationToken cancellationToken = default)
    {
        try
        {
            var user = await _userRepository.GetByIdAsync(id, cancellationToken);
            if (user == null)
            {
                return Result<bool>.Failure("User not found");
            }

            await _userRepository.DeleteAsync(id, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return Result<bool>.Success(true, "User deleted successfully");
        }
        catch (Exception ex)
        {
            return Result<bool>.Failure($"Error deleting user: {ex.Message}");
        }
    }

    public async Task<Result<UserDto>> GetUserByEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        try
        {
            var user = await _userRepository.GetByEmailAsync(email, cancellationToken);
            if (user == null)
            {
                return Result<UserDto>.Failure("User not found");
            }

            return Result<UserDto>.Success(MapToDto(user));
        }
        catch (Exception ex)
        {
            return Result<UserDto>.Failure($"Error retrieving user: {ex.Message}");
        }
    }

    // Helper methods
    private static UserDto MapToDto(User user)
    {
        return new UserDto
        {
            Id = user.Id,
            FirstName = user.FirstName,
            LastName = user.LastName,
            Email = user.Email,
            IsActive = user.IsActive,
            CreatedAt = user.CreatedAt,
            UpdatedAt = user.UpdatedAt
        };
    }

    private static string HashPassword(string password)
    {
        // In production, use BCrypt, Argon2, or ASP.NET Core Identity
        return Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(password));
    }
}
