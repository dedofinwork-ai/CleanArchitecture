namespace Domain.ValueObjects;

/// <summary>
/// Value object for money
/// </summary>
public class Money : IEquatable<Money>
{
    public decimal Amount { get; }
    
    private Money(decimal amount)
    {
        Amount = amount;
    }
    
    public static Money Create(decimal amount)
    {
        if (amount < 0)
            throw new ArgumentException("Amount cannot be negative", nameof(amount));
            
        return new Money(amount);
    }
    
    public bool Equals(Money? other)
    {
        if (other is null) return false;
        return Amount == other.Amount;
    }
    
    public override bool Equals(object? obj)
    {
        return Equals(obj as Money);
    }
    
    public override int GetHashCode()
    {
        return Amount.GetHashCode();
    }
    
    public static bool operator ==(Money? left, Money? right)
    {
        if (left is null && right is null) return true;
        if (left is null || right is null) return false;
        return left.Equals(right);
    }
    
    public static bool operator !=(Money? left, Money? right)
    {
        return !(left == right);
    }
    
    public override string ToString() => Amount.ToString("C");
}
