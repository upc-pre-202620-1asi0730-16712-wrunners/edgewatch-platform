using EdgeWatchPlatform.API.FaultDiagnosis.Domain.Model.Events;
using EdgeWatchPlatform.API.Notifications.Application.CommandServices;
using EdgeWatchPlatform.API.Notifications.Domain.Model.Commands;
using EdgeWatchPlatform.API.Notifications.Domain.Model.ValueObjects;
using EdgeWatchPlatform.API.Shared.Application.Internal.EventHandlers;

namespace EdgeWatchPlatform.API.Notifications.Application.Internal.EventHandlers;

/// <summary>US32: a fault case was opened → CRITICAL alert to the maintenance supervisors.</summary>
public class FaultCaseOpenedEventHandler(IAlertCommandService alertCommandService, ILogger<FaultCaseOpenedEventHandler> logger)
    : IEventHandler<FaultCaseOpenedEvent>
{
    public async Task Handle(FaultCaseOpenedEvent domainEvent, CancellationToken cancellationToken)
    {
        try
        {
            var alert = await alertCommandService.Handle(new RaiseAlertCommand(domainEvent.OrganizationId, AlertType.CriticalFault, AlertSeverity.Critical,
                "ROLE_MAINTENANCE_SUPERVISOR", $"Fault case opened: {domainEvent.Parameter} ({domainEvent.Band})",
                $"Session {domainEvent.SpraySessionId}: probable cause {domainEvent.ProbableCause}.",
                "SPRAY_SESSION", domainEvent.SpraySessionId, $"fault/{domainEvent.Parameter}/{domainEvent.Band}"), cancellationToken);
            if (alert is not null) logger.LogInformation("Alert raised: {Title} for organization {OrganizationId}", alert.Title, alert.OrganizationId);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Alert generation failed for fault case of session {SpraySessionId}", domainEvent.SpraySessionId);
        }
    }
}
