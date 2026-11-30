namespace EdgeWatchPlatform.API.Iam.Interfaces.Acl;

/// <summary>Anti-corruption layer of IAM: what other bounded contexts may ask about users and organizations.</summary>
public interface IIamContextFacade
{
    /// <summary>Organization id of a user, or 0 when the user does not exist.</summary>
    Task<int> FetchOrganizationIdByUserId(int userId, CancellationToken cancellationToken = default);

    /// <summary>Organization type (RECUPERATION_SUPPLIER / ASSET_OWNER), or empty when the organization does not exist.</summary>
    Task<string> FetchOrganizationTypeByOrganizationId(int organizationId, CancellationToken cancellationToken = default);

    /// <summary>Name of the organization, or empty when it does not exist.</summary>
    Task<string> FetchOrganizationNameByOrganizationId(int organizationId, CancellationToken cancellationToken = default);

    Task<bool> ExistsOrganizationById(int organizationId, CancellationToken cancellationToken = default);

    /// <summary>Active users of an organization holding the role (ROLE_* name): id, e-mail and full name. Used by Notifications to address alerts.</summary>
    Task<IReadOnlyCollection<(int UserId, string Email, string FullName)>> FetchUsersByOrganizationIdAndRole(int organizationId, string roleName,
        CancellationToken cancellationToken = default);
}
