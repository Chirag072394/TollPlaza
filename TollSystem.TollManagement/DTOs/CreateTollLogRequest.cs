using TollSystem.Shared.Enums;

namespace TollSystem.TollManagement.DTOs;

public sealed class CreateTollLogRequest
{
    public string LicensePlate { get; set; } = string.Empty;

    public VehicleType VehicleType { get; set; }

    public bool IsOfficialVehicle { get; set; }
}
