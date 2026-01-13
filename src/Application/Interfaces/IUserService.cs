using ScalableProjectSeed.Application.DTOs.Common;
using ScalableProjectSeed.Application.DTOs.Users;

namespace ScalableProjectSeed.Application.Interfaces;

/// <summary>
/// User service interface following ISP
/// </summary>
public interface IUserService
{
    Task<Result<UserDto>> CreateUserAsync(CreateUserDto dto, CancellationToken cancellationToken = default);
    Task<Result<UserDto>> GetUserByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<IEnumerable<UserDto>>> GetAllUsersAsync(CancellationToken cancellationToken = default);
    Task<Result<UserDto>> UpdateUserAsync(UpdateUserDto dto, CancellationToken cancellationToken = default);
    Task<Result<bool>> DeleteUserAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Result<UserDto>> GetUserByEmailAsync(string email, CancellationToken cancellationToken = default);
}
