using TollSystem.Shared.Common;
using TollSystem.Shared.Contracts;

namespace TollSystem.TollManagement.Entities;

public class TollPlaza : IBaseEntity, IAuditableEntity, ISoftDeletableEntity
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;

    public string Location { get; set; } = string.Empty;

    public string? CreatedBy { get; set; }
    public DateTimeOffset CreatedOnUtc { get; set; }
    public string? LastModifiedBy { get; set; }
    public DateTimeOffset LastModifiedOnUtc { get; set; }

    public bool IsDeleted { get; set; }

    public DateTimeOffset? DeletedOnUtc { get; set; }

    public string? DeletedBy { get; set; }
}
