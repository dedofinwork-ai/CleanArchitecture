using Domain.Entities;

namespace Persistence.Seed;

/// <summary>
/// Database seeder
/// </summary>
public static class DatabaseSeeder
{
    public static List<Product> GetSeedProducts()
    {
        return new List<Product>
        {
            Product.Create("Laptop", "High-performance laptop", 999.99m, 10),
            Product.Create("Mouse", "Wireless mouse", 29.99m, 50),
            Product.Create("Keyboard", "Mechanical keyboard", 79.99m, 30),
            Product.Create("Monitor", "27-inch 4K monitor", 399.99m, 15),
            Product.Create("Webcam", "HD webcam", 89.99m, 25)
        };
    }
}
