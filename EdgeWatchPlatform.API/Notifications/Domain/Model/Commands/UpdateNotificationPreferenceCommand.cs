using EdgeWatchPlatform.API.Notifications.Domain.Model.ValueObjects;

namespace EdgeWatchPlatform.API.Notifications.Domain.Model.Commands;

public record UpdateNotificationPreferenceCommand(int UserId, int OrganizationId, bool InAppEnabled, bool EmailEnabled, AlertSeverity MinimumEmailSeverity,
    bool ParameterDeviations, bool CriticalFaults, bool RecurringPatterns, bool PrematureFailures);
