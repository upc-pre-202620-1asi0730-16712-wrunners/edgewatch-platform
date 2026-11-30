using EdgeWatchPlatform.API.Notifications.Domain.Model.Aggregates;
using EdgeWatchPlatform.API.Shared.Domain.Repositories;

namespace EdgeWatchPlatform.API.Notifications.Domain.Repositories;

public interface INotificationPreferenceRepository : IBaseRepository<NotificationPreference>
{
    Task<NotificationPreference?> FindByUserIdAsync(int userId, CancellationToken cancellationToken = default);
    Task<IEnumerable<NotificationPreference>> FindByUserIdsAsync(IReadOnlyCollection<int> userIds, CancellationToken cancellationToken = default);
}
