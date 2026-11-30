using EdgeWatchPlatform.API.Notifications.Domain.Model.Aggregates;
using EdgeWatchPlatform.API.Notifications.Interfaces.Rest.Resources;
using EdgeWatchPlatform.API.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration.Extensions;

namespace EdgeWatchPlatform.API.Notifications.Interfaces.Rest.Transform;

public static class NotificationPreferenceResourceFromEntityAssembler
{
    public static NotificationPreferenceResource ToResourceFromEntity(NotificationPreference p) =>
        new(p.Id, p.UserId, p.InAppEnabled, p.EmailEnabled, p.MinimumEmailSeverity.ToUpperSnakeCase(), p.ParameterDeviations, p.CriticalFaults,
            p.RecurringPatterns, p.PrematureFailures);
}
