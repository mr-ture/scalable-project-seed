using ScalableProjectSeed.Application.DTOs.Users;
using ScalableProjectSeed.Application.Interfaces;

namespace ScalableProjectSeed.API.Endpoints;

/// <summary>
/// User endpoints using Minimal API pattern
/// Following RESTful conventions and separation of concerns
/// </summary>
public static class UserEndpoints
{
    public static IEndpointRouteBuilder MapUserEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/users")
            .WithTags("Users")
            .WithOpenApi();

        group.MapGet("/", GetAllUsers)
            .WithName("GetAllUsers")
            .WithSummary("Get all users")
            .Produces<IEnumerable<UserDto>>(200);

        group.MapGet("/{id:guid}", GetUserById)
            .WithName("GetUserById")
            .WithSummary("Get user by ID")
            .Produces<UserDto>(200)
            .Produces(404);

        group.MapGet("/email/{email}", GetUserByEmail)
            .WithName("GetUserByEmail")
            .WithSummary("Get user by email")
            .Produces<UserDto>(200)
            .Produces(404);

        group.MapPost("/", CreateUser)
            .WithName("CreateUser")
            .WithSummary("Create a new user")
            .Produces<UserDto>(201)
            .Produces(400);

        group.MapPut("/{id:guid}", UpdateUser)
            .WithName("UpdateUser")
            .WithSummary("Update an existing user")
            .Produces<UserDto>(200)
            .Produces(404)
            .Produces(400);

        group.MapDelete("/{id:guid}", DeleteUser)
            .WithName("DeleteUser")
            .WithSummary("Delete a user")
            .Produces(204)
            .Produces(404);

        return app;
    }

    private static async Task<IResult> GetAllUsers(
        IUserService userService,
        CancellationToken cancellationToken)
    {
        var result = await userService.GetAllUsersAsync(cancellationToken);
        return result.IsSuccess 
            ? Results.Ok(result.Data) 
            : Results.BadRequest(result.Errors);
    }

    private static async Task<IResult> GetUserById(
        Guid id,
        IUserService userService,
        CancellationToken cancellationToken)
    {
        var result = await userService.GetUserByIdAsync(id, cancellationToken);
        return result.IsSuccess 
            ? Results.Ok(result.Data) 
            : Results.NotFound(result.Errors);
    }

    private static async Task<IResult> GetUserByEmail(
        string email,
        IUserService userService,
        CancellationToken cancellationToken)
    {
        var result = await userService.GetUserByEmailAsync(email, cancellationToken);
        return result.IsSuccess 
            ? Results.Ok(result.Data) 
            : Results.NotFound(result.Errors);
    }

    private static async Task<IResult> CreateUser(
        CreateUserDto dto,
        IUserService userService,
        CancellationToken cancellationToken)
    {
        var result = await userService.CreateUserAsync(dto, cancellationToken);
        return result.IsSuccess 
            ? Results.Created($"/api/users/{result.Data!.Id}", result.Data) 
            : Results.BadRequest(result.Errors);
    }

    private static async Task<IResult> UpdateUser(
        Guid id,
        UpdateUserDto dto,
        IUserService userService,
        CancellationToken cancellationToken)
    {
        dto.Id = id;
        var result = await userService.UpdateUserAsync(dto, cancellationToken);
        return result.IsSuccess 
            ? Results.Ok(result.Data) 
            : Results.BadRequest(result.Errors);
    }

    private static async Task<IResult> DeleteUser(
        Guid id,
        IUserService userService,
        CancellationToken cancellationToken)
    {
        var result = await userService.DeleteUserAsync(id, cancellationToken);
        return result.IsSuccess 
            ? Results.NoContent() 
            : Results.NotFound(result.Errors);
    }
}
