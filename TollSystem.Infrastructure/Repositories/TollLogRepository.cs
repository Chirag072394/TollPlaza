using Microsoft.EntityFrameworkCore;
using TollSystem.Infrastructure.Data;
using TollSystem.Infrastructure.Persistence;
using TollSystem.Shared.Contracts;
using TollSystem.TollManagement.Entities;
using TollSystem.TollManagement.Repositories;

namespace TollSystem.Infrastructure.Repositories;

public sealed class TollLogRepository : EfRepository<TollLog>, ITollLogRepository
{
    public TollLogRepository(AppDbContext db, ITenantProvider tenantProvider)
        : base(db, tenantProvider)
    {
    }

    public async Task<IReadOnlyList<TollLog>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var query = await QueryAsync(ignoreQueryFilters: false, asNoTracking: true, cancellationToken).ConfigureAwait(false);
        var items = await query.ToListAsync(cancellationToken).ConfigureAwait(false);
        return items.OrderByDescending(l => l.CreatedOnUtc).ToList();
    }
}
