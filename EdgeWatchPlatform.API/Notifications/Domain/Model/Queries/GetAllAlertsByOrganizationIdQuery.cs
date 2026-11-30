using EdgeWatchPlatform.API.Notifications.Domain.Model.ValueObjects;

namespace EdgeWatchPlatform.API.Notifications.Domain.Model.Queries;

/// <summary>Alerts of an organization addressed to any of the given roles; status and severity are optional filters.</summary>
public record GetAllAlertsByOrganizationIdQuery(int OrganizationId, IReadOnlyCollection<string> TargetRoles, AlertStatus? Status = null, AlertSeverity? Severity = null);
