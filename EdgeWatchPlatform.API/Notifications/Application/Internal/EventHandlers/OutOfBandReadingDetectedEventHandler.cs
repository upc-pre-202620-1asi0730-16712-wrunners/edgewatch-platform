using EdgeWatchPlatform.API.Notifications.Application.CommandServices;
using EdgeWatchPlatform.API.Notifications.Domain.Model.Commands;
using EdgeWatchPlatform.API.Notifications.Domain.Model.ValueObjects;
using EdgeWatchPlatform.API.ProcessMonitoring.Domain.Model.Events;
using EdgeWatchPlatform.API.Shared.Application.Internal.EventHandlers;

namespace EdgeWatchPlatform.API.Notifications.Application.Internal.EventHandlers;

/// <summary>US31: a parameter left its nominal range → WARNING (warning band) or CRITICAL (shutdown band) alert to the HVOF operators.</summary>
public class OutOfBandReadingDetectedEventHandler(IAlertCommandService alertCommandService, ILogger<OutOfBandReadingDetectedEventHandler> logger)
    : IEventHandler<OutOfBandReadingDetectedEvent>
{
    public async Task Handle(OutOfBandReadingDetectedEvent domainEvent, CancellationToken cancellationToken)
    {
        try
        {
            var band = domainEvent.Band.ToUpperInvariant();
            var severity = band == "SHUTDOWN" ? AlertSeverity.Critical : AlertSeverity.Warning;
            var alert = await alertCommandService.Handle(new RaiseAlertCommand(domainEvent.OrganizationId, AlertType.ParameterDeviation, severity,
                "ROLE_HVOF_OPERATOR", $"{domainEvent.Parameter} out of range ({band})",
                $"Session {domainEvent.SpraySessionId}: {domainEvent.Parameter} = {domainEvent.Value} {domainEvent.UnitSymbol} is in the {band} band.",
                "SPRAY_SESSION", domainEvent.SpraySessionId, $"{domainEvent.Parameter}/{band}"), cancellationToken);
            if (alert is not null) logger.LogInformation("Alert raised: {Title} for organization {OrganizationId}", alert.Title, alert.OrganizationId);
        }
        catch (Exception ex)
        {
            // Notifications must never break the readings ingestion.
            logger.LogError(ex, "Alert generation failed for session {SpraySessionId} {Parameter}", domainEvent.SpraySessionId, domainEvent.Parameter);
        }
    }
}
