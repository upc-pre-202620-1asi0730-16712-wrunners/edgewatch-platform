using EdgeWatchPlatform.API.Billing.Domain.Model.Events;
using EdgeWatchPlatform.API.Shared.Application.Internal.EventHandlers;

namespace EdgeWatchPlatform.API.Billing.Application.Internal.EventHandlers;

public class SubscriptionActivatedEventHandler(ILogger<SubscriptionActivatedEventHandler> logger) : IEventHandler<SubscriptionActivatedEvent>
{
    public Task Handle(SubscriptionActivatedEvent domainEvent, CancellationToken cancellationToken)
    {
        logger.LogInformation("Organization {OrganizationId} subscribed to plan {PlanName} until {EndDate}", domainEvent.OrganizationId, domainEvent.PlanName, domainEvent.EndDate);
        return Task.CompletedTask;
    }
}
