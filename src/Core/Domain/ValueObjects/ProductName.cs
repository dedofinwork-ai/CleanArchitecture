namespace Domain.ValueObjects;

/// <summary>
/// Value object for product name
/// </summary>
public class ProductName : IEquatable<ProductName>
{
    public string Value { get; }
    
    private ProductName(string value)
    {
        Value = value;
    }
    
    public static ProductName Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("Product name cannot be empty", nameof(value));
            
        if (value.Length > 100)
            throw new ArgumentException("Product name cannot exceed 100 characters", nameof(value));
            
        return new ProductName(value);
    }
    
    public bool Equals(ProductName? other)
    {
        if (other is null) return false;
        return Value == other.Value;
    }
    
    public override bool Equals(object? obj)
    {
        return Equals(obj as ProductName);
    }
    
    public override int GetHashCode()
    {
        return Value.GetHashCode();
    }
    
    public static bool operator ==(ProductName? left, ProductName? right)
    {
        if (left is null && right is null) return true;
        if (left is null || right is null) return false;
        return left.Equals(right);
    }
    
    public static bool operator !=(ProductName? left, ProductName? right)
    {
        return !(left == right);
    }
    
    public override string ToString() => Value;
}
