using EdgeWatchPlatform.API.Notifications.Domain.Model.Aggregates;
using EdgeWatchPlatform.API.Notifications.Domain.Model.Queries;

namespace EdgeWatchPlatform.API.Notifications.Application.QueryServices;

public interface INotificationPreferenceQueryService
{
    /// <summary>Preferences of the user; created with the defaults on first access.</summary>
    Task<NotificationPreference> Handle(GetNotificationPreferenceByUserIdQuery query, CancellationToken cancellationToken = default);
}
