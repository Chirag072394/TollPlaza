using TollSystem.Shared;
using TollSystem.Shared.Contracts;

namespace TollSystem.Api.Tenancy;

/// <summary>
/// Default tenant scope for development: the same toll plaza id used by <c>SeedData</c>, so <c>ForPlaza</c> filters logs to that plaza.
/// </summary>
/// <remarks>
/// Replace with a scoped implementation (JWT, <c>X-Tenant-Id</c>, etc.) when multiple plazas are active in production.
/// </remarks>
public sealed class PlaceholderTenantProvider : ITenantProvider
{
    /// <inheritdoc />
    public Task<Guid> GetTenantIdAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult(WellKnownTollPlazaIds.DevelopmentSeedPlazaId);
    }
}
