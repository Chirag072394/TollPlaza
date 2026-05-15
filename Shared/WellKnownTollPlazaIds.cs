namespace TollSystem.Shared;

/// <summary>
/// Stable identifiers used across seed data, dev defaults, and tenant scope until real multi-plaza resolution exists.
/// </summary>
public static class WellKnownTollPlazaIds
{
    /// <summary>
    /// Default toll plaza created by <c>SeedData</c>; also used as the default <see cref="Contracts.ITenantProvider"/> scope so queries align with seeded data.
    /// </summary>
    public static readonly Guid DevelopmentSeedPlazaId = Guid.Parse("11111111-1111-1111-1111-111111111111");
}
