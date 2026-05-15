using Microsoft.EntityFrameworkCore;
using TollSystem.Shared;
using TollSystem.Shared.Common;
using TollSystem.Shared.Contracts;
using TollSystem.Shared.Persistence;
using TollSystem.Shared.Tenancy;

namespace TollSystem.Infrastructure.Persistence;

/// <summary>
/// EF Core-backed repository base: soft-delete + audit defaults + <see cref="ITenantEntity"/> plaza stamping and query scoping.
/// </summary>
public abstract class EfRepository<TEntity> : IRepository<TEntity>
    where TEntity : class, IBaseEntity
{
    protected readonly DbContext Db;
    protected readonly ITenantProvider TenantProvider;

    protected EfRepository(DbContext db, ITenantProvider tenantProvider)
    {
        Db = db;
        TenantProvider = tenantProvider;
    }

    protected DbSet<TEntity> Set => Db.Set<TEntity>();

    /// <summary>True when this aggregate participates in toll-plaza tenant scoping.</summary>
    protected static bool IsTenantScoped =>
        typeof(ITenantEntity).IsAssignableFrom(typeof(TEntity));

    public virtual async Task<TEntity?> GetByIdAsync(Guid id, bool asNoTracking = true, CancellationToken cancellationToken = default)
    {
        IQueryable<TEntity> query = Set.Where(e => e.Id == id);
        if (asNoTracking)
        {
            query = query.AsNoTracking();
        }

        query = await ApplyTenantFilterAsync(query, cancellationToken).ConfigureAwait(false);
        return await query.FirstOrDefaultAsync(cancellationToken).ConfigureAwait(false);
    }

    public virtual async Task AddAsync(TEntity entity, CancellationToken cancellationToken = default)
    {
        if (entity is ITenantEntity tenantEntity)
        {
            tenantEntity.TollPlazaId = await TenantPlazaScope.ResolvePlazaIdForPersistenceAsync(TenantProvider, cancellationToken)
                .ConfigureAwait(false);
        }

        ApplyAuditForInsert(entity);
        await Set.AddAsync(entity, cancellationToken).ConfigureAwait(false);
    }

    public virtual Task UpdateAsync(TEntity entity, CancellationToken cancellationToken = default)
    {
        ApplyAuditForUpdate(entity);
        Set.Update(entity);
        return Task.CompletedTask;
    }

    public virtual Task SoftDeleteAsync(TEntity entity, CancellationToken cancellationToken = default)
    {
        if (entity is not ISoftDeletableEntity soft)
        {
            throw new InvalidOperationException($"{typeof(TEntity).Name} does not support soft delete.");
        }

        soft.IsDeleted = true;
        soft.DeletedOnUtc = DateTimeOffset.UtcNow;
        Set.Update(entity);
        return Task.CompletedTask;
    }

    public virtual async Task<IQueryable<TEntity>> QueryAsync(bool ignoreQueryFilters = false, bool asNoTracking = true, CancellationToken cancellationToken = default)
    {
        IQueryable<TEntity> query = Set.AsQueryable();
        if (ignoreQueryFilters)
        {
            query = query.IgnoreQueryFilters();
        }

        if (asNoTracking)
        {
            query = query.AsNoTracking();
        }

        return await ApplyTenantFilterAsync(query, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// For entities implementing <see cref="ITenantEntity"/>, narrows queries to the current provider plaza when it is not <see cref="Guid.Empty"/>.
    /// Matches <see cref="TenantQueryableExtensions.ForPlaza{T}"/> semantics (empty provider = no extra predicate).
    /// </summary>
    protected virtual async Task<IQueryable<TEntity>> ApplyTenantFilterAsync(IQueryable<TEntity> query, CancellationToken cancellationToken)
    {
        if (!IsTenantScoped)
        {
            return query;
        }

        var plazaId = await TenantProvider.GetTenantIdAsync(cancellationToken).ConfigureAwait(false);
        if (plazaId == Guid.Empty)
        {
            return query;
        }

        return query.Where(e => EF.Property<Guid>(e, nameof(ITenantEntity.TollPlazaId)) == plazaId);
    }

    protected static void ApplyAuditForInsert(TEntity entity)
    {
        if (entity is not IAuditableEntity auditable)
        {
            return;
        }

        if (auditable.CreatedOnUtc != default)
        {
            return;
        }

        var now = DateTimeOffset.UtcNow;
        auditable.CreatedOnUtc = now;
        auditable.LastModifiedOnUtc = now;
    }

    protected static void ApplyAuditForUpdate(TEntity entity)
    {
        if (entity is IAuditableEntity auditable)
        {
            auditable.LastModifiedOnUtc = DateTimeOffset.UtcNow;
        }
    }
}
