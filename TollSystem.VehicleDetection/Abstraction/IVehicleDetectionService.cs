using TollSystem.Shared.Enums;

namespace TollSystem.VehicleDetection.Abstraction;

public interface IVehicleDetectionService
{
    Task<DetectionSource> GetDetectionSourceAsync(CancellationToken cancellationToken = default);
}
