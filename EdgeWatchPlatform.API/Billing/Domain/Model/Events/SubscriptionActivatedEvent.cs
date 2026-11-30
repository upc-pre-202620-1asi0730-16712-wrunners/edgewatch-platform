using EdgeWatchPlatform.API.Shared.Domain.Model.Events;

namespace EdgeWatchPlatform.API.Billing.Domain.Model.Events;

public record SubscriptionActivatedEvent(int OrganizationId, int PlanId, string PlanName, DateOnly EndDate) : IEvent;
