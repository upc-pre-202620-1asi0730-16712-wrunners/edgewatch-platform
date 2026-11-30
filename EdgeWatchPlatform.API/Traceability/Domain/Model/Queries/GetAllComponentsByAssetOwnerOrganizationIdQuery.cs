namespace EdgeWatchPlatform.API.Traceability.Domain.Model.Queries;

/// <summary>Components of every customer linked to the asset owner organization, whichever supplier recovered them (US39).</summary>
public record GetAllComponentsByAssetOwnerOrganizationIdQuery(int AssetOwnerOrganizationId);
