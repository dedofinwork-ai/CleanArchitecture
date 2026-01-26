using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Application.Common.Interfaces;
using Domain.Repositories;
using Persistence.Context;
using Persistence.Repositories;
using Persistence.Seed;

namespace Persistence;

/// <summary>
/// Dependency injection configuration for Persistence layer
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddPersistence(this IServiceCollection services)
    {
        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseInMemoryDatabase("CleanArchitectureDb"));

        services.AddScoped<IApplicationDbContext>(provider =>
            provider.GetRequiredService<ApplicationDbContext>());

        services.AddScoped<IProductRepository, ProductRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        return services;
    }

    public static async Task SeedDatabaseAsync(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        if (!await context.Products.AnyAsync())
        {
            var products = DatabaseSeeder.GetSeedProducts();
            await context.Products.AddRangeAsync(products);
            await context.SaveChangesAsync();
        }
    }
}
