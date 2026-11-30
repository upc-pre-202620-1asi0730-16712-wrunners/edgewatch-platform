using EdgeWatchPlatform.API.Notifications.Application.QueryServices;
using EdgeWatchPlatform.API.Notifications.Domain.Model.Aggregates;
using EdgeWatchPlatform.API.Notifications.Domain.Model.Queries;
using EdgeWatchPlatform.API.Notifications.Domain.Repositories;
using EdgeWatchPlatform.API.Shared.Domain.Repositories;

namespace EdgeWatchPlatform.API.Notifications.Application.Internal.QueryServices;

public class NotificationPreferenceQueryService(INotificationPreferenceRepository preferenceRepository, IUnitOfWork unitOfWork) : INotificationPreferenceQueryService
{
    public async Task<NotificationPreference> Handle(GetNotificationPreferenceByUserIdQuery query, CancellationToken cancellationToken = default)
    {
        var preference = await preferenceRepository.FindByUserIdAsync(query.UserId, cancellationToken);
        if (preference is not null) return preference;
        preference = new NotificationPreference(query.UserId, query.OrganizationId);
        await preferenceRepository.AddAsync(preference, cancellationToken);
        await unitOfWork.CompleteAsync(cancellationToken);
        return preference;
    }
}
