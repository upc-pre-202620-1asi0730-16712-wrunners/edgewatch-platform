using EdgeWatchPlatform.API.Shared.Domain.Model.Events;

namespace EdgeWatchPlatform.API.Equipment.Domain.Model.Events;

public record HvofSystemStatusChangedEvent(int HvofSystemId, int OrganizationId, string PreviousStatus, string Status) : IEvent;
