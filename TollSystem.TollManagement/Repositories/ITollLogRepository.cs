using TollSystem.Shared.Common;
using TollSystem.Shared.Persistence;
using TollSystem.TollManagement.Entities;

namespace TollSystem.TollManagement.Repositories;

public interface ITollLogRepository : IRepository<TollLog>
{
    Task<IReadOnlyList<TollLog>> GetAllAsync(CancellationToken cancellationToken = default);
}
