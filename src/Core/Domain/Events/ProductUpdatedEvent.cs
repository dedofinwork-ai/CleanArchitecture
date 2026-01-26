using Domain.Common;

namespace Domain.Events;

/// <summary>
/// Event raised when a product is updated
/// </summary>
public class ProductUpdatedEvent : BaseDomainEvent
{
    public Guid ProductId { get; }
    public string ProductName { get; }
    public decimal Price { get; }
    
    public ProductUpdatedEvent(Guid productId, string productName, decimal price)
    {
        ProductId = productId;
        ProductName = productName;
        Price = price;
    }
}
