using Microsoft.EntityFrameworkCore;
using TollSystem.Infrastructure.Data;
using TollSystem.Infrastructure.Persistence;
using TollSystem.Shared.Contracts;
using TollSystem.TollManagement.Entities;
using TollSystem.TollManagement.Repositories;

namespace TollSystem.Infrastructure.Repositories;

public sealed class TollPlazaRepository : EfRepository<TollPlaza>, ITollPlazaRepository
{
    public TollPlazaRepository(AppDbContext db, ITenantProvider tenantProvider)
        : base(db, tenantProvider)
    {
    }

    public async Task<IReadOnlyList<TollPlaza>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var query = await QueryAsync(ignoreQueryFilters: false, asNoTracking: true, cancellationToken).ConfigureAwait(false);
        return await query.OrderBy(p => p.Name).ToListAsync(cancellationToken).ConfigureAwait(false);
    }
}
