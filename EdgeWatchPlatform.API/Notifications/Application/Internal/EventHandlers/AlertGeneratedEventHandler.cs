using EdgeWatchPlatform.API.Notifications.Domain.Model.Events;
using EdgeWatchPlatform.API.Shared.Application.Internal.EventHandlers;

namespace EdgeWatchPlatform.API.Notifications.Application.Internal.EventHandlers;

public class AlertGeneratedEventHandler(ILogger<AlertGeneratedEventHandler> logger) : IEventHandler<AlertGeneratedEvent>
{
    public Task Handle(AlertGeneratedEvent domainEvent, CancellationToken cancellationToken)
    {
        logger.LogInformation("{Severity} {Type} alert for {TargetRole} of organization {OrganizationId}: {Title}",
            domainEvent.Severity, domainEvent.Type, domainEvent.TargetRole, domainEvent.OrganizationId, domainEvent.Title);
        return Task.CompletedTask;
    }
}
