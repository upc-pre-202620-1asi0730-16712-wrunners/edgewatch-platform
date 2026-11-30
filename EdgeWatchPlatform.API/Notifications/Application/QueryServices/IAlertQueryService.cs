using EdgeWatchPlatform.API.Notifications.Domain.Model.Aggregates;
using EdgeWatchPlatform.API.Notifications.Domain.Model.Queries;

namespace EdgeWatchPlatform.API.Notifications.Application.QueryServices;

public interface IAlertQueryService
{
    Task<IEnumerable<Alert>> Handle(GetAllAlertsByOrganizationIdQuery query, CancellationToken cancellationToken = default);
    Task<Alert?> Handle(GetAlertByIdQuery query, CancellationToken cancellationToken = default);
}
