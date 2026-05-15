using TollSystem.Pricing.Abstraction;
using TollSystem.Shared.Enums;

namespace TollSystem.Pricing.Services;

public sealed class TollFeeCalculator : ITollFeeCalculator
{
    public decimal CalculateFee(VehicleType vehicleType, bool isOfficialVehicle)
    {
        if (isOfficialVehicle)
        {
            return 0m;
        }

        return vehicleType switch
        {
            VehicleType.Car => 5m,
            VehicleType.Motorcycle => 2m,
            VehicleType.Truck => 10m,
            _ => throw new ArgumentOutOfRangeException(nameof(vehicleType), vehicleType, "Vehicle type is not supported for toll calculation."),
        };
    }
}
