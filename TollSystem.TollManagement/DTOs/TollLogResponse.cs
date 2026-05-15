using TollSystem.Shared.Enums;

namespace TollSystem.TollManagement.DTOs;

public sealed class TollLogResponse
{
    public Guid Id { get; init; }

    public string LicensePlate { get; init; } = string.Empty;

    public VehicleType VehicleType { get; init; }

    public decimal TollFee { get; init; }

    public TollStatus Status { get; init; }

    public DateTimeOffset CreatedOnUtc { get; init; }

    public DetectionSource DetectionSource { get; init; }

    public bool IsOfficialVehicle { get; init; }
}
