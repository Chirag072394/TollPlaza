using TollSystem.Shared.Enums;
using TollSystem.VehicleDetection.Abstraction;

namespace TollSystem.VehicleDetection.Services;

public sealed class ManualVehicleDetectionService : IVehicleDetectionService
{
    public Task<DetectionSource> GetDetectionSourceAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult(DetectionSource.Manual);
    }
}
