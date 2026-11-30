using EdgeWatchPlatform.API.FaultDiagnosis.Domain.Model.ValueObjects;

namespace EdgeWatchPlatform.API.FaultDiagnosis.Domain.Model.Queries;

/// <summary>Cases of an organization; spray session, status, HVOF system, parameter and recurrence are optional filters (US30).</summary>
public record GetAllFaultCasesByOrganizationIdQuery(int OrganizationId, int? SpraySessionId = null, FaultCaseStatus? Status = null, int? HvofSystemId = null,
    string? Parameter = null, bool? Recurring = null);
