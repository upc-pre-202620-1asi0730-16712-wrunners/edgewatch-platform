using System.ComponentModel.DataAnnotations;
using EdgeWatchPlatform.API.Notifications.Domain.Model.ValueObjects;
using EdgeWatchPlatform.API.Shared.Interfaces.ASP.Validation;

namespace EdgeWatchPlatform.API.Notifications.Interfaces.Rest.Resources;

/// <summary>Request body to replace the notification preferences of the signed-in user.</summary>
public record UpdateNotificationPreferenceResource(
    bool InAppEnabled,
    bool EmailEnabled,
    [Required(ErrorMessage = "RequiredSeverity")] [EnumValue<AlertSeverity>(ErrorMessage = "InvalidAlertSeverity")] string MinimumEmailSeverity,
    bool ParameterDeviations,
    bool CriticalFaults,
    bool RecurringPatterns,
    bool PrematureFailures);
