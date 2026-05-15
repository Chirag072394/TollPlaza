using TollSystem.Shared.Contracts;

namespace TollSystem.Shared.Tenancy;

/// <summary>
/// Shared rules for mapping <see cref="ITenantProvider"/> to a toll plaza id used when persisting <see cref="ITenantEntity"/> rows.
/// </summary>
public static class TenantPlazaScope
{
    /// <summary>
    /// Resolves the plaza id to store on new <see cref="ITenantEntity"/> instances: provider value, or
    /// <see cref="WellKnownTollPlazaIds.DevelopmentSeedPlazaId"/> when the provider returns <see cref="Guid.Empty"/>.
    /// </summary>
    public static async Task<Guid> ResolvePlazaIdForPersistenceAsync(
        ITenantProvider tenantProvider,
        CancellationToken cancellationToken = default)
    {
        var id = await tenantProvider.GetTenantIdAsync(cancellationToken).ConfigureAwait(false);
        return id == Guid.Empty ? WellKnownTollPlazaIds.DevelopmentSeedPlazaId : id;
    }
}
