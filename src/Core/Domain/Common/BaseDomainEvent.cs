namespace Domain.Common;

/// <summary>
/// Base domain event
/// </summary>
public abstract class BaseDomainEvent
{
    public DateTime OccurredOn { get; protected set; }
    
    protected BaseDomainEvent()
    {
        OccurredOn = DateTime.UtcNow;
    }
}
