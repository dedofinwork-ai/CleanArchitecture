using Domain.Common;

namespace Domain.Events;

/// <summary>
/// Event raised when a product is deleted
/// </summary>
public class ProductDeletedEvent : BaseDomainEvent
{
    public Guid ProductId { get; }
    
    public ProductDeletedEvent(Guid productId)
    {
        ProductId = productId;
    }
}
