using EdgeWatchPlatform.API.Notifications.Application.CommandServices;
using EdgeWatchPlatform.API.Notifications.Application.Internal.OutboundServices.Acl;
using EdgeWatchPlatform.API.Notifications.Application.OutboundServices;
using EdgeWatchPlatform.API.Notifications.Domain.Model;
using EdgeWatchPlatform.API.Notifications.Domain.Model.Aggregates;
using EdgeWatchPlatform.API.Notifications.Domain.Model.Commands;
using EdgeWatchPlatform.API.Notifications.Domain.Model.Errors;
using EdgeWatchPlatform.API.Notifications.Domain.Model.ValueObjects;
using EdgeWatchPlatform.API.Notifications.Domain.Repositories;
using EdgeWatchPlatform.API.Shared.Application.Model;
using EdgeWatchPlatform.API.Shared.Domain.Repositories;

namespace EdgeWatchPlatform.API.Notifications.Application.Internal.CommandServices;

public class AlertCommandService(
    IAlertRepository alertRepository,
    INotificationPreferenceRepository preferenceRepository,
    ExternalIamService externalIamService,
    IAlertEmailService alertEmailService,
    IUnitOfWork unitOfWork,
    ILogger<AlertCommandService> logger) : IAlertCommandService
{
    /// <summary>Alerts of the same source and reference are not repeated within this window.</summary>
    private static readonly TimeSpan RepeatWindow = TimeSpan.FromMinutes(5);

    /// <inheritdoc />
    public async Task<Alert?> Handle(RaiseAlertCommand command, CancellationToken cancellationToken = default)
    {
        var latest = await alertRepository.FindLatestBySourceAndReferenceAsync(command.SourceType, command.SourceId, command.Reference, cancellationToken);
        if (latest is not null && DateTimeOffset.UtcNow - latest.GeneratedAt < RepeatWindow) return null;

        var alert = new Alert(command.OrganizationId, command.Type, command.Severity, command.TargetRole, command.Title, command.Message,
            command.SourceType, command.SourceId, command.Reference);
        await alertRepository.AddAsync(alert, cancellationToken);
        await DeliverByEmail(alert, cancellationToken);
        return alert;
    }

    public async Task<Result<Alert>> Handle(AttendAlertCommand command, CancellationToken cancellationToken = default)
    {
        var alert = await alertRepository.FindByIdAsync(command.AlertId, cancellationToken);
        if (alert is null) return Result<Alert>.Failure(NotificationsErrors.AlertNotFound, NotificationsError.AlertNotFound);
        if (!alert.TryAttend(command.UserId)) return Result<Alert>.Failure(NotificationsErrors.AlertAlreadyAttended, NotificationsError.AlertAlreadyAttended);
        try
        {
            alertRepository.Update(alert);
            await unitOfWork.CompleteAsync(cancellationToken);
            return Result<Alert>.Success(alert);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Unexpected error attending alert {AlertId}", command.AlertId);
            return Result<Alert>.Failure(NotificationsErrors.InternalServerError, NotificationsError.InternalServerError);
        }
    }

    /// <summary>US51: e-mails the alert to the users of the target role whose preferences enable the channel for its type and severity.</summary>
    private async Task DeliverByEmail(Alert alert, CancellationToken cancellationToken)
    {
        try
        {
            var users = await externalIamService.FetchUsersByOrganizationIdAndRole(alert.OrganizationId, alert.TargetRole, cancellationToken);
            if (users.Count == 0) return;
            var preferences = (await preferenceRepository.FindByUserIdsAsync(users.Select(u => u.UserId).ToList(), cancellationToken)).ToDictionary(p => p.UserId);
            var recipients = users.Where(u => preferences.TryGetValue(u.UserId, out var p) && p.WantsEmail(alert.Type, alert.Severity))
                .Select(u => (u.Email, u.FullName)).ToList();
            if (recipients.Count == 0) return;
            if (!alertEmailService.IsConfigured)
            {
                alert.RecordEmailDelivery(EmailDeliveryStatus.NotConfigured);
                logger.LogWarning("Alert {Title} not e-mailed: Mailchimp Transactional is not configured", alert.Title);
                return;
            }
            var sent = await alertEmailService.SendAlert(alert, recipients, cancellationToken);
            alert.RecordEmailDelivery(sent ? EmailDeliveryStatus.Sent : EmailDeliveryStatus.Failed);
        }
        catch (Exception ex)
        {
            // The e-mail channel must never break the operation that raised the alert.
            alert.RecordEmailDelivery(EmailDeliveryStatus.Failed);
            logger.LogError(ex, "E-mail delivery failed for alert {Title}", alert.Title);
        }
    }
}
