using EdgeWatchPlatform.API.ProcessMonitoring.Domain.Model.Aggregates;
using EdgeWatchPlatform.API.ProcessMonitoring.Domain.Model.ValueObjects;
using EdgeWatchPlatform.API.ProcessMonitoring.Domain.Repositories;
using EdgeWatchPlatform.API.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;
using EdgeWatchPlatform.API.Shared.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
using Microsoft.EntityFrameworkCore;

namespace EdgeWatchPlatform.API.ProcessMonitoring.Infrastructure.Persistence.EntityFrameworkCore.Repositories;

public class SpraySessionRepository(AppDbContext context) : BaseRepository<SpraySession>(context), ISpraySessionRepository
{
    public async Task<IEnumerable<SpraySession>> FindByOrganizationIdAsync(int organizationId, CancellationToken cancellationToken = default) =>
        await Context.Set<SpraySession>().Where(s => s.OrganizationId == organizationId).OrderByDescending(s => s.StartedAt).ToListAsync(cancellationToken);

    public async Task<IEnumerable<SpraySession>> FindByRecuperationIdAsync(int recuperationId, CancellationToken cancellationToken = default) =>
        await Context.Set<SpraySession>().Where(s => s.RecuperationId == recuperationId).OrderByDescending(s => s.StartedAt).ToListAsync(cancellationToken);

    public async Task<bool> ExistsActiveByHvofSystemIdAsync(int hvofSystemId, CancellationToken cancellationToken = default) =>
        await Context.Set<SpraySession>().AnyAsync(s => s.HvofSystemId == hvofSystemId && s.Status == SessionStatus.Active, cancellationToken);

    public async Task<IEnumerable<SpraySession>> FindByHvofSystemIdAsync(int hvofSystemId, DateTimeOffset? from, DateTimeOffset? to, CancellationToken cancellationToken = default)
    {
        var query = Context.Set<SpraySession>().Where(s => s.HvofSystemId == hvofSystemId);
        if (from is not null) query = query.Where(s => s.StartedAt >= from);
        if (to is not null) query = query.Where(s => s.StartedAt <= to);
        return await query.OrderByDescending(s => s.StartedAt).ToListAsync(cancellationToken);
    }
}
