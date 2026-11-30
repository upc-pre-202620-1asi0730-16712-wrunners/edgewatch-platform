using EdgeWatchPlatform.API.Billing.Application.QueryServices;
using EdgeWatchPlatform.API.Billing.Domain.Model.Queries;
using EdgeWatchPlatform.API.Billing.Interfaces.Acl;

namespace EdgeWatchPlatform.API.Billing.Application.Acl;

public class BillingContextFacade(ISubscriptionQueryService subscriptionQueryService) : IBillingContextFacade
{
    public async Task<bool> HasActiveSubscription(int organizationId, CancellationToken cancellationToken = default)
    {
        var subscriptions = await subscriptionQueryService.Handle(new GetAllSubscriptionsByOrganizationIdQuery(organizationId), cancellationToken);
        return subscriptions.Any(s => s.IsActive);
    }
}
