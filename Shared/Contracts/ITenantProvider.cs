namespace TollSystem.Shared.Contracts;

/// <summary>
/// Supplies the current tenant / plaza scope for data access. Implementations are registered in DI (e.g. API host).
/// </summary>
/// <remarks>
/// Convention in this solution: <see cref="Guid.Empty"/> means no tenant filter is applied
/// (see <c>ForPlaza</c> in Infrastructure). A non-empty value is treated as <see cref="ITenantEntity.TollPlazaId"/>
/// for scoped queries. Default host registrations use <see cref="TollSystem.Shared.WellKnownTollPlazaIds.DevelopmentSeedPlazaId"/>
/// so development aligns with seeded data. Replace with real resolution (JWT, header, etc.) for production multi-plaza.
/// </remarks>
public interface ITenantProvider
{
    /// <summary>
    /// Returns the active tenant or plaza identifier for filtering, or <see cref="Guid.Empty"/> when not scoped.
    /// </summary>
    Task<Guid> GetTenantIdAsync(CancellationToken cancellationToken = default);
}
