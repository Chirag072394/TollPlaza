namespace TollSystem.Shared.Contracts;

/// <summary>
/// Associates data with a toll plaza for future multi-plaza and tenant-style scoping.
/// </summary>
public interface ITenantEntity
{
    Guid TollPlazaId { get; set; }
}
