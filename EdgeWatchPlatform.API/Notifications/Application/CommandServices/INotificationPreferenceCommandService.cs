using EdgeWatchPlatform.API.Notifications.Domain.Model.Aggregates;
using EdgeWatchPlatform.API.Notifications.Domain.Model.Commands;
using EdgeWatchPlatform.API.Shared.Application.Model;

namespace EdgeWatchPlatform.API.Notifications.Application.CommandServices;

public interface INotificationPreferenceCommandService
{
    Task<Result<NotificationPreference>> Handle(UpdateNotificationPreferenceCommand command, CancellationToken cancellationToken = default);
}
