using EdgeWatchPlatform.API.Notifications.Domain.Model.Aggregates;
using EdgeWatchPlatform.API.Notifications.Interfaces.Rest.Resources;
using EdgeWatchPlatform.API.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration.Extensions;

namespace EdgeWatchPlatform.API.Notifications.Interfaces.Rest.Transform;

public static class AlertResourceFromEntityAssembler
{
    public static AlertResource ToResourceFromEntity(Alert a) =>
        new(a.Id, a.OrganizationId, a.Type.ToUpperSnakeCase(), a.Severity.ToUpperSnakeCase(), a.TargetRole, a.Title, a.Message, a.SourceType, a.SourceId,
            a.Status.ToUpperSnakeCase(), a.EmailDelivery.ToUpperSnakeCase(), a.GeneratedAt, a.AttendedByUserId, a.AttendedAt);
}
