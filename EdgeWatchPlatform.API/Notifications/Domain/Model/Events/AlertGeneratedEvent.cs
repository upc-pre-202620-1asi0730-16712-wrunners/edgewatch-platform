using EdgeWatchPlatform.API.Shared.Domain.Model.Events;

namespace EdgeWatchPlatform.API.Notifications.Domain.Model.Events;

public record AlertGeneratedEvent(int OrganizationId, string Type, string Severity, string TargetRole, string Title) : IEvent;
