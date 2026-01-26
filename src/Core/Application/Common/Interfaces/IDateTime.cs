namespace Application.Common.Interfaces;

/// <summary>
/// DateTime service interface
/// </summary>
public interface IDateTime
{
    DateTime Now { get; }
    DateTime UtcNow { get; }
}
