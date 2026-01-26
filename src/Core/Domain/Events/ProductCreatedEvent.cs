using Domain.Common;

namespace Domain.Events;

/// <summary>
/// Event raised when a product is created
/// </summary>
public class ProductCreatedEvent : BaseDomainEvent
{
    public Guid ProductId { get; }
    public string ProductName { get; }
    public decimal Price { get; }
    
    public ProductCreatedEvent(Guid productId, string productName, decimal price)
    {
        ProductId = productId;
        ProductName = productName;
        Price = price;
    }
}
