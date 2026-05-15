using TollSystem.TollManagement.DTOs;

namespace TollSystem.TollManagement.Abstraction;

public interface ITollLogService
{
    Task<TollLogResponse> CreateAsync(CreateTollLogRequest request, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<TollLogResponse>> GetAllAsync(CancellationToken cancellationToken = default);
}
