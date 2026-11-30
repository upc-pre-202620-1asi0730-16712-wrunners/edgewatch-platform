using EdgeWatchPlatform.API.Shared.Domain.Model.Events;

namespace EdgeWatchPlatform.API.FaultDiagnosis.Domain.Model.Events;

/// <summary>US29: the same parameter and band accumulated cases on the same HVOF system within the recurrence period.</summary>
public record RecurringFaultPatternDetectedEvent(int OrganizationId, int HvofSystemId, int SpraySessionId, string Parameter, string Band, int Occurrences, int PeriodDays) : IEvent;
