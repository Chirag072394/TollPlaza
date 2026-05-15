using TollSystem.Shared.Common;

namespace TollSystem.Shared.Persistence;

/// <summary>
/// Generic read/write repository surface for entities keyed by <see cref="IBaseEntity.Id"/>.
/// Persistence implementations live in Infrastructure; feature modules depend only on this abstraction.
/// </summary>
public interface IRepository<TEntity>
    where TEntity : class, IBaseEntity
{
    Task<TEntity?> GetByIdAsync(Guid id, bool asNoTracking = true, CancellationToken cancellationToken = default);

    Task AddAsync(TEntity entity, CancellationToken cancellationToken = default);

    Task UpdateAsync(TEntity entity, CancellationToken cancellationToken = default);

    /// <summary>Marks a soft-deletable entity as deleted (does not call SaveChanges).</summary>
    Task SoftDeleteAsync(TEntity entity, CancellationToken cancellationToken = default);

    /// <summary>
    /// Composable query over the entity set; respects global query filters unless overridden.
    /// Applies tenant scoping when implemented by the concrete repository.
    /// </summary>
    Task<IQueryable<TEntity>> QueryAsync(bool ignoreQueryFilters = false, bool asNoTracking = true, CancellationToken cancellationToken = default);
}
