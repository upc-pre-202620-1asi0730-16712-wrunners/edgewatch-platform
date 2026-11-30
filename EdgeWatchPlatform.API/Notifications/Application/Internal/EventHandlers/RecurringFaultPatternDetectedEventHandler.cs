using EdgeWatchPlatform.API.FaultDiagnosis.Domain.Model.Events;
using EdgeWatchPlatform.API.Notifications.Application.CommandServices;
using EdgeWatchPlatform.API.Notifications.Domain.Model.Commands;
using EdgeWatchPlatform.API.Notifications.Domain.Model.ValueObjects;
using EdgeWatchPlatform.API.Shared.Application.Internal.EventHandlers;

namespace EdgeWatchPlatform.API.Notifications.Application.Internal.EventHandlers;

/// <summary>US32: a recurring fault pattern was detected → CRITICAL alert to the maintenance supervisors.</summary>
public class RecurringFaultPatternDetectedEventHandler(IAlertCommandService alertCommandService, ILogger<RecurringFaultPatternDetectedEventHandler> logger)
    : IEventHandler<RecurringFaultPatternDetectedEvent>
{
    public async Task Handle(RecurringFaultPatternDetectedEvent domainEvent, CancellationToken cancellationToken)
    {
        try
        {
            await alertCommandService.Handle(new RaiseAlertCommand(domainEvent.OrganizationId, AlertType.RecurringPattern, AlertSeverity.Critical,
                "ROLE_MAINTENANCE_SUPERVISOR", $"Recurring pattern: {domainEvent.Parameter} ({domainEvent.Band}) on HVOF system {domainEvent.HvofSystemId}",
                $"{domainEvent.Occurrences} fault cases of {domainEvent.Parameter} in the {domainEvent.Band} band within {domainEvent.PeriodDays} days (last one in session {domainEvent.SpraySessionId}).",
                "HVOF_SYSTEM", domainEvent.HvofSystemId, $"recurring/{domainEvent.Parameter}/{domainEvent.Band}"), cancellationToken);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Alert generation failed for the recurring pattern on HVOF system {HvofSystemId}", domainEvent.HvofSystemId);
        }
    }
}
