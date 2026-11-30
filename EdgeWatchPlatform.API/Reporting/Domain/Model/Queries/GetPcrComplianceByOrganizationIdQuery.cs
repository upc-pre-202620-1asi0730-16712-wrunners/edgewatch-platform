using EdgeWatchPlatform.API.Reporting.Domain.Model.ValueObjects;

namespace EdgeWatchPlatform.API.Reporting.Domain.Model.Queries;

/// <summary>PCR compliance of the field returns visible to an organization (as supplier or as asset owner) within the period.</summary>
public record GetPcrComplianceByOrganizationIdQuery(int OrganizationId, PcrComplianceGrouping GroupBy, DateOnly? From, DateOnly? To);
