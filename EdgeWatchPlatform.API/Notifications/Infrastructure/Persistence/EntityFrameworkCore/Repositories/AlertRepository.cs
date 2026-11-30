using EdgeWatchPlatform.API.Notifications.Domain.Model.Aggregates;
using EdgeWatchPlatform.API.Notifications.Domain.Model.ValueObjects;
using EdgeWatchPlatform.API.Notifications.Domain.Repositories;
using EdgeWatchPlatform.API.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;
using EdgeWatchPlatform.API.Shared.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
using Microsoft.EntityFrameworkCore;

namespace EdgeWatchPlatform.API.Notifications.Infrastructure.Persistence.EntityFrameworkCore.Repositories;

public class AlertRepository(AppDbContext context) : BaseRepository<Alert>(context), IAlertRepository
{
    public async Task<IEnumerable<Alert>> FindByOrganizationIdAsync(int organizationId, IReadOnlyCollection<string> targetRoles, AlertStatus? status, AlertSeverity? severity,
        CancellationToken cancellationToken = default)
    {
        var query = Context.Set<Alert>().Where(a => a.OrganizationId == organizationId && targetRoles.Contains(a.TargetRole));
        if (status is not null) query = query.Where(a => a.Status == status);
        if (severity is not null) query = query.Where(a => a.Severity == severity);
        return await query.OrderByDescending(a => a.GeneratedAt).ToListAsync(cancellationToken);
    }

    public async Task<Alert?> FindLatestBySourceAndReferenceAsync(string sourceType, int sourceId, string reference, CancellationToken cancellationToken = default)
    {
        // Alerts added in the current unit of work (not yet saved) count for the repeat window too.
        var pending = Context.ChangeTracker.Entries<Alert>()
            .Where(e => e.State == EntityState.Added && e.Entity.SourceType == sourceType && e.Entity.SourceId == sourceId && e.Entity.Reference == reference)
            .Select(e => e.Entity).OrderByDescending(a => a.GeneratedAt).FirstOrDefault();
        if (pending is not null) return pending;
        return await Context.Set<Alert>().Where(a => a.SourceType == sourceType && a.SourceId == sourceId && a.Reference == reference)
            .OrderByDescending(a => a.GeneratedAt).FirstOrDefaultAsync(cancellationToken);
    }
}
