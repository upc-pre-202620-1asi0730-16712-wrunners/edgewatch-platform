using EdgeWatchPlatform.API.Notifications.Domain.Model.Commands;
using EdgeWatchPlatform.API.Notifications.Domain.Model.ValueObjects;
using EdgeWatchPlatform.API.Shared.Domain.Model.Aggregates.Internal;

namespace EdgeWatchPlatform.API.Notifications.Domain.Model.Aggregates;

/// <summary>What a user wants to receive and through which channel (US33). One row per user, created with defaults on first access.</summary>
public partial class NotificationPreference : AggregateRoot
{
    protected NotificationPreference()
    {
    }

    public NotificationPreference(int userId, int organizationId) : this()
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(userId);
        UserId = userId;
        OrganizationId = organizationId;
        InAppEnabled = true;
        EmailEnabled = false;
        MinimumEmailSeverity = AlertSeverity.Critical;
        ParameterDeviations = true;
        CriticalFaults = true;
        RecurringPatterns = true;
        PrematureFailures = true;
    }

    public int Id { get; private set; }
    public int UserId { get; private set; }
    public int OrganizationId { get; private set; }
    public bool InAppEnabled { get; private set; }
    public bool EmailEnabled { get; private set; }
    public AlertSeverity MinimumEmailSeverity { get; private set; }
    public bool ParameterDeviations { get; private set; }
    public bool CriticalFaults { get; private set; }
    public bool RecurringPatterns { get; private set; }
    public bool PrematureFailures { get; private set; }

    public void Update(UpdateNotificationPreferenceCommand command)
    {
        InAppEnabled = command.InAppEnabled;
        EmailEnabled = command.EmailEnabled;
        MinimumEmailSeverity = command.MinimumEmailSeverity;
        ParameterDeviations = command.ParameterDeviations;
        CriticalFaults = command.CriticalFaults;
        RecurringPatterns = command.RecurringPatterns;
        PrematureFailures = command.PrematureFailures;
    }

    public bool Accepts(AlertType type) => type switch
    {
        AlertType.ParameterDeviation => ParameterDeviations,
        AlertType.CriticalFault => CriticalFaults,
        AlertType.RecurringPattern => RecurringPatterns,
        AlertType.PrematureFailure => PrematureFailures,
        _ => true
    };

    public bool WantsEmail(AlertType type, AlertSeverity severity) => EmailEnabled && Accepts(type) && severity >= MinimumEmailSeverity;
}
