using System.Net.Http.Json;
using System.Text.Json;
using ScalableProjectSeed.Web.Models;

namespace ScalableProjectSeed.Web.Services;

/// <summary>
/// User service for API communication
/// </summary>
public class UserService
{
    private readonly HttpClient _httpClient;

    public UserService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<List<UserDto>> GetAllUsersAsync()
    {
        try
        {
            var users = await _httpClient.GetFromJsonAsync<List<UserDto>>("api/users");
            return users ?? new List<UserDto>();
        }
        catch
        {
            return new List<UserDto>();
        }
    }

    public async Task<UserDto?> GetUserByIdAsync(Guid id)
    {
        try
        {
            return await _httpClient.GetFromJsonAsync<UserDto>($"api/users/{id}");
        }
        catch
        {
            return null;
        }
    }

    public async Task<UserDto?> CreateUserAsync(CreateUserDto dto)
    {
        try
        {
            var response = await _httpClient.PostAsJsonAsync("api/users", dto);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<UserDto>();
        }
        catch
        {
            return null;
        }
    }

    public async Task<bool> UpdateUserAsync(Guid id, UpdateUserDto dto)
    {
        try
        {
            var response = await _httpClient.PutAsJsonAsync($"api/users/{id}", dto);
            return response.IsSuccessStatusCode;
        }
        catch
        {
            return false;
        }
    }

    public async Task<bool> DeleteUserAsync(Guid id)
    {
        try
        {
            var response = await _httpClient.DeleteAsync($"api/users/{id}");
            return response.IsSuccessStatusCode;
        }
        catch
        {
            return false;
        }
    }
}
