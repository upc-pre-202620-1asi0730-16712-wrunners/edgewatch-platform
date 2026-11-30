using EdgeWatchPlatform.API.Iam.Application.QueryServices;
using EdgeWatchPlatform.API.Iam.Domain.Model.Entities;
using EdgeWatchPlatform.API.Iam.Domain.Model.ValueObjects;
using EdgeWatchPlatform.API.Iam.Domain.Model.Queries;
using EdgeWatchPlatform.API.Iam.Interfaces.Acl;
using EdgeWatchPlatform.API.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration.Extensions;

namespace EdgeWatchPlatform.API.Iam.Application.Acl;

public class IamContextFacade(IUserQueryService userQueryService, IOrganizationQueryService organizationQueryService) : IIamContextFacade
{
    public async Task<int> FetchOrganizationIdByUserId(int userId, CancellationToken cancellationToken = default)
    {
        var user = await userQueryService.Handle(new GetUserByIdQuery(userId), cancellationToken);
        return user?.OrganizationId ?? 0;
    }

    public async Task<string> FetchOrganizationTypeByOrganizationId(int organizationId, CancellationToken cancellationToken = default)
    {
        var organization = await organizationQueryService.Handle(new GetOrganizationByIdQuery(organizationId), cancellationToken);
        return organization?.OrganizationType.ToUpperSnakeCase() ?? string.Empty;
    }

    public async Task<string> FetchOrganizationNameByOrganizationId(int organizationId, CancellationToken cancellationToken = default)
    {
        var organization = await organizationQueryService.Handle(new GetOrganizationByIdQuery(organizationId), cancellationToken);
        return organization?.Name ?? string.Empty;
    }

    public async Task<bool> ExistsOrganizationById(int organizationId, CancellationToken cancellationToken = default) =>
        await organizationQueryService.Handle(new GetOrganizationByIdQuery(organizationId), cancellationToken) is not null;

    public async Task<IReadOnlyCollection<(int UserId, string Email, string FullName)>> FetchUsersByOrganizationIdAndRole(int organizationId, string roleName,
        CancellationToken cancellationToken = default)
    {
        if (!roleName.IsValidEnum<Roles>()) return [];
        var roleId = Role.ToIdFromName(roleName.ToEnum<Roles>());
        var users = await userQueryService.Handle(new GetAllUsersByOrganizationIdQuery(organizationId), cancellationToken);
        return users.Where(u => u.Status == UserStatus.Active && u.HasRole(roleId)).Select(u => (u.Id, u.Email.Value, u.FullName)).ToList();
    }
}
