using EdgeWatchPlatform.API.Iam.Interfaces.Acl;

namespace EdgeWatchPlatform.API.Billing.Application.Internal.OutboundServices.Acl;

/// <summary>Outbound service that talks to IAM only through its context facade.</summary>
public class ExternalIamService(IIamContextFacade iamContextFacade)
{
    /// <summary>RECUPERATION_SUPPLIER / ASSET_OWNER, or null when the organization does not exist.</summary>
    public async Task<string?> FetchOrganizationType(int organizationId, CancellationToken cancellationToken = default)
    {
        var type = await iamContextFacade.FetchOrganizationTypeByOrganizationId(organizationId, cancellationToken);
        return string.IsNullOrEmpty(type) ? null : type;
    }
}
