using TollSystem.Shared.Common;
using TollSystem.Shared.Contracts;
using TollSystem.Shared.Enums;

namespace TollSystem.TollManagement.Entities;

public class TollLog : IBaseEntity, ITenantEntity, IAuditableEntity, ISoftDeletableEntity
{
    public Guid Id { get; set; }

    public Guid TollPlazaId { get; set; }

    public TollPlaza? TollPlaza { get; set; }

    public string LicensePlate { get; set; } = string.Empty;

    public VehicleType VehicleType { get; set; }

    public decimal TollFee { get; set; }

    public TollStatus Status { get; set; }

    public bool IsOfficialVehicle { get; set; }

    public DetectionSource DetectionSource { get; set; }

    public string? CreatedBy { get; set; }

    public DateTimeOffset CreatedOnUtc { get; set; }

    public string? LastModifiedBy { get; set; }

    public DateTimeOffset LastModifiedOnUtc { get; set; }

    public bool IsDeleted { get; set; }

    public DateTimeOffset? DeletedOnUtc { get; set; }

    public string? DeletedBy { get; set; }
}
