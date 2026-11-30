using EdgeWatchPlatform.API.Notifications.Application.CommandServices;
using EdgeWatchPlatform.API.Notifications.Domain.Model;
using EdgeWatchPlatform.API.Notifications.Domain.Model.Aggregates;
using EdgeWatchPlatform.API.Notifications.Domain.Model.Commands;
using EdgeWatchPlatform.API.Notifications.Domain.Model.Errors;
using EdgeWatchPlatform.API.Notifications.Domain.Repositories;
using EdgeWatchPlatform.API.Shared.Application.Model;
using EdgeWatchPlatform.API.Shared.Domain.Repositories;

namespace EdgeWatchPlatform.API.Notifications.Application.Internal.CommandServices;

public class NotificationPreferenceCommandService(
    INotificationPreferenceRepository preferenceRepository,
    IUnitOfWork unitOfWork,
    ILogger<NotificationPreferenceCommandService> logger) : INotificationPreferenceCommandService
{
    public async Task<Result<NotificationPreference>> Handle(UpdateNotificationPreferenceCommand command, CancellationToken cancellationToken = default)
    {
        try
        {
            var preference = await preferenceRepository.FindByUserIdAsync(command.UserId, cancellationToken);
            if (preference is null)
            {
                preference = new NotificationPreference(command.UserId, command.OrganizationId);
                preference.Update(command);
                await preferenceRepository.AddAsync(preference, cancellationToken);
            }
            else
            {
                preference.Update(command);
                preferenceRepository.Update(preference);
            }
            await unitOfWork.CompleteAsync(cancellationToken);
            return Result<NotificationPreference>.Success(preference);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Unexpected error updating the notification preferences of user {UserId}", command.UserId);
            return Result<NotificationPreference>.Failure(NotificationsErrors.InternalServerError, NotificationsError.InternalServerError);
        }
    }
}
