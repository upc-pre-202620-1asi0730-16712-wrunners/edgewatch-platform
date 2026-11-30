using EdgeWatchPlatform.API.Notifications.Domain.Model.Events;
using EdgeWatchPlatform.API.Notifications.Domain.Model.ValueObjects;
using EdgeWatchPlatform.API.Shared.Domain.Model.Aggregates.Internal;

namespace EdgeWatchPlatform.API.Notifications.Domain.Model.Aggregates;

/// <summary>
///     An in-platform alert addressed to a role of an organization. Lifecycle: GENERATED → ATTENDED (US34).
///     The e-mail channel (US51) is recorded in <see cref="EmailDelivery"/>.
/// </summary>
public partial class Alert : AggregateRoot
{
    protected Alert()
    {
        TargetRole = string.Empty;
        Title = string.Empty;
        Message = string.Empty;
        SourceType = string.Empty;
        Reference = string.Empty;
    }

    public Alert(int organizationId, AlertType type, AlertSeverity severity, string targetRole, string title, string message, string sourceType, int sourceId,
        string reference) : this()
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(organizationId);
        ArgumentException.ThrowIfNullOrWhiteSpace(targetRole);
        ArgumentException.ThrowIfNullOrWhiteSpace(title);
        OrganizationId = organizationId;
        Type = type;
        Severity = severity;
        TargetRole = targetRole.Trim();
        Title = title.Trim();
        Message = (message ?? string.Empty).Trim();
        SourceType = sourceType.Trim();
        SourceId = sourceId;
        Reference = (reference ?? string.Empty).Trim();
        Status = AlertStatus.Generated;
        EmailDelivery = EmailDeliveryStatus.NotRequested;
        GeneratedAt = DateTimeOffset.UtcNow;
        AddDomainEvent(new AlertGeneratedEvent(OrganizationId, Type.ToString(), Severity.ToString(), TargetRole, Title));
    }

    public int Id { get; private set; }
    public int OrganizationId { get; private set; }
    public AlertType Type { get; private set; }
    public AlertSeverity Severity { get; private set; }
    /// <summary>Role the alert is addressed to (ROLE_HVOF_OPERATOR, ROLE_MAINTENANCE_SUPERVISOR, ...).</summary>
    public string TargetRole { get; private set; }
    public string Title { get; private set; }
    public string Message { get; private set; }
    /// <summary>Kind of record that produced the alert (SPRAY_SESSION, FAULT_CASE, COMPONENT).</summary>
    public string SourceType { get; private set; }
    public int SourceId { get; private set; }
    /// <summary>Discriminator used to avoid repeating the same alert (e.g. <c>oxygen_flow/SHUTDOWN</c>).</summary>
    public string Reference { get; private set; }
    public AlertStatus Status { get; private set; }
    public EmailDeliveryStatus EmailDelivery { get; private set; }
    public DateTimeOffset GeneratedAt { get; private set; }
    public int? AttendedByUserId { get; private set; }
    public DateTimeOffset? AttendedAt { get; private set; }

    public bool IsPending => Status == AlertStatus.Generated;

    /// <summary>GENERATED → ATTENDED, recording who attended it. Returns false when already attended.</summary>
    public bool TryAttend(int userId)
    {
        if (!IsPending) return false;
        AttendedByUserId = userId;
        AttendedAt = DateTimeOffset.UtcNow;
        Status = AlertStatus.Attended;
        return true;
    }

    public void RecordEmailDelivery(EmailDeliveryStatus status) => EmailDelivery = status;
}
