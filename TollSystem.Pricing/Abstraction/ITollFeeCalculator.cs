using TollSystem.Shared.Enums;

namespace TollSystem.Pricing.Abstraction;

public interface ITollFeeCalculator
{
    decimal CalculateFee(VehicleType vehicleType, bool isOfficialVehicle);
}
