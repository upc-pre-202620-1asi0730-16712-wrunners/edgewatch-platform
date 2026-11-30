using EdgeWatchPlatform.API.Notifications.Domain.Model.Aggregates;
using EdgeWatchPlatform.API.Notifications.Domain.Model.ValueObjects;
using EdgeWatchPlatform.API.Shared.Domain.Repositories;

namespace EdgeWatchPlatform.API.Notifications.Domain.Repositories;

public interface IAlertRepository : IBaseRepository<Alert>
{
    Task<IEnumerable<Alert>> FindByOrganizationIdAsync(int organizationId, IReadOnlyCollection<string> targetRoles, AlertStatus? status, AlertSeverity? severity,
        CancellationToken cancellationToken = default);

    /// <summary>Latest alert of the same source and reference (pending ones in the current unit of work included), to avoid repeating it.</summary>
    Task<Alert?> FindLatestBySourceAndReferenceAsync(string sourceType, int sourceId, string reference, CancellationToken cancellationToken = default);
}
