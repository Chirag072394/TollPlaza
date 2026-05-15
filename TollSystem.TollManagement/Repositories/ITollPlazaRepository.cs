using TollSystem.Shared.Common;
using TollSystem.Shared.Persistence;
using TollSystem.TollManagement.Entities;

namespace TollSystem.TollManagement.Repositories;

public interface ITollPlazaRepository : IRepository<TollPlaza>
{
    Task<IReadOnlyList<TollPlaza>> GetAllAsync(CancellationToken cancellationToken = default);
}
