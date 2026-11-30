namespace EdgeWatchPlatform.API.Traceability.Domain.Model.Queries;

/// <summary>Field returns visible to an organization (as supplier or as asset owner) returned within the period; both bounds optional.</summary>
public record GetAllFieldReturnsByPeriodQuery(int OrganizationId, bool AsSupplier, DateOnly? From, DateOnly? To);
