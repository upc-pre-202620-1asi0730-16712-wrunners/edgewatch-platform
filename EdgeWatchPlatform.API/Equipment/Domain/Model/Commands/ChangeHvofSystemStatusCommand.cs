using EdgeWatchPlatform.API.Equipment.Domain.Model.ValueObjects;

namespace EdgeWatchPlatform.API.Equipment.Domain.Model.Commands;

/// <summary>Changes the availability of an HVOF system (ACTIVE, MAINTENANCE, OUT_OF_SERVICE). Refused while a spray session is active on it.</summary>
public record ChangeHvofSystemStatusCommand(int HvofSystemId, HvofSystemStatus Status);
