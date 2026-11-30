using EdgeWatchPlatform.API.Iam.Interfaces.Acl;

namespace EdgeWatchPlatform.API.Reporting.Application.Internal.OutboundServices.Acl;

/// <summary>Outbound service that talks to IAM only through its context facade.</summary>
public class ExternalIamService(IIamContextFacade iamContextFacade)
{
    public Task<string> FetchOrganizationName(int organizationId, CancellationToken cancellationToken = default) =>
        iamContextFacade.FetchOrganizationNameByOrganizationId(organizationId, cancellationToken);
}
