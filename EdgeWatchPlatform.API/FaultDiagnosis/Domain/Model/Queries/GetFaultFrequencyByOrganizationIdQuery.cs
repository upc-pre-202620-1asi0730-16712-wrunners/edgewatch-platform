namespace EdgeWatchPlatform.API.FaultDiagnosis.Domain.Model.Queries;

/// <summary>Fault frequency of an organization between two instants (epoch milliseconds, both optional), optionally for one HVOF system.</summary>
public record GetFaultFrequencyByOrganizationIdQuery(int OrganizationId, long? FromEpochMillis, long? ToEpochMillis, int? HvofSystemId);
