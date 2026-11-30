using EdgeWatchPlatform.API.Iam.Interfaces.Acl;

namespace EdgeWatchPlatform.API.Notifications.Application.Internal.OutboundServices.Acl;

/// <summary>Outbound service that talks to IAM only through its context facade.</summary>
public class ExternalIamService(IIamContextFacade iamContextFacade)
{
    /// <summary>Active users of the organization that hold the role (id, e-mail and full name).</summary>
    public Task<IReadOnlyCollection<(int UserId, string Email, string FullName)>> FetchUsersByOrganizationIdAndRole(int organizationId, string roleName,
        CancellationToken cancellationToken = default) =>
        iamContextFacade.FetchUsersByOrganizationIdAndRole(organizationId, roleName, cancellationToken);
}
