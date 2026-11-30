namespace EdgeWatchPlatform.API.Notifications.Interfaces.Rest.Resources;

public record NotificationPreferenceResource(int Id, int UserId, bool InAppEnabled, bool EmailEnabled, string MinimumEmailSeverity, bool ParameterDeviations,
    bool CriticalFaults, bool RecurringPatterns, bool PrematureFailures);
