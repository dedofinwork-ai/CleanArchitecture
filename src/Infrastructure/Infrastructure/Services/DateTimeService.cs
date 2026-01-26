using Application.Common.Interfaces;

namespace Infrastructure.Services;

/// <summary>
/// DateTime service implementation
/// </summary>
public class DateTimeService : IDateTime
{
    public DateTime Now => DateTime.Now;
    public DateTime UtcNow => DateTime.UtcNow;
}
