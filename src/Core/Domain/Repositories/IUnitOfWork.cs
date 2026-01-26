namespace Domain.Repositories;

/// <summary>
/// Unit of work interface
/// </summary>
public interface IUnitOfWork
{
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
