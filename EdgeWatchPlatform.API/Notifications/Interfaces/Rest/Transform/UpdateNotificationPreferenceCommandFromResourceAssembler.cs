using EdgeWatchPlatform.API.Notifications.Domain.Model.Commands;
using EdgeWatchPlatform.API.Notifications.Domain.Model.ValueObjects;
using EdgeWatchPlatform.API.Notifications.Interfaces.Rest.Resources;
using EdgeWatchPlatform.API.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration.Extensions;

namespace EdgeWatchPlatform.API.Notifications.Interfaces.Rest.Transform;

public static class UpdateNotificationPreferenceCommandFromResourceAssembler
{
    public static UpdateNotificationPreferenceCommand ToCommandFromResource(int userId, int organizationId, UpdateNotificationPreferenceResource resource) =>
        new(userId, organizationId, resource.InAppEnabled, resource.EmailEnabled, resource.MinimumEmailSeverity.ToEnum<AlertSeverity>(),
            resource.ParameterDeviations, resource.CriticalFaults, resource.RecurringPatterns, resource.PrematureFailures);
}
