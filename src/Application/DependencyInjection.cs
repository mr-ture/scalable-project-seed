using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using ScalableProjectSeed.Application.Interfaces;
using ScalableProjectSeed.Application.Services;

namespace ScalableProjectSeed.Application;

/// <summary>
/// Application layer dependency injection configuration
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        // Register validators
        services.AddValidatorsFromAssembly(typeof(DependencyInjection).Assembly);

        // Register services
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<IProductService, ProductService>();

        return services;
    }
}
