using EdgeWatchPlatform.API.FaultDiagnosis.Domain.Model.Aggregates;
using EdgeWatchPlatform.API.FaultDiagnosis.Domain.Model.ValueObjects;
using EdgeWatchPlatform.API.FaultDiagnosis.Domain.Repositories;
using EdgeWatchPlatform.API.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;
using EdgeWatchPlatform.API.Shared.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
using Microsoft.EntityFrameworkCore;

namespace EdgeWatchPlatform.API.FaultDiagnosis.Infrastructure.Persistence.EntityFrameworkCore.Repositories;

public class FaultCaseRepository(AppDbContext context) : BaseRepository<FaultCase>(context), IFaultCaseRepository
{
    public async Task<IEnumerable<FaultCase>> FindByOrganizationIdAsync(int organizationId, int? spraySessionId, FaultCaseStatus? status, int? hvofSystemId = null,
        string? parameter = null, bool? recurring = null, CancellationToken cancellationToken = default)
    {
        var query = Context.Set<FaultCase>().Where(c => c.OrganizationId == organizationId);
        if (spraySessionId is not null) query = query.Where(c => c.SpraySessionId == spraySessionId);
        if (status is not null) query = query.Where(c => c.Status == status);
        if (hvofSystemId is not null) query = query.Where(c => c.HvofSystemId == hvofSystemId);
        if (!string.IsNullOrWhiteSpace(parameter)) query = query.Where(c => c.Parameter == parameter);
        if (recurring is not null) query = query.Where(c => c.Recurring == recurring);
        return await query.OrderByDescending(c => c.EpochMillis).ToListAsync(cancellationToken);
    }

    public async Task<int> CountByHvofSystemIdAndParameterAndBandSinceAsync(int hvofSystemId, string parameter, FaultBand band, long sinceEpochMillis, CancellationToken cancellationToken = default)
    {
        var pending = Context.ChangeTracker.Entries<FaultCase>().Count(e => e.State == EntityState.Added && e.Entity.HvofSystemId == hvofSystemId
            && e.Entity.Parameter == parameter && e.Entity.Band == band && e.Entity.EpochMillis >= sinceEpochMillis);
        var saved = await Context.Set<FaultCase>().CountAsync(c => c.HvofSystemId == hvofSystemId && c.Parameter == parameter && c.Band == band && c.EpochMillis >= sinceEpochMillis, cancellationToken);
        return pending + saved;
    }

    public async Task<IEnumerable<FaultFrequencyEntry>> FindFrequencyByOrganizationIdAsync(int organizationId, long? fromEpochMillis, long? toEpochMillis, int? hvofSystemId,
        CancellationToken cancellationToken = default)
    {
        var query = Context.Set<FaultCase>().Where(c => c.OrganizationId == organizationId);
        if (fromEpochMillis is not null) query = query.Where(c => c.EpochMillis >= fromEpochMillis);
        if (toEpochMillis is not null) query = query.Where(c => c.EpochMillis <= toEpochMillis);
        if (hvofSystemId is not null) query = query.Where(c => c.HvofSystemId == hvofSystemId);
        var rows = await query.GroupBy(c => new { c.HvofSystemId, c.Parameter, c.Band })
            .Select(g => new
            {
                g.Key.HvofSystemId, g.Key.Parameter, g.Key.Band,
                Cases = g.Count(),
                OpenCases = g.Count(c => c.Status == FaultCaseStatus.Open),
                RecurringCases = g.Count(c => c.Recurring),
                First = g.Min(c => c.EpochMillis),
                Last = g.Max(c => c.EpochMillis)
            })
            .OrderByDescending(r => r.Cases).ThenBy(r => r.HvofSystemId).ThenBy(r => r.Parameter).ToListAsync(cancellationToken);
        return rows.Select(r => new FaultFrequencyEntry(r.HvofSystemId, r.Parameter, r.Band, r.Cases, r.OpenCases, r.RecurringCases, r.First, r.Last)).ToList();
    }

    public async Task<FaultCase?> FindLatestBySpraySessionIdAndParameterAndBandAsync(int spraySessionId, string parameter, FaultBand band, CancellationToken cancellationToken = default)
    {
        // Cases added in the current unit of work (not yet saved) count for the cooldown too.
        var pending = Context.ChangeTracker.Entries<FaultCase>()
            .Where(e => e.State == EntityState.Added && e.Entity.SpraySessionId == spraySessionId && e.Entity.Parameter == parameter && e.Entity.Band == band)
            .Select(e => e.Entity).OrderByDescending(c => c.EpochMillis).FirstOrDefault();
        if (pending is not null) return pending;
        return await Context.Set<FaultCase>().Where(c => c.SpraySessionId == spraySessionId && c.Parameter == parameter && c.Band == band)
            .OrderByDescending(c => c.EpochMillis).FirstOrDefaultAsync(cancellationToken);
    }
}
