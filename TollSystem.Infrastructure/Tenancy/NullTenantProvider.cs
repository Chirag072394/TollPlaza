using TollSystem.Shared;
using TollSystem.Shared.Contracts;

namespace TollSystem.Infrastructure.Tenancy;

/// <summary>
/// Fallback <see cref="ITenantProvider"/> when the host has not registered one; uses the same plaza id as <c>SeedData</c>.
/// </summary>
/// <remarks>
/// The API project typically registers <c>TollSystem.Api.Tenancy.PlaceholderTenantProvider</c> after infrastructure,
/// which replaces this for normal web runs (same plaza id today).
/// </remarks>
public sealed class NullTenantProvider : ITenantProvider
{
    /// <inheritdoc />
    public Task<Guid> GetTenantIdAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult(WellKnownTollPlazaIds.DevelopmentSeedPlazaId);
    }
}
