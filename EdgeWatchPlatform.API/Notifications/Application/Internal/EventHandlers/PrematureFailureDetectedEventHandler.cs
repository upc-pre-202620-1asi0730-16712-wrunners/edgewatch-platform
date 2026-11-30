using EdgeWatchPlatform.API.Notifications.Application.CommandServices;
using EdgeWatchPlatform.API.Notifications.Domain.Model.Commands;
using EdgeWatchPlatform.API.Notifications.Domain.Model.ValueObjects;
using EdgeWatchPlatform.API.Shared.Application.Internal.EventHandlers;
using EdgeWatchPlatform.API.Traceability.Domain.Model.Events;

namespace EdgeWatchPlatform.API.Notifications.Application.Internal.EventHandlers;

/// <summary>
///     US43: a component failed before its PCR target → CRITICAL alert to the quality engineers of the supplier (with the origin spray
///     sessions) and, when the return was registered by the asset owner, to its reliability engineers.
/// </summary>
public class PrematureFailureDetectedEventHandler(IAlertCommandService alertCommandService, ILogger<PrematureFailureDetectedEventHandler> logger)
    : IEventHandler<PrematureFailureDetectedEvent>
{
    public async Task Handle(PrematureFailureDetectedEvent domainEvent, CancellationToken cancellationToken)
    {
        try
        {
            var sessions = domainEvent.OriginSpraySessionIds.Count == 0 ? "no spray session linked" : $"origin spray sessions {string.Join(", ", domainEvent.OriginSpraySessionIds)}";
            var message = $"Component {domainEvent.SerialNumber} returned after {domainEvent.ServiceLifeHours} h (PCR target {domainEvent.PcrTargetHours} h); " +
                          $"recuperation {domainEvent.OriginRecuperationId}, {sessions}.";
            await alertCommandService.Handle(new RaiseAlertCommand(domainEvent.SupplierOrganizationId, AlertType.PrematureFailure, AlertSeverity.Critical,
                "ROLE_QUALITY_ENGINEER", $"Premature failure of component {domainEvent.SerialNumber}", message, "COMPONENT", domainEvent.ComponentId,
                $"premature/{domainEvent.OriginRecuperationId}"), cancellationToken);
            if (domainEvent.ReportingOrganizationId != domainEvent.SupplierOrganizationId)
                await alertCommandService.Handle(new RaiseAlertCommand(domainEvent.ReportingOrganizationId, AlertType.PrematureFailure, AlertSeverity.Critical,
                    "ROLE_RELIABILITY_ENGINEER", $"Premature failure of component {domainEvent.SerialNumber}", message, "COMPONENT", domainEvent.ComponentId,
                    $"premature/{domainEvent.OriginRecuperationId}/owner"), cancellationToken);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Alert generation failed for the premature failure of component {ComponentId}", domainEvent.ComponentId);
        }
    }
}
