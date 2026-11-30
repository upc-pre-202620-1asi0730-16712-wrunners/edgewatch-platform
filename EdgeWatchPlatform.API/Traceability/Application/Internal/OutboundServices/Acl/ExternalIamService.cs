using EdgeWatchPlatform.API.Iam.Interfaces.Acl;

namespace EdgeWatchPlatform.API.Traceability.Application.Internal.OutboundServices.Acl;

/// <summary>Outbound service that talks to IAM only through its context facade.</summary>
public class ExternalIamService(IIamContextFacade iamContextFacade)
{
    /// <summary>True when the organization is an ASSET_OWNER (it sees the components of the customers linked to it).</summary>
    public async Task<bool> IsAssetOwner(int organizationId, CancellationToken cancellationToken = default) =>
        await iamContextFacade.FetchOrganizationTypeByOrganizationId(organizationId, cancellationToken) == "ASSET_OWNER";
}
