using EdgeWatchPlatform.API.Notifications.Application.QueryServices;
using EdgeWatchPlatform.API.Notifications.Domain.Model.Aggregates;
using EdgeWatchPlatform.API.Notifications.Domain.Model.Queries;
using EdgeWatchPlatform.API.Notifications.Domain.Repositories;

namespace EdgeWatchPlatform.API.Notifications.Application.Internal.QueryServices;

public class AlertQueryService(IAlertRepository alertRepository) : IAlertQueryService
{
    public async Task<IEnumerable<Alert>> Handle(GetAllAlertsByOrganizationIdQuery query, CancellationToken cancellationToken = default) =>
        await alertRepository.FindByOrganizationIdAsync(query.OrganizationId, query.TargetRoles, query.Status, query.Severity, cancellationToken);

    public async Task<Alert?> Handle(GetAlertByIdQuery query, CancellationToken cancellationToken = default) =>
        await alertRepository.FindByIdAsync(query.AlertId, cancellationToken);
}
