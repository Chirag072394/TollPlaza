namespace TollSystem.Shared.Persistence;

/// <summary>
/// Unit-of-work boundary for committing changes made through repositories and DbContext.
/// </summary>
public interface IUnitOfWork
{
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
