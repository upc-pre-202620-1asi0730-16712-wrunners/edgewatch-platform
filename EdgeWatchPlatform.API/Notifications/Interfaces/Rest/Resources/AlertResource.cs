namespace EdgeWatchPlatform.API.Notifications.Interfaces.Rest.Resources;

public record AlertResource(int Id, int OrganizationId, string Type, string Severity, string TargetRole, string Title, string Message, string SourceType, int SourceId,
    string Status, string EmailDelivery, DateTimeOffset GeneratedAt, int? AttendedByUserId, DateTimeOffset? AttendedAt);
