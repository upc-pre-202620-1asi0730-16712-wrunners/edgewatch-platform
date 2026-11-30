using EdgeWatchPlatform.API.Notifications.Domain.Model.ValueObjects;

namespace EdgeWatchPlatform.API.Notifications.Domain.Model.Commands;

/// <summary>Built by the event handlers of Notifications, never by a controller. <c>Reference</c> discriminates repeated alerts of the same source.</summary>
public record RaiseAlertCommand(int OrganizationId, AlertType Type, AlertSeverity Severity, string TargetRole, string Title, string Message,
    string SourceType, int SourceId, string Reference);
