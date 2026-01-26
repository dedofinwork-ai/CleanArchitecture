using Domain.Common;
using Domain.ValueObjects;

namespace Domain.Entities;

/// <summary>
/// Product aggregate root
/// </summary>
public class Product : AggregateRoot
{
    private ProductName _name = null!;
    private Money _price = null!;
    
    public string Name 
    { 
        get => _name.Value;
        private set => _name = ProductName.Create(value);
    }
    
    public string Description { get; private set; } = string.Empty;
    
    public decimal Price 
    { 
        get => _price.Amount;
        private set => _price = Money.Create(value);
    }
    
    public int Stock { get; private set; }
    
    // For EF Core
    private Product() { }
    
    private Product(string name, string description, decimal price, int stock)
    {
        ValidateStock(stock);
        
        Name = name;
        Description = description;
        Price = price;
        Stock = stock;
        CreatedAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
    }
    
    public static Product Create(string name, string description, decimal price, int stock)
    {
        var product = new Product(name, description, price, stock);
        product.AddDomainEvent(new Events.ProductCreatedEvent(product.Id, product.Name, product.Price));
        return product;
    }
    
    public void Update(string? name, string? description, decimal? price, int? stock)
    {
        if (name != null)
            Name = name;
            
        if (description != null)
            Description = description;
            
        if (price.HasValue)
            Price = price.Value;
            
        if (stock.HasValue)
        {
            ValidateStock(stock.Value);
            Stock = stock.Value;
        }
        
        UpdatedAt = DateTime.UtcNow;
        AddDomainEvent(new Events.ProductUpdatedEvent(Id, Name, Price));
    }
    
    public void MarkAsDeleted()
    {
        AddDomainEvent(new Events.ProductDeletedEvent(Id));
    }
    
    private static void ValidateStock(int stock)
    {
        if (stock < 0)
            throw new ArgumentException("Stock cannot be negative", nameof(stock));
    }
}
