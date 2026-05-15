using TollSystem.Shared.Contracts;

namespace TollSystem.Infrastructure.Persistence;

/// <summary>
/// Optional composition helpers for plaza-scoped (<see cref="ITenantEntity"/>) queries.
/// </summary>
public static class TenantQueryableExtensions
{
    /// <summary>
    /// Restricts the query to a single toll plaza when <paramref name="tollPlazaId"/> is not <see cref="Guid.Empty"/>.
    /// </summary>
    /// <remarks>
    /// <see cref="Guid.Empty"/> means no filter (all plazas visible subject to other query filters).
    /// This matches <see cref="ITenantProvider"/>: empty tenant id = tenant filtering disabled for this phase.
    /// </remarks>
    public static IQueryable<T> ForPlaza<T>(this IQueryable<T> query, Guid tollPlazaId)
        where T : class, ITenantEntity
    {
        return tollPlazaId == Guid.Empty ? query : query.Where(e => e.TollPlazaId == tollPlazaId);
    }
}
